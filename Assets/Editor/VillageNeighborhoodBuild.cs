using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Adds a connected neighborhood and Denise Brooks's residence without
    /// rebuilding existing homes or overwriting Sharon's refined pavilion.
    /// Drop Logs/village-build-cmd.txt with: layout | quality
    /// </summary>
    [InitializeOnLoad]
    public static class VillageNeighborhoodBuild
    {
        const string ScenePath = "Assets/Scenes/SnowGlobe.unity";
        const string CmdPath = "Logs/village-build-cmd.txt";
        const string DonePath = "Logs/village-build-done.txt";
        const string ReportPath = "Logs/village-layout.txt";

        static VillageNeighborhoodBuild()
        {
            EditorApplication.update += Tick;
        }

        static void Tick()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
                return;
            if (!File.Exists(CmdPath) || EditorApplication.isPlaying)
                return;

            string raw = File.ReadAllText(CmdPath).Trim();
            File.Delete(CmdPath);
            if (File.Exists(DonePath))
                File.Delete(DonePath);

            try
            {
                if (raw == "layout")
                    BuildLayout();
                else if (raw == "quality")
                {
                    VillageQualityPass.Apply();
                    VillageFidelityPass.Apply();
                }
                else if (raw == "trees")
                    RestoreTreesInsideGlobe();
                else if (raw == "fidelity")
                    VillageFidelityPass.Apply();
                else
                    throw new System.Exception("Unknown village build command: " + raw);

                File.WriteAllText(DonePath, raw + "\nOK");
            }
            catch (System.Exception ex)
            {
                File.WriteAllText(DonePath, "FAILED " + raw + "\n" + ex);
                Debug.LogError(ex);
            }
        }

        [MenuItem("Snow Globe/Build Neighborhood Layout")]
        public static void BuildLayout()
        {
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            var village = GameObject.Find("Village");
            if (village == null)
                throw new System.Exception("Village root missing.");

            var palette = VillageLook.CreatePalette();
            var deniseMats = DeniseResidenceBuilder.CreateMaterials();
            SaveDenisePrefabs(deniseMats);

            var existing = village.transform.Find("Neighborhood");
            if (existing != null)
                Object.DestroyImmediate(existing.gameObject);

            var neighborhood = new GameObject("Neighborhood");
            neighborhood.transform.SetParent(village.transform, false);

            HideLegacyRoads(village.transform);
            BuildStreets(neighborhood.transform, palette, deniseMats);
            BuildSquareLife(neighborhood.transform, palette);
            PlaceDenise(neighborhood.transform, deniseMats);
            PlaceNeighborhoodProps(neighborhood.transform, palette);
            VillageHomeDress.Apply();
            RestoreTreesInsideGlobe();
            VillageFidelityPass.Apply();

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
            WriteReport();
        }

        static void SaveDenisePrefabs(DeniseResidenceBuilder.Mats mats)
        {
            var house = DeniseResidenceBuilder.BuildResidence(mats);
            PrefabUtility.SaveAsPrefabAsset(house, "Assets/Prefabs/Village/BrooksDenise.prefab");
            Object.DestroyImmediate(house);

            var patio = DeniseResidenceBuilder.BuildPatio(mats);
            PrefabUtility.SaveAsPrefabAsset(patio, "Assets/Prefabs/Village/DenisePatio.prefab");
            Object.DestroyImmediate(patio);
            AssetDatabase.SaveAssets();
        }

        static void HideLegacyRoads(Transform village)
        {
            var roads = village.Find("Snow Roads");
            if (roads != null)
                roads.gameObject.SetActive(false);
        }

        public static void RebuildStreets()
        {
            var village = GameObject.Find("Village");
            if (village == null)
                return;

            Transform neighborhood = village.transform.Find("Neighborhood");
            if (neighborhood == null)
            {
                var created = new GameObject("Neighborhood");
                created.transform.SetParent(village.transform, false);
                neighborhood = created.transform;
            }

            Transform existing = neighborhood.Find("Village Streets");
            if (existing != null)
                Object.DestroyImmediate(existing.gameObject);

            var palette = VillageLook.CreatePalette();
            var denise = DeniseResidenceBuilder.CreateMaterials();
            BuildStreets(neighborhood, palette, denise);
        }

        static void BuildStreets(Transform parent, VillageLook.Palette palette, DeniseResidenceBuilder.Mats denise)
        {
            var streets = new GameObject("Village Streets");
            streets.transform.SetParent(parent, false);

            Material brick = BrickPathMat();
            Material walk = SidewalkMat(palette);
            Material curb = palette.Stone;
            Vector3[] loop = NeighborhoodLoop();

            Street(streets, "Neighborhood Loop", brick, walk, curb, 0.086f, loop);
            AddOffsetStrip(streets, "Neighborhood Loop Snow L", loop, 0.086f, 0.026f, 0.013f, palette.Snow, 1f);
            AddOffsetStrip(streets, "Neighborhood Loop Snow R", loop, 0.086f, 0.026f, 0.013f, palette.Snow, -1f);

            PlaceStoop(streets, brick, "David Stoop", "David and Dori Retreat", loop);
            PlaceStoop(streets, brick, "Robert Stoop", "Robert Residence", loop);
            PlaceStoop(streets, brick, "Sharon Stoop", "Sharon Hawaiian Residence", loop);
            PlaceStoop(streets, brick, "Alan Stoop", "Alan Harvey Residence", loop);
            PlaceStoop(streets, brick, "John Stoop", "John Harvey Residence", loop);
            PlaceStoop(streets, brick, "Maguire Stoop", "Karen and Mike Ranch", loop);
            PlaceStoop(streets, denise.Drive, "Denise Stoop", "Denise Brooks Residence", loop);

            PlaceLoopLanterns(streets, loop);
        }

        static Vector3[] NeighborhoodLoop()
        {
            var village = GameObject.Find("Village");
            string[] homes =
            {
                "Denise Brooks Residence",
                "Robert Residence",
                "David and Dori Retreat",
                "Sharon Hawaiian Residence",
                "Alan Harvey Residence",
                "John Harvey Residence",
                "Karen and Mike Ranch"
            };

            var anchors = new System.Collections.Generic.List<Vector3>();
            foreach (string homeName in homes)
            {
                var home = GameObject.Find(homeName);
                if (home == null || village == null)
                    continue;

                Vector3 outward = -home.transform.forward;
                outward.y = 0f;
                if (outward.sqrMagnitude < 0.0001f)
                    outward = Vector3.back;
                outward.Normalize();

                Vector3 world = home.transform.position + outward * 0.30f;
                Vector3 local = village.transform.InverseTransformPoint(world);
                local.y = 0f;
                Vector3 flat = new Vector3(local.x, 0f, local.z);
                float radius = flat.magnitude;
                if (radius < 0.40f)
                    flat = flat.sqrMagnitude > 0.0001f ? flat.normalized * 0.40f : new Vector3(0f, 0f, -0.40f);
                if (radius > 0.90f)
                    flat = flat.normalized * 0.90f;
                anchors.Add(flat);
            }

            if (anchors.Count < 3)
            {
                anchors.Clear();
                for (int i = 0; i < 8; i++)
                {
                    float a = i / 8f * Mathf.PI * 2f;
                    anchors.Add(new Vector3(Mathf.Sin(a) * 0.52f, 0f, Mathf.Cos(a) * 0.52f));
                }
            }

            anchors.Sort((a, b) => Mathf.Atan2(a.x, a.z).CompareTo(Mathf.Atan2(b.x, b.z)));

            var sampled = new System.Collections.Generic.List<Vector3>();
            int count = anchors.Count;
            for (int i = 0; i < count; i++)
            {
                Vector3 p0 = anchors[(i - 1 + count) % count];
                Vector3 p1 = anchors[i];
                Vector3 p2 = anchors[(i + 1) % count];
                Vector3 p3 = anchors[(i + 2) % count];
                int steps = 8;
                for (int s = 0; s < steps; s++)
                    sampled.Add(CatmullRom(p0, p1, p2, p3, s / (float)steps));
            }

            sampled.Add(sampled[0]);
            return sampled.ToArray();
        }

        static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float t2 = t * t;
            float t3 = t2 * t;
            return 0.5f * (
                2f * p1 +
                (-p0 + p2) * t +
                (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
                (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
        }

        static void PlaceStoop(GameObject streets, Material mat, string name, string homeName, Vector3[] loop)
        {
            var home = GameObject.Find(homeName);
            var village = GameObject.Find("Village");
            if (home == null || village == null || loop == null || loop.Length == 0)
                return;

            Vector3 outward = -home.transform.forward;
            outward.y = 0f;
            if (outward.sqrMagnitude < 0.0001f)
                outward = Vector3.back;
            outward.Normalize();

            Vector3 door = village.transform.InverseTransformPoint(home.transform.position + outward * 0.16f);
            door.y = 0f;
            Vector3 nearest = loop[0];
            float best = float.MaxValue;
            for (int i = 0; i < loop.Length; i++)
            {
                float d = (loop[i] - door).sqrMagnitude;
                if (d < best)
                {
                    best = d;
                    nearest = loop[i];
                }
            }

            AddStrip(streets, name, new[] { nearest, door }, 0.034f, 0.008f, mat);
        }

        static void PlaceLoopLanterns(GameObject streets, Vector3[] loop)
        {
            if (loop == null || loop.Length < 8)
                return;

            int lamps = 8;
            for (int i = 0; i < lamps; i++)
            {
                int idx = Mathf.RoundToInt(i * (loop.Length - 1) / (float)lamps);
                Vector3 p = loop[idx];
                Vector3 inward = -new Vector3(p.x, 0f, p.z);
                if (inward.sqrMagnitude < 0.0001f)
                    inward = Vector3.back;
                inward.Normalize();
                Vector3 lamp = p + inward * 0.07f;
                PlaceOnSnow(streets.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Loop Lamp " + i, lamp.x, lamp.z, 0f, 1.08f);
            }
        }

        static void Street(GameObject parent, string name, Material street, Material walk, Material curb, float width, Vector3[] pts)
        {
            AddStrip(parent, name, pts, width, 0.007f, street);
            AddOffsetStrip(parent, name + " Walk L", pts, width, 0.020f, 0.009f, walk, 1f);
            AddOffsetStrip(parent, name + " Walk R", pts, width, 0.020f, 0.009f, walk, -1f);
            AddOffsetStrip(parent, name + " Curb L", pts, width, 0.007f, 0.012f, curb, 1f);
            AddOffsetStrip(parent, name + " Curb R", pts, width, 0.007f, 0.012f, curb, -1f);
        }

        static void AddStrip(GameObject parent, string name, Vector3[] pts, float width, float lift, Material mat)
        {
            var mesh = VillageLook.SaveVillageMesh(LiftedStrip(name, pts, width, lift), name.Replace(" ", ""));
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        }

        static void AddOffsetStrip(GameObject parent, string name, Vector3[] pts, float roadWidth, float walkWidth, float lift, Material mat, float side)
        {
            var offset = new Vector3[pts.Length];
            for (int i = 0; i < pts.Length; i++)
            {
                Vector3 dir;
                if (i == 0)
                    dir = pts[1] - pts[0];
                else if (i == pts.Length - 1)
                    dir = pts[i] - pts[i - 1];
                else
                    dir = pts[i + 1] - pts[i - 1];
                dir.y = 0f;
                Vector3 n = Vector3.Cross(Vector3.up, dir.normalized) * side;
                offset[i] = pts[i] + n * (roadWidth * 0.5f + walkWidth * 0.5f + 0.004f);
            }

            AddStrip(parent, name, offset, walkWidth, lift, mat);
        }

        static Mesh LiftedStrip(string name, Vector3[] points, float width, float lift)
        {
            var verts = new System.Collections.Generic.List<Vector3>();
            var norms = new System.Collections.Generic.List<Vector3>();
            var uvs = new System.Collections.Generic.List<Vector2>();
            var tris = new System.Collections.Generic.List<int>();
            float dist = 0f;

            for (int i = 0; i < points.Length - 1; i++)
            {
                Vector3 a = points[i];
                Vector3 b = points[i + 1];
                Vector3 dir = b - a;
                dir.y = 0f;
                if (dir.sqrMagnitude < 0.00001f)
                    continue;
                float len = dir.magnitude;
                Vector3 side = Vector3.Cross(Vector3.up, dir.normalized) * (width * 0.5f);
                Vector3 a0 = a - side;
                Vector3 a1 = a + side;
                Vector3 b0 = b - side;
                Vector3 b1 = b + side;
                a0.y = VillageMeshKit.SnowHeight(a0.x, a0.z) + lift;
                a1.y = VillageMeshKit.SnowHeight(a1.x, a1.z) + lift;
                b0.y = VillageMeshKit.SnowHeight(b0.x, b0.z) + lift;
                b1.y = VillageMeshKit.SnowHeight(b1.x, b1.z) + lift;

                int v = verts.Count;
                verts.Add(a0); verts.Add(a1); verts.Add(b1); verts.Add(b0);
                norms.Add(Vector3.up); norms.Add(Vector3.up); norms.Add(Vector3.up); norms.Add(Vector3.up);
                float u0 = dist / 0.055f;
                float u1 = (dist + len) / 0.055f;
                uvs.Add(new Vector2(u0, 0f));
                uvs.Add(new Vector2(u0, 1f));
                uvs.Add(new Vector2(u1, 1f));
                uvs.Add(new Vector2(u1, 0f));
                tris.Add(v); tris.Add(v + 2); tris.Add(v + 1);
                tris.Add(v); tris.Add(v + 3); tris.Add(v + 2);
                dist += len;
            }

            var mesh = new Mesh { name = name };
            mesh.SetVertices(verts);
            mesh.SetNormals(norms);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            return mesh;
        }

        static void BuildSquareLife(Transform parent, VillageLook.Palette palette)
        {
            var square = new GameObject("Square Furnishings");
            square.transform.SetParent(parent, false);
            PlaceOnSnow(square.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Square Walk Lamp S", 0.00f, -0.16f, 0f, 1.05f);
            PlaceBench(square.transform, palette, "Square Bench West", -0.16f, 0.02f, 90f);
            PlaceBench(square.transform, palette, "Square Bench East", 0.16f, 0.02f, -90f);
            PlaceMailbox(square.transform, palette, "Square Notice", 0.14f, -0.14f, 20f);
        }

        static void PlaceDenise(Transform parent, DeniseResidenceBuilder.Mats mats)
        {
            var lot = new GameObject("Denise Property");
            lot.transform.SetParent(parent, false);

            const float x = -0.30f;
            const float z = -0.70f;
            const float yaw = 204f;
            PlaceOnSnow(lot.transform, "Assets/Prefabs/Village/BrooksDenise.prefab", "Denise Brooks Residence", x, z, yaw, 1.85f);

            var house = GameObject.Find("Denise Brooks Residence");
            if (house != null)
            {
                var patioPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Village/DenisePatio.prefab");
                var patio = patioPrefab != null
                    ? (GameObject)PrefabUtility.InstantiatePrefab(patioPrefab)
                    : DeniseResidenceBuilder.BuildPatio(mats);
                patio.name = "Denise Patio";
                patio.transform.SetParent(lot.transform, false);
                patio.transform.localPosition = house.transform.localPosition;
                patio.transform.localRotation = house.transform.localRotation;
                patio.transform.localScale = house.transform.localScale;
            }

            PlaceOnSnow(lot.transform, "Assets/Prefabs/Village/PalmTree.prefab", "Denise Palm A", -0.50f, -0.58f, 24f, 0.78f);
            PlaceOnSnow(lot.transform, "Assets/Prefabs/Village/PalmTree.prefab", "Denise Palm B", -0.12f, -0.84f, -18f, 0.74f);
            PlaceOnSnow(lot.transform, "Assets/Prefabs/Village/VillageShrub.prefab", "Denise Hedge A", -0.44f, -0.56f, 20f, 1.05f);
            PlaceOnSnow(lot.transform, "Assets/Prefabs/Village/VillageShrub.prefab", "Denise Hedge B", -0.16f, -0.58f, -12f, 1.00f);
            PlaceOnSnow(lot.transform, "Assets/Prefabs/Village/VillageFence.prefab", "Denise Fence", -0.30f, -0.88f, 204f, 1.15f);
            PlaceOnSnow(lot.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Denise Path Lamp", -0.02f, -0.40f, 0f, 1.05f);
        }

        static void PlaceNeighborhoodProps(Transform parent, VillageLook.Palette palette)
        {
            var props = new GameObject("Neighborhood Props");
            props.transform.SetParent(parent, false);

            PlaceOnSnow(props.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Street Lamp West", -0.28f, 0.08f, 0f, 1.05f);
            PlaceOnSnow(props.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Street Lamp East", 0.28f, -0.02f, 0f, 1.05f);
            PlaceOnSnow(props.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Street Lamp North", 0.08f, 0.36f, 0f, 1.05f);
            PlaceOnSnow(props.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Street Lamp South", -0.06f, -0.26f, 0f, 1.05f);
            PlaceOnSnow(props.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Street Lamp Maguire", 0.46f, -0.08f, 0f, 1.05f);
            PlaceOnSnow(props.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Street Lamp Denise", -0.16f, -0.42f, 0f, 1.05f);
            PlaceOnSnow(props.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Street Lamp Brooks", -0.42f, 0.02f, 0f, 1.05f);
            PlaceOnSnow(props.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Street Lamp Harvey", 0.02f, 0.52f, 0f, 1.05f);

            PlaceMailbox(props.transform, palette, "Mailbox David", -0.62f, 0.16f, 70f);
            PlaceMailbox(props.transform, palette, "Mailbox Robert", -0.60f, -0.16f, 100f);
            PlaceMailbox(props.transform, palette, "Mailbox Sharon", -0.40f, 0.40f, 318f);
            PlaceMailbox(props.transform, palette, "Mailbox Alan", -0.18f, 0.64f, 188f);
            PlaceMailbox(props.transform, palette, "Mailbox John", 0.16f, 0.66f, 172f);
            PlaceMailbox(props.transform, palette, "Mailbox Maguire", 0.52f, -0.18f, -78f);
            PlaceMailbox(props.transform, palette, "Mailbox Denise", -0.22f, -0.58f, 204f);

            PlaceHedge(props.transform, palette, "Hedge Brooks West", -0.86f, 0.02f, 90f);
            PlaceHedge(props.transform, palette, "Hedge Harvey North", 0.00f, 0.88f, 0f);
            PlaceHedge(props.transform, palette, "Hedge Maguire East", 0.82f, -0.18f, 80f);

            AddLampLights(parent);
        }

        [MenuItem("Snow Globe/Restore Trees Inside Globe")]
        public static void RestoreTreesInsideGlobe()
        {
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            RestoreAuthoredTreeSpots();
            ClearTreesFromDenise();
            ClearTreesFromSquare();
            KeepTreesInsideGlobe();

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
        }

        public static void RestoreAndContainTrees()
        {
            RestoreAuthoredTreeSpots();
            KeepTreesInsideGlobe();
        }

        static void RestoreAuthoredTreeSpots()
        {
            var interior = GameObject.Find("Interior");
            var landscape = GameObject.Find("Landscape Trees");
            if (interior != null && landscape != null)
            {
                Vector3[] spots =
                {
                    new Vector3(-1.16f, 0f, -0.18f),
                    new Vector3(-1.08f, 0f, 0.42f),
                    new Vector3(-0.42f, 0f, -1.10f),
                    new Vector3(1.08f, 0f, -0.42f),
                    new Vector3(0.38f, 0f, -1.12f),
                    new Vector3(1.12f, 0f, 0.28f),
                    new Vector3(-0.78f, 0f, 0.86f),
                    new Vector3(0.72f, 0f, -0.92f)
                };
                for (int i = 0; i < landscape.transform.childCount && i < spots.Length; i++)
                {
                    Transform tree = landscape.transform.GetChild(i);
                    float y = VillageMeshKit.SnowHeight(spots[i].x, spots[i].z);
                    tree.localPosition = new Vector3(spots[i].x, y, spots[i].z);
                    tree.localScale = Vector3.one * 0.46f;
                }
            }

            var village = GameObject.Find("Village");
            var edge = GameObject.Find("Village Edge Trees");
            if (village != null && edge != null)
            {
                Vector3[] spots =
                {
                    new Vector3(-0.18f, 0f, 0.98f),
                    new Vector3(0.52f, 0f, 0.86f),
                    new Vector3(0.96f, 0f, 0.22f),
                    new Vector3(-0.96f, 0f, 0.08f)
                };
                for (int i = 0; i < edge.transform.childCount && i < spots.Length; i++)
                {
                    Transform tree = edge.transform.GetChild(i);
                    tree.localPosition = spots[i];
                    tree.localScale = Vector3.one * (0.42f + i * 0.03f);
                    KeepTreeInsideGlobe(tree);
                }
            }
        }

        static void ClearTreesFromDenise()
        {
            var house = GameObject.Find("Denise Brooks Residence");
            if (house == null)
                return;

            Vector3 center = house.transform.position;
            foreach (var tree in CollectVillageTrees())
            {
                Vector3 delta = tree.position - center;
                delta.y = 0f;
                if (delta.magnitude > 0.92f)
                    continue;

                Vector3 push = delta.sqrMagnitude < 0.0001f ? Vector3.back : delta.normalized;
                tree.position += push * 0.42f;
                KeepTreeInsideGlobe(tree);
            }

            var patio = GameObject.Find("Denise Patio");
            if (patio == null)
                return;

            Vector3 patioCenter = patio.transform.position;
            foreach (var tree in CollectVillageTrees())
            {
                Vector3 delta = tree.position - patioCenter;
                delta.y = 0f;
                if (delta.magnitude > 0.70f)
                    continue;
                Vector3 push = delta.sqrMagnitude < 0.0001f ? Vector3.forward : delta.normalized;
                tree.position += push * 0.36f;
                KeepTreeInsideGlobe(tree);
            }
        }

        static void ClearTreesFromSquare()
        {
            var tree = GameObject.Find("Communal Christmas Tree");
            if (tree == null)
                return;

            Vector3 center = tree.transform.position;
            foreach (Transform child in CollectVillageTrees())
            {
                Vector3 delta = child.position - center;
                delta.y = 0f;
                if (delta.magnitude > 0.42f)
                    continue;
                Vector3 push = delta.sqrMagnitude < 0.0001f ? Vector3.right : delta.normalized;
                child.position += push * 0.22f;
                KeepTreeInsideGlobe(child);
            }
        }

        static System.Collections.Generic.List<Transform> CollectVillageTrees()
        {
            var roots = new System.Collections.Generic.List<Transform>();
            var landscape = GameObject.Find("Landscape Trees");
            var edge = GameObject.Find("Village Edge Trees");
            if (landscape != null)
            {
                foreach (Transform child in landscape.transform)
                    roots.Add(child);
            }

            if (edge != null)
            {
                foreach (Transform child in edge.transform)
                    roots.Add(child);
            }

            return roots;
        }

        static void KeepTreesInsideGlobe()
        {
            foreach (Transform tree in CollectVillageTrees())
                KeepTreeInsideGlobe(tree);
        }

        static void KeepTreeInsideGlobe(Transform tree)
        {
            var interior = GameObject.Find("Interior");
            if (interior == null || tree == null)
                return;

            Vector3 local = interior.transform.InverseTransformPoint(tree.position);
            float radius = Mathf.Sqrt(local.x * local.x + local.z * local.z);
            const float maxRadius = 1.20f;
            if (radius > maxRadius)
            {
                float scale = maxRadius / radius;
                local.x *= scale;
                local.z *= scale;
            }

            local.y = VillageMeshKit.SnowHeight(local.x, local.z);
            tree.position = interior.transform.TransformPoint(local);
        }

        static void RemoveArchitectureDress()
        {
            string[] homes =
            {
                "David and Dori Retreat",
                "Robert Residence",
                "Alan Harvey Residence",
                "John Harvey Residence",
                "Karen and Mike Ranch",
                "Sharon Hawaiian Residence"
            };

            foreach (string homeName in homes)
            {
                var home = GameObject.Find(homeName);
                if (home == null)
                    continue;
                var dress = home.transform.Find("Architecture Dress");
                if (dress != null)
                    Object.DestroyImmediate(dress.gameObject);
            }
        }

        static void PlaceBench(Transform parent, VillageLook.Palette palette, string name, float x, float z, float yaw)
        {
            float y = VillageMeshKit.FootprintY(x, z, 0.04f);
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(x, y, z);
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            var b = new VillageMeshBaker();
            b.Box(palette.Timber, new Vector3(0f, 0.014f, 0f), new Vector3(0.050f, 0.006f, 0.016f));
            b.Box(palette.Timber, new Vector3(0f, 0.026f, 0.007f), new Vector3(0.050f, 0.016f, 0.004f));
            b.Box(palette.DarkTimber, new Vector3(-0.020f, 0.007f, 0f), new Vector3(0.004f, 0.014f, 0.014f));
            b.Box(palette.DarkTimber, new Vector3(0.020f, 0.007f, 0f), new Vector3(0.004f, 0.014f, 0.014f));
            b.Box(palette.Snow, new Vector3(0f, 0.018f, 0f), new Vector3(0.044f, 0.003f, 0.012f));
            b.Apply(root, name.Replace(" ", ""));
        }

        static void PlaceMailbox(Transform parent, VillageLook.Palette palette, string name, float x, float z, float yaw)
        {
            float y = VillageMeshKit.FootprintY(x, z, 0.02f);
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(x, y, z);
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            var b = new VillageMeshBaker();
            b.Cylinder(palette.DarkTimber, Vector3.zero, 0.003f, 0.028f, 7);
            b.Box(palette.Timber, new Vector3(0f, 0.030f, 0.004f), new Vector3(0.016f, 0.012f, 0.020f));
            b.Box(palette.OrnamentRed, new Vector3(0.009f, 0.032f, 0.004f), new Vector3(0.002f, 0.008f, 0.003f));
            b.Box(palette.Snow, new Vector3(0f, 0.037f, 0.004f), new Vector3(0.016f, 0.003f, 0.018f));
            b.Apply(root, name.Replace(" ", ""));
        }

        static void PlaceHedge(Transform parent, VillageLook.Palette palette, string name, float x, float z, float yaw)
        {
            float y = VillageMeshKit.FootprintY(x, z, 0.06f);
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(x, y, z);
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            var b = new VillageMeshBaker();
            b.Box(palette.Shrub, new Vector3(0f, 0.016f, 0f), new Vector3(0.090f, 0.028f, 0.018f));
            b.Box(palette.Snow, new Vector3(0f, 0.032f, 0f), new Vector3(0.084f, 0.006f, 0.016f));
            b.Apply(root, name.Replace(" ", ""));
        }

        static void AddLampLights(Transform neighborhood)
        {
            foreach (var lamp in neighborhood.GetComponentsInChildren<Transform>(true))
            {
                if (!lamp.name.Contains("Lamp"))
                    continue;
                if (lamp.Find("Street Glow") != null)
                    continue;
                var go = new GameObject("Street Glow");
                go.transform.SetParent(lamp, false);
                go.transform.localPosition = new Vector3(0f, 0.090f, 0f);
                var light = go.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = new Color(1f, 0.78f, 0.48f);
                light.intensity = 1.35f;
                light.range = 0.20f;
                light.shadows = LightShadows.None;
            }
        }

        static void PlaceOnSnow(Transform parent, string prefabPath, string name, float x, float z, float yaw, float scale)
        {
            float y = VillageMeshKit.FootprintY(x, z, 0.10f);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            GameObject go = prefab != null
                ? (GameObject)PrefabUtility.InstantiatePrefab(prefab)
                : new GameObject(name + " MISSING");
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(x, y, z);
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            go.transform.localScale = Vector3.one * scale;
        }

        static Vector3 P(float x, float z)
        {
            return new Vector3(x, 0f, z);
        }

        static Material BrickPathMat()
        {
            Texture2D albedo = VillageLook.BrickPathTexture();
            var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Village/VillageStreet.mat");
            if (mat == null)
            {
                mat = SnowGlobeAssetFactory.CreateLit("VillageStreet", new Color(0.62f, 0.42f, 0.32f), 0.04f, 0.28f, albedo);
                AssetDatabase.CreateAsset(mat, "Assets/Materials/Village/VillageStreet.mat");
            }

            mat.SetColor("_BaseColor", new Color(0.92f, 0.78f, 0.68f));
            mat.SetFloat("_Metallic", 0.03f);
            mat.SetFloat("_Smoothness", 0.30f);
            if (albedo != null)
                mat.SetTexture("_BaseMap", albedo);
            mat.SetTextureScale("_BaseMap", new Vector2(1.6f, 1.6f));
            EditorUtility.SetDirty(mat);
            return mat;
        }

        static Material SidewalkMat(VillageLook.Palette palette)
        {
            var existing = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Village/VillageSidewalk.mat");
            if (existing != null)
            {
                existing.SetColor("_BaseColor", new Color(0.90f, 0.86f, 0.78f));
                existing.SetFloat("_Smoothness", 0.28f);
                if (palette.Stone != null && palette.Stone.HasProperty("_BaseMap"))
                    existing.SetTexture("_BaseMap", palette.Stone.GetTexture("_BaseMap"));
                existing.SetTextureScale("_BaseMap", new Vector2(2.2f, 2.2f));
                EditorUtility.SetDirty(existing);
                return existing;
            }
            var mat = SnowGlobeAssetFactory.CreateLit("VillageSidewalk", new Color(0.90f, 0.86f, 0.78f), 0.03f, 0.28f);
            AssetDatabase.CreateAsset(mat, "Assets/Materials/Village/VillageSidewalk.mat");
            return mat;
        }

        static void WriteReport()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Neighborhood layout built.");
            Check(sb, "Denise Brooks Residence");
            Check(sb, "Denise Patio");
            Check(sb, "Denise Palm A");
            Check(sb, "Village Streets");
            Check(sb, "David and Dori Retreat");
            Check(sb, "Sharon Hawaiian Residence");
            Check(sb, "Karen and Mike Ranch");
            var sharon = GameObject.Find("Sharon Hawaiian Residence");
            sb.AppendLine("Sharon children: " + (sharon != null ? sharon.transform.childCount.ToString() : "missing"));
            File.WriteAllText(ReportPath, sb.ToString());
        }

        static void Check(System.Text.StringBuilder sb, string name)
        {
            sb.AppendLine((GameObject.Find(name) != null ? "OK  " : "MISSING  ") + name);
        }
    }
}
