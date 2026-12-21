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
    /// Audits, repairs, and Play-Mode-verifies walking path connectivity, terrain conformity,
    /// collider coverage, and real player traversal across the Snow Globe village.
    /// </summary>
    [InitializeOnLoad]
    public static class VillagePathConnectivity
    {
        const string ScenePath = "Assets/Scenes/SnowGlobe.unity";
        const string VerifyFlagPath = "Logs/walk-verify-pending.txt";
        const string VerifyReportPath = "Logs/walk-verify.txt";
        const string PreviewFolder = "Home Previews/Lighting Review";

        // Exact architectural entrance step/porch coordinates in each home's local space (-Z = front)
        static readonly (string home, string stoop, string signName, Vector3 localDoor, float signSide)[] HomeSpecs =
        {
            ("David and Dori Retreat",    "David Stoop",   "DAVE & DORI",  new Vector3( 0.000f, 0f, -0.116f),  1f),
            ("Robert Residence",          "Robert Stoop",  "ROBERT",       new Vector3(-0.062f, 0f, -0.092f),  1f),
            ("Sharon Hawaiian Residence", "Sharon Stoop",  "SHARON",       new Vector3( 0.000f, 0f, -0.114f),  1f),
            ("Alan Harvey Residence",     "Alan Stoop",    "ALAN HARVEY",  new Vector3(-0.022f, 0f, -0.104f),  1f),
            ("John Harvey Residence",     "John Stoop",    "JOHN HARVEY",  new Vector3( 0.022f, 0f, -0.106f), -1f),
            ("Karen and Mike Ranch",      "Maguire Stoop", "KAREN & MIKE", new Vector3(-0.040f, 0f, -0.124f),  1f),
            ("Denise Brooks Residence",   "Denise Stoop",  "DENISE",       new Vector3(-0.012f, 0f, -0.102f), -1f),
        };

        const float StreetRadius = 0.56f;
        const float ParkRingRadius = 0.22f;
        static readonly Vector3 ParkRingCenterLocal = new Vector3(0f, 0f, 0.02f);

        static bool _verifyRunning;

        static VillagePathConnectivity()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        // ============================================================ AUDIT
        public static void AuditPaths()
        {
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            var sb = new StringBuilder();
            sb.AppendLine("=== WALKING PATH CONNECTIVITY AUDIT ===");

            sb.AppendLine("\n-- 1. COLLIDERS IN SCENE --");
            var colliders = UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            sb.AppendLine($"Total colliders: {colliders.Length}");
            foreach (var c in colliders)
                sb.AppendLine($"  {c.GetType().Name,-16} active={c.gameObject.activeInHierarchy} enabled={c.enabled} name={c.gameObject.name}");

            sb.AppendLine("\n-- 2. ACTIVE PATH / RING / STOOP MESHES --");
            var snowGo = GameObject.Find("Snow Terrain");
            foreach (var mf in UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
            {
                string n = mf.gameObject.name;
                string nl = n.ToLowerInvariant();
                if (!nl.Contains("loop") && !nl.Contains("path") && !nl.Contains("stoop") && !nl.Contains("ring"))
                    continue;
                if (nl.Contains("lamp") || nl.Contains("cane") || nl.Contains("contact") || nl.Contains("bench") || nl.Contains("notice") || nl.Contains("gold"))
                    continue;
                bool hasCol = mf.GetComponent<Collider>() != null;
                Mesh mesh = mf.sharedMesh;
                int vc = mesh != null ? mesh.vertexCount : 0;
                float minGap = float.PositiveInfinity, maxGap = float.NegativeInfinity;
                if (mesh != null && vc > 0)
                {
                    var verts = mesh.vertices;
                    int step = Mathf.Max(1, vc / 32);
                    for (int i = 0; i < vc; i += step)
                    {
                        Vector3 wp = mf.transform.TransformPoint(verts[i]);
                        float sy = RaycastSnow(snowGo, wp.x, wp.z);
                        if (!float.IsNaN(sy))
                        {
                            float g = wp.y - sy;
                            if (g < minGap) minGap = g;
                            if (g > maxGap) maxGap = g;
                        }
                    }
                }
                sb.AppendLine($"  {n,-28} col={hasCol,-5} v={vc,4} yGap=[{minGap:+0.000;-0.000}, {maxGap:+0.000;-0.000}]");
            }

            sb.AppendLine("\n-- 3. PARK SPOKES VS LOOP & PARK RING --");
            Vector3[] loopVerts = GetWorldVerts(GameObject.Find("Neighborhood Loop"));
            Vector3[] ringVerts = GetWorldVerts(GameObject.Find("Park Ring"));
            foreach (string spokeName in new[] { "Park Path North", "Park Path South", "Park Path East", "Park Path West", "Gazebo Stoop" })
            {
                var sp = GameObject.Find(spokeName);
                if (sp == null) { sb.AppendLine($"  MISSING {spokeName}"); continue; }
                Vector3[] sv = GetWorldVerts(sp);
                float dLoop = MinXZDist(sv, loopVerts, out _, out _);
                float dRing = MinXZDist(sv, ringVerts, out _, out _);
                sb.AppendLine($"  {spokeName,-18} col={sp.GetComponent<Collider>() != null,-5} dLoop={dLoop:F4} dParkRing={dRing:F4}");
            }

            sb.AppendLine("\n-- 4. HOME ENTRANCES & STOOPS --");
            foreach (var spec in HomeSpecs)
            {
                var home = GameObject.Find(spec.home);
                var stoop = GameObject.Find(spec.stoop);
                if (home == null || stoop == null) continue;
                Vector3 doorWorld = home.transform.TransformPoint(spec.localDoor);
                Vector3[] sv = GetWorldVerts(stoop);
                float dLoop = MinXZDist(sv, loopVerts, out _, out _);
                float dDoor = MinXZDistSingle(doorWorld, sv);
                sb.AppendLine($"  {spec.home,-28} stoop={spec.stoop,-14} col={stoop.GetComponent<Collider>() != null,-5} dLoop={dLoop:F4} dDoor={dDoor:F4}");
            }

            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/path-audit.txt", sb.ToString());
        }

        // ============================================================ REPAIR
        public static void RepairPaths()
        {
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            var snowGo = GameObject.Find("Snow Terrain");
            var village = GameObject.Find("Village");
            var streets = GameObject.Find("Village Streets");
            if (snowGo == null || village == null || streets == null)
                throw new Exception("Missing Snow Terrain, Village, or Village Streets.");

            var sb = new StringBuilder();
            sb.AppendLine("=== WALKING PATH CONNECTIVITY REPAIR ===");

            // 1. Conform Neighborhood Loop & Park Ring (+ Walk/Curb/Snow offset strips) to actual Snow Terrain surface
            var conformSpecs = new (string name, float lift, bool addCollider)[]
            {
                ("Neighborhood Loop",        0.0050f, true),
                ("Neighborhood Loop Walk L", 0.0068f, true),
                ("Neighborhood Loop Walk R", 0.0068f, true),
                ("Neighborhood Loop Curb L", 0.0085f, false),
                ("Neighborhood Loop Curb R", 0.0085f, false),
                ("Neighborhood Loop Snow L", 0.0095f, false),
                ("Neighborhood Loop Snow R", 0.0095f, false),
                ("Park Ring",                0.0050f, true),
                ("Park Ring Walk L",         0.0068f, true),
                ("Park Ring Walk R",         0.0068f, true),
                ("Park Ring Curb L",         0.0085f, false),
                ("Park Ring Curb R",         0.0085f, false),
            };

            foreach (var (name, lift, addCol) in conformSpecs)
            {
                var go = GameObject.Find(name);
                if (go == null) { sb.AppendLine($"  MISSING {name}"); continue; }
                ConformExistingMeshToSnow(go, snowGo, lift, sb);
                if (addCol) EnsureMeshCollider(go);
            }

            // Build dense Neighborhood Loop centerline in Village local space for exact junction attachment
            Vector3[] loopLocal = BuildLoopCenterline(160);

            // 2. Rebuild all 4 Park Path spokes cleanly from Neighborhood Loop centerline -> Park Ring centerline
            var spokes = new (string name, float angleDeg)[]
            {
                ("Park Path North",   0f),
                ("Park Path East",   90f),
                ("Park Path South", 180f),
                ("Park Path West",  270f),
            };
            foreach (var (spokeName, angleDeg) in spokes)
            {
                var go = GameObject.Find(spokeName);
                if (go == null) { sb.AppendLine($"  MISSING {spokeName}"); continue; }
                float rad = angleDeg * Mathf.Deg2Rad;
                Vector3 dir = new Vector3(Mathf.Sin(rad), 0f, Mathf.Cos(rad));
                // Overlap slightly into both loop centerline and park ring centerline for seamless continuity
                Vector3 outerPt = dir * (StreetRadius + 0.010f);
                Vector3 innerPt = ParkRingCenterLocal + dir * (ParkRingRadius - 0.008f);
                Vector3[] pts = SubdivideLine(outerPt, innerPt, 14);
                RebuildTerrainStripInPlace(go, snowGo, pts, 0.058f, 0.0055f);
                EnsureMeshCollider(go);
                sb.AppendLine($"  Rebuilt {spokeName}: {pts.Length} rings, outer={outerPt.ToString("F3")} -> inner={innerPt.ToString("F3")} + MeshCollider");
            }

            // 3. Connect Park Gazebo cleanly to Park Ring with a matching brick Gazebo Stoop
            var gazebo = GameObject.Find("Park Gazebo");
            var ringGo = GameObject.Find("Park Ring");
            if (gazebo != null && ringGo != null)
            {
                Vector3 gzLocal = village.transform.InverseTransformPoint(gazebo.transform.position);
                gzLocal.y = 0f;
                Vector3 fromCenter = gzLocal - ParkRingCenterLocal;
                fromCenter.y = 0f;
                if (fromCenter.sqrMagnitude > 0.0001f)
                {
                    Vector3 dir = fromCenter.normalized;
                    Vector3 ringStart = ParkRingCenterLocal + dir * (ParkRingRadius - 0.006f);
                    Vector3 gzEnd = gzLocal - dir * 0.025f;
                    var gzStoop = GameObject.Find("Gazebo Stoop");
                    if (gzStoop == null)
                    {
                        gzStoop = new GameObject("Gazebo Stoop");
                        gzStoop.transform.SetParent(streets.transform, false);
                        gzStoop.AddComponent<MeshFilter>();
                        var mr = gzStoop.AddComponent<MeshRenderer>();
                        mr.sharedMaterial = ringGo.GetComponent<MeshRenderer>().sharedMaterial;
                    }
                    Vector3[] pts = SubdivideLine(ringStart, gzEnd, 8);
                    RebuildTerrainStripInPlace(gzStoop, snowGo, pts, 0.044f, 0.0056f, "Assets/Meshes/Village/GazeboStoop.asset");
                    EnsureMeshCollider(gzStoop);
                    sb.AppendLine($"  Connected Gazebo Stoop: {ringStart.ToString("F3")} -> {gzEnd.ToString("F3")} + MeshCollider");
                }
            }

            // 4. Rebuild all 7 Home Stoops from Neighborhood Loop centerline -> exact architectural entrance steps
            var stoopMidpoints = new List<(string home, Vector3 loopEndW, Vector3 doorEndW)>();
            foreach (var spec in HomeSpecs)
            {
                var home = GameObject.Find(spec.home);
                var stoop = GameObject.Find(spec.stoop);
                if (home == null || stoop == null) { sb.AppendLine($"  MISSING {spec.home} or {spec.stoop}"); continue; }

                Vector3 doorWorld = home.transform.TransformPoint(spec.localDoor);
                Vector3 doorLocal = village.transform.InverseTransformPoint(doorWorld);
                doorLocal.y = 0f;

                // Nearest point on Neighborhood Loop centerline (overlap 0.010 inside loop for zero gap)
                Vector3 nearest = loopLocal[0];
                float best = float.MaxValue;
                for (int i = 0; i < loopLocal.Length; i++)
                {
                    float d = (loopLocal[i] - doorLocal).sqrMagnitude;
                    if (d < best) { best = d; nearest = loopLocal[i]; }
                }
                Vector3 toDoor = (doorLocal - nearest);
                toDoor.y = 0f;
                Vector3 startPt = toDoor.sqrMagnitude > 0.0001f ? nearest - toDoor.normalized * 0.010f : nearest;
                Vector3 endPt = doorLocal + (toDoor.sqrMagnitude > 0.0001f ? toDoor.normalized * 0.012f : Vector3.zero);

                Vector3[] pts = SubdivideLine(startPt, endPt, 10);
                RebuildTerrainStripInPlace(stoop, snowGo, pts, 0.044f, 0.0058f);
                EnsureMeshCollider(stoop);

                Vector3 loopEndW = village.transform.TransformPoint(nearest);
                stoopMidpoints.Add((spec.home, loopEndW, doorWorld));
                sb.AppendLine($"  Rebuilt {spec.stoop,-14} for {spec.home}: len={toDoor.magnitude:F3} start={startPt.ToString("F3")} -> door={endPt.ToString("F3")} + MeshCollider");

                // 5. Ensure this home's nameplate sign frames the entrance from the SIDE rather than blocking the stoop or loop
                ClearSignOffStoop(spec, home, village.transform, snowGo, nearest, doorLocal, sb);
            }

            // 6. Clear physical props sitting on Neighborhood Loop / Park Ring / in front of LIVE LAUGH LOVE
            ClearLoosePathObstructions(village.transform, snowGo, sb);

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/path-repair.txt", sb.ToString());
        }

        static void ClearSignOffStoop((string home, string stoop, string signName, Vector3 localDoor, float signSide) spec,
            GameObject home, Transform village, GameObject snowGo, Vector3 loopPtLocal, Vector3 doorPtLocal, StringBuilder sb)
        {
            var homeNames = GameObject.Find("Home Names");
            if (homeNames == null) return;
            Transform sign = homeNames.transform.Find(spec.signName);
            if (sign == null) return;

            Vector3 signLocal = village.InverseTransformPoint(sign.position);
            signLocal.y = 0f;

            // Check distance to stoop line segment AND distance to Neighborhood Loop centerline
            float dStoop = PointToSegmentDistXZ(signLocal, loopPtLocal, doorPtLocal);
            float rSign = new Vector2(signLocal.x, signLocal.z).magnitude;
            float dLoop = Mathf.Abs(rSign - StreetRadius);

            // If the sign straddles the stoop (< 0.135 local) OR stands on the Neighborhood Loop roadway (< 0.082 local),
            // shift it cleanly to the side of the stoop, just outside the loop outer sidewalk, still facing the street!
            if (dStoop < 0.145f || dLoop < 0.082f)
            {
                Vector3 dir = (doorPtLocal - loopPtLocal);
                dir.y = 0f;
                if (dir.sqrMagnitude < 0.0001f) dir = doorPtLocal.normalized;
                dir.Normalize();
                Vector3 side = Vector3.Cross(Vector3.up, dir) * spec.signSide;

                // Place outside the Neighborhood Loop outer sidewalk (r ≈ StreetRadius + 0.105) and clearly off the stoop edge (0.165 sideways)
                Vector3 basePt = loopPtLocal + dir * 0.105f + side * 0.165f;
                // Keep Denise's sign off Live Laugh Love Sign (which sits at viewer's left = +X world; spec.signSide = -1 puts DENISE to viewer's right = -X world!)
                Vector3 targetW = village.TransformPoint(basePt);
                float sy = RaycastSnow(snowGo, targetW.x, targetW.z);
                if (!float.IsNaN(sy)) targetW.y = sy;

                sign.position = targetW;
                Vector3 toCenter = new Vector3(-targetW.x, 0f, -targetW.z);
                if (toCenter.sqrMagnitude > 0.0001f)
                    sign.rotation = Quaternion.LookRotation(toCenter.normalized, Vector3.up);

                // Seat post bottom flush on snow
                var rends = sign.GetComponentsInChildren<Renderer>();
                if (rends.Length > 0 && !float.IsNaN(sy))
                {
                    Bounds b = rends[0].bounds;
                    for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
                    sign.position += Vector3.up * (sy - b.min.y - 0.002f);
                }
                EditorUtility.SetDirty(sign);
                sb.AppendLine($"  Cleared sign '{spec.signName}' off path (was dStoop={dStoop:F3} dLoop={dLoop:F3}) -> {sign.position.ToString("F3")}");
            }
            else
            {
                sb.AppendLine($"  Sign '{spec.signName}' already clear (dStoop={dStoop:F3} dLoop={dLoop:F3})");
            }
        }

        static void ClearLoosePathObstructions(Transform village, GameObject snowGo, StringBuilder sb)
        {
            // Clear every prop that Play-Mode traversal caught on Neighborhood Loop, Park Ring, spokes, or stoops
            MoveToSnowXZ("Park Cane S", "Park Cane S Contact", village, snowGo, -0.18f, -0.35f, sb);
            MoveToSnowXZ("Park Cane N", "Park Cane N Contact", village, snowGo,  0.18f,  0.36f, sb);
            MoveToSnowXZ("Park Cane E", "Park Cane E Contact", village, snowGo,  0.40f, -0.14f, sb);
            MoveToSnowXZ("Park Cane W", "Park Cane W Contact", village, snowGo, -0.40f, -0.14f, sb);
            MoveToSnowXZ("Park Sled", null, village, snowGo, -0.30f, -0.31f, sb);
            MoveToSnowXZ("Park Notice", null, village, snowGo, 0.30f, -0.26f, sb);

            // Clear snowmen off Neighborhood Loop, Park Path North, and John Stoop onto open lawn beside their homes/park
            MoveToSnowXZ("Snowman Alan", "Snowman Alan Contact", village, snowGo, 0.40f, 0.72f, sb);
            MoveToSnowXZ("Snowman Denise", "Snowman Denise Contact", village, snowGo, -0.32f, -0.72f, sb);
            MoveToSnowXZ("Park Snowman Gazebo", "Park Snowman Gazebo Contact", village, snowGo, 0.38f, 0.26f, sb);
            MoveToSnowXZ("Park Snowman Papa", "Park Snowman Papa Contact", village, snowGo, -0.33f, 0.28f, sb);
            MoveToSnowXZ("Park Snowman Mama", "Park Snowman Mama Contact", village, snowGo, -0.27f, 0.34f, sb);

            // Seat Communal Christmas Tree trunk cleanly into the snow hill (closes last ~2cm visible trunk gap)
            var tree = GameObject.Find("Communal Christmas Tree");
            if (tree != null)
            {
                float sy = RaycastSnow(snowGo, tree.transform.position.x, tree.transform.position.z);
                if (!float.IsNaN(sy))
                {
                    var rends = tree.GetComponentsInChildren<Renderer>();
                    if (rends.Length > 0)
                    {
                        Bounds b = rends[0].bounds;
                        for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
                        float gap = b.min.y - sy;
                        if (gap > -0.005f && gap < 0.15f)
                        {
                            tree.transform.position -= Vector3.up * (gap + 0.015f);
                            EditorUtility.SetDirty(tree.transform);
                            sb.AppendLine($"  Seated Communal Christmas Tree trunk flush into snow (gap was {gap:F4})");
                        }
                    }
                }
            }

            // Push any Snow Clump sitting directly on Park Ring or Neighborhood Loop off onto the snow lawn
            foreach (var tr in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                if (tr == null || tr.name != "Snow Clump") continue;
                Vector3 lp = village.InverseTransformPoint(tr.position);
                lp.y = 0f;
                float rPark = (lp - ParkRingCenterLocal).magnitude;
                float rLoop = lp.magnitude;
                if (Mathf.Abs(rPark - ParkRingRadius) < 0.055f)
                {
                    Vector3 pushDir = (lp - ParkRingCenterLocal).normalized;
                    Vector3 newLocal = ParkRingCenterLocal + pushDir * (ParkRingRadius + 0.085f);
                    PlaceTransformOnSnow(tr, village, snowGo, newLocal.x, newLocal.z);
                    sb.AppendLine($"  Moved Snow Clump off Park Ring -> {tr.position.ToString("F3")}");
                }
                else if (Mathf.Abs(rLoop - StreetRadius) < 0.065f)
                {
                    Vector3 newLocal = lp.normalized * (StreetRadius - 0.105f);
                    PlaceTransformOnSnow(tr, village, snowGo, newLocal.x, newLocal.z);
                    sb.AppendLine($"  Moved Snow Clump off Neighborhood Loop -> {tr.position.ToString("F3")}");
                }
            }
        }

        static void MoveToSnowXZ(string name, string contactName, Transform village, GameObject snowGo, float localX, float localZ, StringBuilder sb)
        {
            var go = GameObject.Find(name);
            if (go == null) return;
            PlaceTransformOnSnow(go.transform, village, snowGo, localX, localZ);
            if (!string.IsNullOrEmpty(contactName))
            {
                var c = GameObject.Find(contactName);
                if (c != null)
                {
                    float sy = RaycastSnow(snowGo, go.transform.position.x, go.transform.position.z);
                    c.transform.position = new Vector3(go.transform.position.x, (float.IsNaN(sy) ? go.transform.position.y : sy) + 0.001f, go.transform.position.z);
                    EditorUtility.SetDirty(c.transform);
                }
            }
            sb.AppendLine($"  Cleared prop '{name}' -> {go.transform.position.ToString("F3")}");
        }

        static void PlaceTransformOnSnow(Transform tr, Transform village, GameObject snowGo, float localX, float localZ)
        {
            Vector3 wp = village.TransformPoint(new Vector3(localX, VillageMeshKit.SnowHeight(localX, localZ), localZ));
            float sy = RaycastSnow(snowGo, wp.x, wp.z);
            if (!float.IsNaN(sy)) wp.y = sy;
            tr.position = wp;
            var rends = tr.GetComponentsInChildren<Renderer>();
            if (rends.Length > 0 && !float.IsNaN(sy))
            {
                Bounds b = rends[0].bounds;
                for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
                tr.position += Vector3.up * (sy - b.min.y - 0.002f);
            }
            EditorUtility.SetDirty(tr);
        }

        static void ConformExistingMeshToSnow(GameObject go, GameObject snowGo, float lift, StringBuilder sb)
        {
            var mf = go.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null) return;
            Mesh mesh = mf.sharedMesh;
            Vector3[] verts = mesh.vertices;
            int moved = 0;
            float maxDelta = 0f;
            for (int i = 0; i < verts.Length; i++)
            {
                Vector3 wp = go.transform.TransformPoint(verts[i]);
                float sy = RaycastSnow(snowGo, wp.x, wp.z);
                if (float.IsNaN(sy)) continue;
                float targetY = sy + lift;
                float dy = Mathf.Abs(wp.y - targetY);
                if (dy > maxDelta) maxDelta = dy;
                wp.y = targetY;
                verts[i] = go.transform.InverseTransformPoint(wp);
                moved++;
            }
            mesh.SetVertices(verts);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            EditorUtility.SetDirty(mesh);
            sb.AppendLine($"  Conformed {go.name,-26} verts={moved} maxShift={maxDelta:F4}");
        }

        static void RebuildTerrainStripInPlace(GameObject go, GameObject snowGo, Vector3[] localPts, float width, float lift, string createPath = null)
        {
            var mf = go.GetComponent<MeshFilter>();
            Mesh mesh = mf.sharedMesh;
            if (mesh == null)
            {
                mesh = new Mesh { name = go.name.Replace(" ", "") };
                if (!string.IsNullOrEmpty(createPath))
                {
                    AssetDatabase.CreateAsset(mesh, createPath);
                    mesh = AssetDatabase.LoadAssetAtPath<Mesh>(createPath);
                }
                mf.sharedMesh = mesh;
            }

            int rings = localPts.Length;
            float half = width * 0.5f;
            var verts = new List<Vector3>(rings * 2);
            var uvs = new List<Vector2>(rings * 2);
            var tris = new List<int>((rings - 1) * 6);
            float dist = 0f;

            for (int i = 0; i < rings; i++)
            {
                Vector3 prev = i == 0 ? localPts[0] : localPts[i - 1];
                Vector3 next = i == rings - 1 ? localPts[rings - 1] : localPts[i + 1];
                Vector3 dir = next - prev;
                dir.y = 0f;
                if (dir.sqrMagnitude < 1e-6f) dir = Vector3.forward;
                dir.Normalize();
                Vector3 side = Vector3.Cross(Vector3.up, dir) * half;

                Vector3 left = localPts[i] - side;
                Vector3 right = localPts[i] + side;
                left = ProjectLocalToSnow(go.transform, snowGo, left, lift);
                right = ProjectLocalToSnow(go.transform, snowGo, right, lift);

                if (i > 0)
                {
                    Vector3 step = localPts[i] - localPts[i - 1];
                    step.y = 0f;
                    dist += step.magnitude;
                }
                float u = dist / 0.048f;
                verts.Add(left);
                verts.Add(right);
                uvs.Add(new Vector2(u, 0f));
                uvs.Add(new Vector2(u, 1f));
            }

            for (int i = 0; i < rings - 1; i++)
            {
                int a = i * 2;
                int b = a + 1;
                int c = a + 2;
                int d = a + 3;
                // Unity CW front-facing UP (+Y): left -> nextLeft -> nextRight, left -> nextRight -> right
                tris.Add(a); tris.Add(c); tris.Add(d);
                tris.Add(a); tris.Add(d); tris.Add(b);
            }

            mesh.Clear();
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            EditorUtility.SetDirty(mesh);
            EditorUtility.SetDirty(mf);
        }

        static Vector3 ProjectLocalToSnow(Transform tr, GameObject snowGo, Vector3 localXZ, float lift)
        {
            Vector3 wp = tr.TransformPoint(new Vector3(localXZ.x, VillageMeshKit.SnowHeight(localXZ.x, localXZ.z), localXZ.z));
            float sy = RaycastSnow(snowGo, wp.x, wp.z);
            if (!float.IsNaN(sy))
                wp.y = sy + lift;
            return tr.InverseTransformPoint(wp);
        }

        static void EnsureMeshCollider(GameObject go)
        {
            var mf = go.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null) return;
            var mc = go.GetComponent<MeshCollider>();
            if (mc == null) mc = go.AddComponent<MeshCollider>();
            mc.sharedMesh = null;
            mc.sharedMesh = mf.sharedMesh;
            mc.enabled = true;
            EditorUtility.SetDirty(mc);
            EditorUtility.SetDirty(go);
        }

        static Vector3[] BuildLoopCenterline(int samples)
        {
            var pts = new Vector3[samples];
            for (int i = 0; i < samples; i++)
            {
                float a = i / (float)samples * Mathf.PI * 2f;
                pts[i] = new Vector3(Mathf.Sin(a) * StreetRadius, 0f, Mathf.Cos(a) * StreetRadius);
            }
            return pts;
        }

        static Vector3[] SubdivideLine(Vector3 a, Vector3 b, int segments)
        {
            var pts = new Vector3[segments + 1];
            for (int i = 0; i <= segments; i++)
                pts[i] = Vector3.Lerp(a, b, i / (float)segments);
            return pts;
        }

        static float PointToSegmentDistXZ(Vector3 p, Vector3 a, Vector3 b)
        {
            Vector2 p2 = new Vector2(p.x, p.z);
            Vector2 a2 = new Vector2(a.x, a.z);
            Vector2 b2 = new Vector2(b.x, b.z);
            Vector2 ab = b2 - a2;
            float lenSq = ab.sqrMagnitude;
            if (lenSq < 1e-8f) return Vector2.Distance(p2, a2);
            float t = Mathf.Clamp01(Vector2.Dot(p2 - a2, ab) / lenSq);
            return Vector2.Distance(p2, a2 + ab * t);
        }

        // ============================================================ PLAY-MODE TRAVERSAL VERIFICATION
        public static void StartWalkVerify()
        {
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Directory.CreateDirectory("Logs");
            if (File.Exists(VerifyReportPath)) File.Delete(VerifyReportPath);
            File.WriteAllText(VerifyFlagPath, "run");
            EditorApplication.isPlaying = true;
        }

        static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredPlayMode) return;
            if (!File.Exists(VerifyFlagPath) || _verifyRunning) return;
            File.Delete(VerifyFlagPath);
            _verifyRunning = true;
            var host = new GameObject("_WalkVerifierHost");
            host.AddComponent<WalkVerifyRunner>();
        }

        sealed class WalkVerifyRunner : MonoBehaviour
        {
            int _warmup = 3;
            bool _done;

            void LateUpdate()
            {
                if (_done) return;
                if (_warmup-- > 0) return;
                _done = true;
                try
                {
                    RunAllTraversalTests();
                }
                catch (Exception ex)
                {
                    File.WriteAllText(VerifyReportPath, "FAILED\n" + ex);
                    Debug.LogError(ex);
                }
                finally
                {
                    _verifyRunning = false;
                    EditorApplication.isPlaying = false;
                }
            }

            void RunAllTraversalTests()
            {
                var explorer = UnityEngine.Object.FindFirstObjectByType<SnowGlobe.SnowGlobeExplorer>();
                var village = GameObject.Find("Village");
                var cam = Camera.main;
                if (explorer == null || village == null || cam == null)
                    throw new Exception("Missing SnowGlobeExplorer, Village, or Main Camera in Play Mode.");

                Directory.CreateDirectory(PreviewFolder);
                var sb = new StringBuilder();
                sb.AppendLine("=== PLAY-MODE PLAYER TRAVERSAL VERIFICATION ===");

                int passed = 0, failed = 0;

                // 1. Full 360° Neighborhood Loop traversal
                var loopPts = new List<Vector3>();
                for (int i = 0; i <= 72; i++)
                {
                    float a = i / 72f * Mathf.PI * 2f;
                    loopPts.Add(village.transform.TransformPoint(new Vector3(Mathf.Sin(a) * StreetRadius, 0f, Mathf.Cos(a) * StreetRadius)));
                }
                if (VerifyRoute(explorer, cam, "Neighborhood Loop (360°)", loopPts, sb, null)) passed++; else failed++;

                // 2. Full 360° Park Ring traversal (use actual Park Ring mesh centerline vertices!)
                var ringGo = GameObject.Find("Park Ring");
                var ringPts = new List<Vector3>();
                if (ringGo != null && ringGo.GetComponent<MeshFilter>()?.sharedMesh != null)
                {
                    var rv = ringGo.GetComponent<MeshFilter>().sharedMesh.vertices;
                    for (int i = 0; i < rv.Length; i += 2)
                        ringPts.Add(ringGo.transform.TransformPoint((rv[i] + rv[i + 1]) * 0.5f));
                    if (ringPts.Count > 0) ringPts.Add(ringPts[0]);
                }
                if (VerifyRoute(explorer, cam, "Park Ring (360°)", ringPts, sb, "walk-01-park-ring.png")) passed++; else failed++;

                // 3. All 4 Park Path spokes (Neighborhood Loop -> Park Ring)
                var spokeSpecs = new (string name, float deg, string shot)[]
                {
                    ("Park Path South", 180f, "walk-02-park-path-south.png"),
                    ("Park Path North",   0f, null),
                    ("Park Path East",   90f, null),
                    ("Park Path West",  270f, null),
                };
                foreach (var (sName, deg, shot) in spokeSpecs)
                {
                    float rad = deg * Mathf.Deg2Rad;
                    Vector3 dir = new Vector3(Mathf.Sin(rad), 0f, Mathf.Cos(rad));
                    Vector3 a = village.transform.TransformPoint(dir * StreetRadius);
                    Vector3 b = village.transform.TransformPoint(ParkRingCenterLocal + dir * ParkRingRadius);
                    var pts = new List<Vector3>(SubdivideLine(a, b, 14));
                    if (VerifyRoute(explorer, cam, sName + " (Loop->Park)", pts, sb, shot)) passed++; else failed++;
                }

                // 4. Park Ring -> Park Gazebo (along actual Gazebo Stoop centerline up to the gazebo threshold)
                var gzStoop = GameObject.Find("Gazebo Stoop");
                if (gzStoop != null && gzStoop.GetComponent<MeshFilter>()?.sharedMesh != null)
                {
                    var gv = gzStoop.GetComponent<MeshFilter>().sharedMesh.vertices;
                    var pts = new List<Vector3>();
                    int endIdx = Mathf.Max(4, gv.Length - 8);
                    for (int i = 0; i < endIdx; i += 2)
                        pts.Add(gzStoop.transform.TransformPoint((gv[i] + gv[i + 1]) * 0.5f));
                    if (VerifyRoute(explorer, cam, "Gazebo Stoop (Park->Gazebo)", pts, sb, "walk-03-gazebo.png")) passed++; else failed++;
                }

                // 5. All 7 House Entrances (Neighborhood Loop -> exact entrance steps)
                Vector3[] loopLocal = BuildLoopCenterline(160);
                foreach (var spec in HomeSpecs)
                {
                    var home = GameObject.Find(spec.home);
                    if (home == null) { failed++; continue; }
                    Vector3 doorW = home.transform.TransformPoint(spec.localDoor);
                    Vector3 doorL = village.transform.InverseTransformPoint(doorW);
                    doorL.y = 0f;
                    Vector3 nearest = loopLocal[0];
                    float best = float.MaxValue;
                    for (int i = 0; i < loopLocal.Length; i++)
                    {
                        float d = (loopLocal[i] - doorL).sqrMagnitude;
                        if (d < best) { best = d; nearest = loopLocal[i]; }
                    }
                    Vector3 startW = village.transform.TransformPoint(nearest);
                    var pts = new List<Vector3>(SubdivideLine(startW, doorW, 12));
                    string shot = "walk-home-" + spec.stoop.Replace(" ", "-").ToLowerInvariant() + ".png";
                    if (VerifyRoute(explorer, cam, $"{spec.stoop} -> {spec.home}", pts, sb, shot)) passed++; else failed++;
                }

                sb.AppendLine($"\nSUMMARY: passed={passed} failed={failed} total={passed + failed}");
                File.WriteAllText(VerifyReportPath, sb.ToString());
            }

            bool VerifyRoute(SnowGlobe.SnowGlobeExplorer explorer, Camera cam, string label, List<Vector3> waypoints, StringBuilder sb, string shotFile)
            {
                explorer.EnterWalkImmediate(waypoints[0], waypoints[Mathf.Min(1, waypoints.Count - 1)]);
                float prevY = explorer.WalkPosition.y;
                float maxStepY = 0f;
                int steps = 0;
                int pathHits = 0;
                var blockersHit = new HashSet<string>();

                for (int w = 1; w < waypoints.Count; w++)
                {
                    Vector3 target = waypoints[w];
                    int safety = 0;
                    while (safety++ < 25)
                    {
                        bool reached = explorer.StepWalkToward(target, 0.025f, out string blocker, out bool onPath);
                        steps++;
                        if (onPath) pathHits++;
                        if (!string.IsNullOrEmpty(blocker)) blockersHit.Add(blocker);
                        float dy = Mathf.Abs(explorer.WalkPosition.y - prevY);
                        if (dy > maxStepY) maxStepY = dy;
                        prevY = explorer.WalkPosition.y;
                        if (reached) break;
                    }
                    if (shotFile != null && w == waypoints.Count / 2)
                        CaptureCam(cam, PreviewFolder + "/" + shotFile);
                }

                Vector3 finalPos = explorer.WalkPosition;
                Vector3 goal = waypoints[waypoints.Count - 1];
                float endErr = DistXZ(finalPos, goal);
                float pathPct = steps > 0 ? 100f * pathHits / steps : 0f;
                bool ok = endErr < 0.055f && blockersHit.Count == 0 && maxStepY < 0.045f && pathPct >= 80f;

                sb.AppendLine($"  [{(ok ? "PASS" : "FAIL")}] {label,-42} endErr={endErr:F4} pathCol={pathPct,5:F1}% maxStepY={maxStepY:F4} blockers={(blockersHit.Count == 0 ? "none" : string.Join(",", blockersHit))}");
                return ok;
            }

            static void CaptureCam(Camera cam, string filePath)
            {
                const int w = 1024, h = 576;
                var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
                var prev = cam.targetTexture;
                cam.targetTexture = rt;
                cam.Render();
                RenderTexture.active = rt;
                var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                tex.Apply();
                File.WriteAllBytes(filePath, tex.EncodeToPNG());
                cam.targetTexture = prev;
                RenderTexture.active = null;
                UnityEngine.Object.DestroyImmediate(tex);
                UnityEngine.Object.DestroyImmediate(rt);
            }
        }

        // ============================================================ HELPERS
        static Vector3[] GetWorldVerts(GameObject go)
        {
            if (go == null) return Array.Empty<Vector3>();
            var mf = go.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null) return Array.Empty<Vector3>();
            var v = mf.sharedMesh.vertices;
            var w = new Vector3[v.Length];
            for (int i = 0; i < v.Length; i++) w[i] = go.transform.TransformPoint(v[i]);
            return w;
        }

        static float DistXZ(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x, dz = a.z - b.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        static float MinXZDistSingle(Vector3 p, Vector3[] arr)
        {
            float best = float.MaxValue;
            for (int i = 0; i < arr.Length; i++)
            {
                float d = DistXZ(p, arr[i]);
                if (d < best) best = d;
            }
            return best;
        }

        static float MinXZDist(Vector3[] a, Vector3[] b, out Vector3 bestA, out Vector3 bestB)
        {
            bestA = Vector3.zero; bestB = Vector3.zero;
            float best = float.MaxValue;
            for (int i = 0; i < a.Length; i++)
            {
                for (int j = 0; j < b.Length; j++)
                {
                    float d = DistXZ(a[i], b[j]);
                    if (d < best) { best = d; bestA = a[i]; bestB = b[j]; }
                }
            }
            return best;
        }

        static float RaycastSnow(GameObject snowGo, float x, float z)
        {
            if (snowGo == null) return float.NaN;
            var col = snowGo.GetComponent<Collider>();
            if (col == null) return float.NaN;
            if (col.Raycast(new Ray(new Vector3(x, 4.5f, z), Vector3.down), out RaycastHit hit, 8f))
                return hit.point.y;
            return float.NaN;
        }
    }
}
