using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Repairs inverted triangle winding and torus normals on baked VillageMeshKit meshes,
    /// removes the 6 duplicate coplanar soffit triangles from Denise_DeniseRoof_5.asset,
    /// restores baked VillageShrub prefab child transforms on the remaining 4 homes,
    /// and clears Snowman Denise off the Live Laugh Love yard sign sightline.
    /// </summary>
    public static class VillageMeshWindingFix
    {
        const string ScenePath = "Assets/Scenes/SnowGlobe.unity";

        static readonly string[] SkipPrefixes =
        {
            "CommunalFir",
            "CowboyFir",
            "ShrubFir",
            "NeighborhoodLoop",
            "TexasFlagCloth"
        };

        static readonly string[] HomesWithShrubOverrides =
        {
            "Robert Residence",
            "Alan Harvey Residence",
            "John Harvey Residence",
            "Karen and Mike Ranch"
        };

        struct QuantKey : IEquatable<QuantKey>
        {
            public readonly int X, Y, Z;
            public QuantKey(Vector3 v)
            {
                X = Mathf.RoundToInt(v.x * 10000f);
                Y = Mathf.RoundToInt(v.y * 10000f);
                Z = Mathf.RoundToInt(v.z * 10000f);
            }
            public bool Equals(QuantKey other) => X == other.X && Y == other.Y && Z == other.Z;
            public override bool Equals(object obj) => obj is QuantKey o && Equals(o);
            public override int GetHashCode() => unchecked((X * 73856093) ^ (Y * 19349663) ^ (Z * 83492791));
        }

        struct EdgeKey : IEquatable<EdgeKey>
        {
            public readonly QuantKey A, B;
            public EdgeKey(QuantKey u, QuantKey v)
            {
                bool swap = u.X > v.X || (u.X == v.X && (u.Y > v.Y || (u.Y == v.Y && u.Z > v.Z)));
                A = swap ? v : u;
                B = swap ? u : v;
            }
            public bool Equals(EdgeKey other) => A.Equals(other.A) && B.Equals(other.B);
            public override bool Equals(object obj) => obj is EdgeKey o && Equals(o);
            public override int GetHashCode() => unchecked(A.GetHashCode() * 397 ^ B.GetHashCode());
        }

        public static void FixAllVillageMeshes()
        {
            string[] guids = AssetDatabase.FindAssets("t:Mesh", new[] { "Assets/Meshes/Village" });
            int meshesVisited = 0;
            int meshesModified = 0;
            int closedShellsFlipped = 0;
            int torusShellsFixed = 0;
            int openTrisFlipped = 0;
            int dupSoffitRemoved = 0;
            var sb = new StringBuilder();
            sb.AppendLine("=== Village Mesh Winding Fix ===");

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string fileName = Path.GetFileNameWithoutExtension(path);
                if (ShouldSkip(fileName))
                    continue;

                Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if (mesh == null || mesh.vertexCount == 0 || mesh.subMeshCount != 1)
                    continue;

                meshesVisited++;
                Vector3[] verts = mesh.vertices;
                Vector3[] norms = mesh.normals;
                if (norms == null || norms.Length != verts.Length)
                    continue;

                int[] tris = mesh.triangles;
                int triCount = tris.Length / 3;
                if (triCount == 0)
                    continue;

                bool modified = false;
                bool normalsModified = false;

                // Remove the 6 duplicate coplanar inner soffit triangles from Denise_DeniseRoof_5
                // (emitted when DeniseResidenceBuilder called ThickHip alongside ThickHipSoffit).
                bool[] dropTri = new bool[triCount];
                if (fileName == "Denise_DeniseRoof_5")
                {
                    for (int t = 0; t < triCount; t++)
                    {
                        int a = tris[t * 3];
                        int b = tris[t * 3 + 1];
                        int c = tris[t * 3 + 2];
                        Vector3 avgN = (norms[a] + norms[b] + norms[c]) / 3f;
                        float avgY = (verts[a].y + verts[b].y + verts[c].y) / 3f;
                        if (avgN.y < -0.5f && avgY > 0.08f && avgY < 0.135f)
                        {
                            dropTri[t] = true;
                            dupSoffitRemoved++;
                            modified = true;
                        }
                    }
                }

                // Build quantized vertex -> triangles adjacency for connected components
                var qkeys = new QuantKey[verts.Length];
                for (int i = 0; i < verts.Length; i++)
                    qkeys[i] = new QuantKey(verts[i]);

                var vmap = new Dictionary<QuantKey, List<int>>(verts.Length);
                for (int t = 0; t < triCount; t++)
                {
                    if (dropTri[t]) continue;
                    for (int k = 0; k < 3; k++)
                    {
                        QuantKey qk = qkeys[tris[t * 3 + k]];
                        if (!vmap.TryGetValue(qk, out var list))
                        {
                            list = new List<int>(6);
                            vmap[qk] = list;
                        }
                        list.Add(t);
                    }
                }

                bool[] seen = new bool[triCount];
                var stack = new Stack<int>(64);
                var comp = new List<int>(128);

                for (int start = 0; start < triCount; start++)
                {
                    if (seen[start] || dropTri[start]) continue;
                    comp.Clear();
                    stack.Push(start);
                    seen[start] = true;
                    while (stack.Count > 0)
                    {
                        int cur = stack.Pop();
                        comp.Add(cur);
                        for (int k = 0; k < 3; k++)
                        {
                            foreach (int nb in vmap[qkeys[tris[cur * 3 + k]]])
                            {
                                if (!seen[nb])
                                {
                                    seen[nb] = true;
                                    stack.Push(nb);
                                }
                            }
                        }
                    }

                    // Analyze component: closed manifold, signed volume, normal agreement
                    var edges = new Dictionary<EdgeKey, int>(comp.Count * 2);
                    Vector3 centroid = Vector3.zero;
                    for (int i = 0; i < comp.Count; i++)
                    {
                        int t = comp[i];
                        centroid += verts[tris[t * 3]] + verts[tris[t * 3 + 1]] + verts[tris[t * 3 + 2]];
                    }
                    centroid /= (comp.Count * 3f);

                    double vol = 0.0;
                    int ok = 0, inv = 0, zero = 0;
                    for (int i = 0; i < comp.Count; i++)
                    {
                        int t = comp[i];
                        int a = tris[t * 3];
                        int b = tris[t * 3 + 1];
                        int c = tris[t * 3 + 2];

                        AddEdge(edges, qkeys[a], qkeys[b]);
                        AddEdge(edges, qkeys[b], qkeys[c]);
                        AddEdge(edges, qkeys[c], qkeys[a]);

                        Vector3 pa = verts[a] - centroid;
                        Vector3 pb = verts[b] - centroid;
                        Vector3 pc = verts[c] - centroid;
                        Vector3 cr = Vector3.Cross(pb - pa, pc - pa);
                        vol += Vector3.Dot(pa, cr) / 6.0;

                        float cl = cr.magnitude;
                        if (cl < 1e-10f) continue;
                        Vector3 vn = (norms[a] + norms[b] + norms[c]) / 3f;
                        float vl = vn.magnitude;
                        if (vl < 1e-6f) continue;
                        float dot = Vector3.Dot(cr, vn) / (cl * vl);
                        if (dot > 0.3f) ok++;
                        else if (dot < -0.3f) inv++;
                        else zero++;
                    }

                    int boundary = 0, nonManifold = 0;
                    foreach (var kv in edges)
                    {
                        if (kv.Value == 1) boundary++;
                        else if (kv.Value > 2) nonManifold++;
                    }
                    bool isClosedManifold = boundary == 0 && nonManifold == 0;

                    if (isClosedManifold && vol < 0.0 && inv > ok)
                    {
                        // Inside-out closed solid (AddBox, AddOrientedBox, AddSphere): flip every tri
                        for (int i = 0; i < comp.Count; i++)
                        {
                            int t = comp[i];
                            int tmp = tris[t * 3 + 1];
                            tris[t * 3 + 1] = tris[t * 3 + 2];
                            tris[t * 3 + 2] = tmp;
                        }
                        closedShellsFlipped++;
                        modified = true;
                    }
                    else if (isClosedManifold && vol > 0.0 && inv > 0 && zero > 0 &&
                             Mathf.Abs(ok - inv) <= Mathf.Max(4, Mathf.RoundToInt(comp.Count * 0.2f)))
                    {
                        // Right-side-out AddTorus with inward-pointing ring-center normals:
                        // keep triangle winding, recompute smooth outward normals from geometric face normals.
                        var accum = new Dictionary<QuantKey, Vector3>(comp.Count);
                        for (int i = 0; i < comp.Count; i++)
                        {
                            int t = comp[i];
                            int a = tris[t * 3];
                            int b = tris[t * 3 + 1];
                            int c = tris[t * 3 + 2];
                            Vector3 cr = Vector3.Cross(verts[b] - verts[a], verts[c] - verts[a]);
                            if (cr.sqrMagnitude < 1e-14f) continue;
                            for (int k = 0; k < 3; k++)
                            {
                                QuantKey qk = qkeys[tris[t * 3 + k]];
                                accum.TryGetValue(qk, out Vector3 prev);
                                accum[qk] = prev + cr;
                            }
                        }
                        for (int i = 0; i < comp.Count; i++)
                        {
                            int t = comp[i];
                            for (int k = 0; k < 3; k++)
                            {
                                int vi = tris[t * 3 + k];
                                if (accum.TryGetValue(qkeys[vi], out Vector3 sum) && sum.sqrMagnitude > 1e-14f)
                                    norms[vi] = sum.normalized;
                            }
                        }
                        torusShellsFixed++;
                        normalsModified = true;
                        modified = true;
                    }
                    else
                    {
                        // Open shells, roof slopes, cones (bottom cap), stars, touching boxes:
                        // flip any triangle whose CW geometric normal disagrees with its vertex normal.
                        for (int i = 0; i < comp.Count; i++)
                        {
                            int t = comp[i];
                            int a = tris[t * 3];
                            int b = tris[t * 3 + 1];
                            int c = tris[t * 3 + 2];
                            Vector3 cr = Vector3.Cross(verts[b] - verts[a], verts[c] - verts[a]);
                            float cl = cr.magnitude;
                            if (cl < 1e-10f) continue;
                            Vector3 vn = (norms[a] + norms[b] + norms[c]) / 3f;
                            float vl = vn.magnitude;
                            if (vl < 1e-6f) continue;
                            if (Vector3.Dot(cr, vn) / (cl * vl) < -0.1f)
                            {
                                tris[t * 3 + 1] = c;
                                tris[t * 3 + 2] = b;
                                openTrisFlipped++;
                                modified = true;
                            }
                        }
                    }
                }

                if (!modified)
                    continue;

                if (dupSoffitRemoved > 0 && fileName == "Denise_DeniseRoof_5")
                {
                    var kept = new List<int>(tris.Length);
                    for (int t = 0; t < triCount; t++)
                    {
                        if (dropTri[t]) continue;
                        kept.Add(tris[t * 3]);
                        kept.Add(tris[t * 3 + 1]);
                        kept.Add(tris[t * 3 + 2]);
                    }
                    tris = kept.ToArray();
                }

                mesh.SetTriangles(tris, 0);
                if (normalsModified)
                    mesh.SetNormals(norms);
                mesh.RecalculateBounds();
                mesh.RecalculateTangents();
                EditorUtility.SetDirty(mesh);
                meshesModified++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            sb.AppendLine($"Visited:            {meshesVisited}");
            sb.AppendLine($"Modified meshes:    {meshesModified}");
            sb.AppendLine($"Closed shells flip: {closedShellsFlipped}");
            sb.AppendLine($"Torus norms fixed:  {torusShellsFixed}");
            sb.AppendLine($"Open tris flipped:  {openTrisFlipped}");
            sb.AppendLine($"Dup soffit removed: {dupSoffitRemoved}");
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/mesh-winding-fix.txt", sb.ToString());
        }

        public static void FixSceneShrubsAndSign()
        {
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            var sb = new StringBuilder();
            sb.AppendLine("=== Scene Shrubs & Denise Sign Fix ===");

            // 1. Revert accidental VillageShrub child prefab overrides on the remaining 4 homes
            foreach (string homeName in HomesWithShrubOverrides)
            {
                var home = GameObject.Find(homeName);
                if (home == null)
                {
                    sb.AppendLine($"MISSING home: {homeName}");
                    continue;
                }
                Transform shrub = home.transform.Find("VillageShrub");
                if (shrub == null)
                {
                    sb.AppendLine($"NO VillageShrub child under: {homeName}");
                    continue;
                }
                PrefabUtility.RevertObjectOverride(shrub, InteractionMode.AutomatedAction);
                sb.AppendLine($"REVERTED {homeName}/VillageShrub -> localPos={shrub.localPosition} localRot={shrub.localEulerAngles} localScale={shrub.localScale}");
            }

            // 2. Clear Snowman Denise completely off the Live Laugh Love yard sign sightline
            var snowman = GameObject.Find("Snowman Denise");
            var contact = GameObject.Find("Snowman Denise Contact");
            var denise = GameObject.Find("Denise Brooks Residence");
            var sign = GameObject.Find("Live Laugh Love Sign");

            if (snowman != null && denise != null && sign != null)
            {
                sb.AppendLine($"BEFORE Snowman Denise world={snowman.transform.position.ToString("F4")} local={snowman.transform.localPosition.ToString("F4")}");
                sb.AppendLine($"Sign world={sign.transform.position.ToString("F4")} Denise world={denise.transform.position.ToString("F4")}");

                // Denise sits at (0, -1.20, -0.78) rotated 180° so front faces +Z (toward Village Square).
                // Live Laugh Love Sign sits on the viewer's LEFT of Denise (world x ≈ +0.16, z ≈ -0.47).
                // Place Snowman Denise cleanly in the open front-yard snow on the viewer's RIGHT of Denise's porch/walkway
                // (near world x ≈ -0.26, z ≈ -0.46, right side of front yard, facing the square at +Z, completely clear of
                // the sign, walkway, porch, lamp, and driveway).
                Vector3 desiredWorld = denise.transform.TransformPoint(new Vector3(0.145f, 0f, -0.175f));
                // Sample snow height in Village local coordinates
                Transform parent = snowman.transform.parent;
                Vector3 desiredLocal = parent != null ? parent.InverseTransformPoint(desiredWorld) : desiredWorld;
                desiredLocal.y = VillageMeshKit.SnowHeight(desiredLocal.x, desiredLocal.z);
                Vector3 finalWorld = parent != null ? parent.TransformPoint(desiredLocal) : desiredLocal;

                // Seat snowman cleanly so its renderer bottom sits flush on snow
                snowman.transform.position = finalWorld;
                snowman.transform.rotation = Quaternion.LookRotation(
                    new Vector3(0f - finalWorld.x, 0f, 0f - finalWorld.z).normalized, Vector3.up);
                var rends = snowman.GetComponentsInChildren<Renderer>();
                if (rends.Length > 0)
                {
                    Bounds b = rends[0].bounds;
                    for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
                    float snowY = finalWorld.y;
                    snowman.transform.position += Vector3.up * (snowY - b.min.y - 0.002f);
                }

                if (contact != null)
                {
                    Vector3 cpos = contact.transform.position;
                    cpos.x = snowman.transform.position.x;
                    cpos.z = snowman.transform.position.z;
                    cpos.y = finalWorld.y + 0.001f;
                    contact.transform.position = cpos;
                    EditorUtility.SetDirty(contact.transform);
                }

                EditorUtility.SetDirty(snowman.transform);
                sb.AppendLine($"AFTER  Snowman Denise world={snowman.transform.position.ToString("F4")} local={snowman.transform.localPosition.ToString("F4")}");
            }

            // Log all other snowmen within 0.65m of the sign so we can confirm nothing else blocks it
            if (sign != null)
            {
                foreach (var tr in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
                {
                    if (tr == null || !tr.name.Contains("Snowman") || tr.name.Contains("Contact")) continue;
                    float dist = Vector3.Distance(tr.position, sign.transform.position);
                    if (dist < 0.85f)
                        sb.AppendLine($"  Nearby snowman: {tr.name} dist={dist:F3} world={tr.position.ToString("F4")}");
                }
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/scene-fix.txt", sb.ToString());
        }

        public static void FixPolish()
        {
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            var sb = new StringBuilder();
            sb.AppendLine("=== Village Polish Fix (Signs, Park Snowmen, Mailbox, Tree) ===");

            // 1. Bring all Home Name Plates cleanly in front of their solid OrnamentGold frame (front at local z=+0.0056)
            //    and Name Plate Back cleanly behind DarkTimber (back at local z=-0.004).
            var homeNames = GameObject.Find("Home Names");
            if (homeNames != null)
            {
                foreach (Transform sign in homeNames.transform)
                {
                    Transform front = sign.Find("Name Plate");
                    Transform back = sign.Find("Name Plate Back");
                    if (front != null)
                    {
                        Vector3 p = front.localPosition;
                        p.z = p.z >= 0f ? 0.0068f : -0.0068f;
                        front.localPosition = p;
                        EditorUtility.SetDirty(front);
                        sb.AppendLine($"HomeName {sign.name}/Name Plate -> localZ={p.z:F4}");
                    }
                    if (back != null)
                    {
                        Vector3 p = back.localPosition;
                        p.z = p.z <= 0f ? -0.0054f : 0.0054f;
                        back.localPosition = p;
                        EditorUtility.SetDirty(back);
                    }
                }
            }

            // 2. Audit ALL other SignQuad renderers in the scene and push any buried quad outside its parent's solid backing box
            foreach (var mf in UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
            {
                if (mf == null || mf.sharedMesh == null || !mf.sharedMesh.name.Contains("SignQuad"))
                    continue;
                Transform tr = mf.transform;
                if (tr.parent == null || tr.parent.parent == homeNames?.transform)
                    continue;

                // SignQuad faces local -Z in VillageLook.SignQuad(false)
                Vector3 outward = -tr.forward;
                float maxSiblingExtent = float.NegativeInfinity;
                Vector3 quadCenter = tr.position;
                bool hasSiblingBox = false;
                foreach (Transform sib in tr.parent)
                {
                    if (sib == tr) continue;
                    var sibMf = sib.GetComponent<MeshFilter>();
                    var sibMr = sib.GetComponent<MeshRenderer>();
                    if (sibMf == null || sibMr == null || sibMf.sharedMesh == null) continue;
                    if (sibMf.sharedMesh.name.Contains("SignQuad")) continue;
                    // Check if sibling overlaps quad center in tangent plane and extends past quad along outward normal
                    Bounds b = sibMr.bounds;
                    Vector3 delta = b.center - quadCenter;
                    Vector3 tangent = delta - outward * Vector3.Dot(delta, outward);
                    if (tangent.magnitude > 0.12f) continue;
                    Vector3 ext = b.extents;
                    float projExt = Mathf.Abs(outward.x) * ext.x + Mathf.Abs(outward.y) * ext.y + Mathf.Abs(outward.z) * ext.z;
                    float frontAlongOutward = Vector3.Dot(b.center - quadCenter, outward) + projExt;
                    if (frontAlongOutward > maxSiblingExtent)
                    {
                        maxSiblingExtent = frontAlongOutward;
                        hasSiblingBox = true;
                    }
                }

                if (hasSiblingBox && maxSiblingExtent > -0.0005f && maxSiblingExtent < 0.025f)
                {
                    float push = maxSiblingExtent + 0.0018f;
                    tr.position += outward * push;
                    EditorUtility.SetDirty(tr);
                    sb.AppendLine($"Nudged SignQuad {tr.parent.name}/{tr.name} outward by {push:F4} (was buried {maxSiblingExtent:F4})");
                }
                else
                {
                    sb.AppendLine($"SignQuad OK {tr.parent.name}/{tr.name} maxSib={maxSiblingExtent:F4}");
                }
            }

            // 3. Relocate Park Snowman Papa & Park Snowman Mama cleanly into the Village Square Park
            //    (they were standing 0.07m and 0.14m directly in front of Denise's LIVE LAUGH LOVE sign!)
            var village = GameObject.Find("Village");
            if (village != null)
            {
                MovePropToSnow("Park Snowman Papa", "Park Snowman Papa Contact", village.transform, new Vector3(0.32f, 0f, 0.22f), new Vector3(0f, 0f, 0f), sb);
                MovePropToSnow("Park Snowman Mama", "Park Snowman Mama Contact", village.transform, new Vector3(0.38f, 0f, 0.14f), new Vector3(0f, 0f, 0f), sb);
            }

            // 4. Check Mailbox Denise (and any object overlapping the left edge of Live Laugh Love Sign)
            var signGo = GameObject.Find("Live Laugh Love Sign");
            var mailbox = GameObject.Find("Mailbox Denise");
            if (signGo != null && mailbox != null && village != null)
            {
                sb.AppendLine($"Mailbox Denise BEFORE world={mailbox.transform.position.ToString("F4")} distToSign={Vector3.Distance(mailbox.transform.position, signGo.transform.position):F3}");
                // Shift Mailbox Denise to the right side of Denise's front walkway (negative world X) so left side of yard is 100% open for LIVE LAUGH LOVE
                MovePropToSnow("Mailbox Denise", "Mailbox Denise Contact", village.transform, new Vector3(-0.18f, 0f, -0.44f), new Vector3(0f, 0f, 0f), sb);
            }

            // 5. Check Communal Christmas Tree vertical seating
            var tree = GameObject.Find("Communal Christmas Tree");
            if (tree != null && village != null)
            {
                Vector3 local = village.transform.InverseTransformPoint(tree.transform.position);
                float snowYLocal = VillageMeshKit.SnowHeight(local.x, local.z);
                float snowYWorld = village.transform.TransformPoint(new Vector3(local.x, snowYLocal, local.z)).y;
                var rends = tree.GetComponentsInChildren<Renderer>();
                if (rends.Length > 0)
                {
                    Bounds b = rends[0].bounds;
                    for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
                    float gap = b.min.y - snowYWorld;
                    sb.AppendLine($"Communal Tree minY={b.min.y:F4} snowY={snowYWorld:F4} gap={gap:F4}");
                    if (gap > 0.015f && gap < 0.25f)
                    {
                        tree.transform.position -= Vector3.up * (gap + 0.008f);
                        EditorUtility.SetDirty(tree.transform);
                        sb.AppendLine($"  Seated Communal Tree down by {gap + 0.008f:F4} -> pos={tree.transform.position.ToString("F4")}");
                    }
                }
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/polish-fix.txt", sb.ToString());
        }

        static void MovePropToSnow(string propName, string contactName, Transform village, Vector3 villageLocalXZ, Vector3 lookAtLocalXZ, StringBuilder sb)
        {
            var prop = GameObject.Find(propName);
            if (prop == null) return;
            float snowY = VillageMeshKit.SnowHeight(villageLocalXZ.x, villageLocalXZ.z);
            Vector3 targetWorld = village.TransformPoint(new Vector3(villageLocalXZ.x, snowY, villageLocalXZ.z));
            Vector3 lookWorld = village.TransformPoint(new Vector3(lookAtLocalXZ.x, snowY, lookAtLocalXZ.z));

            prop.transform.position = targetWorld;
            Vector3 dir = lookWorld - targetWorld;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.0001f)
                prop.transform.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);

            var rends = prop.GetComponentsInChildren<Renderer>();
            if (rends.Length > 0)
            {
                Bounds b = rends[0].bounds;
                for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
                prop.transform.position += Vector3.up * (targetWorld.y - b.min.y - 0.002f);
            }
            EditorUtility.SetDirty(prop.transform);

            var contact = GameObject.Find(contactName);
            if (contact != null)
            {
                contact.transform.position = new Vector3(prop.transform.position.x, targetWorld.y + 0.001f, prop.transform.position.z);
                EditorUtility.SetDirty(contact.transform);
            }
            sb.AppendLine($"Moved {propName} -> world={prop.transform.position.ToString("F4")}");
        }

        static void AddEdge(Dictionary<EdgeKey, int> edges, QuantKey u, QuantKey v)
        {
            if (u.Equals(v)) return;
            var k = new EdgeKey(u, v);
            edges.TryGetValue(k, out int cnt);
            edges[k] = cnt + 1;
        }

        static bool ShouldSkip(string fileName)
        {
            for (int i = 0; i < SkipPrefixes.Length; i++)
            {
                if (fileName.StartsWith(SkipPrefixes[i], StringComparison.Ordinal))
                    return true;
            }
            return false;
        }
    }
}
