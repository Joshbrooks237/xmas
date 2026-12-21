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
                else if (raw == "polish")
                {
                    VillageFidelityPass.Apply();
                    VillageEnvironmentPass.Apply();
                    EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
                    EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
                }
                else if (raw == "environment")
                {
                    if (EditorSceneManager.GetActiveScene().path != ScenePath)
                        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                    VillageEnvironmentPass.Apply();
                    EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
                    EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
                }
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
            PlaceDenise(neighborhood.transform, deniseMats);
            RelayoutVillage();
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

            RelayoutVillage();
            var palette = VillageLook.CreatePalette();
            var denise = DeniseResidenceBuilder.CreateMaterials();
            BuildStreets(neighborhood, palette, denise);
            Transform squareLife = neighborhood.Find("Square Furnishings");
            if (squareLife != null)
                Object.DestroyImmediate(squareLife.gameObject);
            BuildSquareLife(neighborhood, palette);

            Transform props = neighborhood.Find("Neighborhood Props");
            if (props != null)
                Object.DestroyImmediate(props.gameObject);
            PlaceNeighborhoodProps(neighborhood, palette);
        }

        public const float StreetRadius = 0.56f;
        public const float StreetWidth = 0.118f;

        public static void RelayoutVillage()
        {
            RelayoutLots();
            RelayoutPark();
            RelayoutYardProps();
        }

        static void RelayoutLots()
        {
            PlaceLot("Denise Brooks Residence", 180f, 0.78f, 1.85f);
            PlaceLot("Robert Residence", 232f, 0.80f, 1.85f);
            PlaceLot("David and Dori Retreat", 284f, 0.80f, 1.85f);
            PlaceLot("Sharon Hawaiian Residence", 328f, 0.78f, 1.85f);
            PlaceLot("Alan Harvey Residence", 16f, 0.80f, 1.85f);
            PlaceLot("John Harvey Residence", 58f, 0.80f, 1.85f);
            PlaceLot("Karen and Mike Ranch", 118f, 0.84f, 1.85f);

            var denise = GameObject.Find("Denise Brooks Residence");
            var patio = GameObject.Find("Denise Patio");
            if (denise != null && patio != null)
            {
                patio.transform.position = denise.transform.position;
                patio.transform.rotation = denise.transform.rotation;
                patio.transform.localScale = denise.transform.localScale;
            }
        }

        static void RelayoutPark()
        {
            var village = GameObject.Find("Village");
            if (village == null)
                return;

            var square = GameObject.Find("Village Square");
            if (square != null)
            {
                float y = VillageMeshKit.FootprintY(0f, 0.02f, 0.16f);
                square.transform.position = village.transform.TransformPoint(new Vector3(0f, y, 0.02f));
                square.transform.rotation = village.transform.rotation;
            }

            var tree = GameObject.Find("Communal Christmas Tree");
            if (tree != null)
            {
                float y = VillageMeshKit.FootprintY(0f, 0.02f, 0.12f);
                tree.transform.position = village.transform.TransformPoint(new Vector3(0f, y + 0.01f, 0.02f));
                tree.transform.rotation = village.transform.rotation;
                tree.transform.localScale = Vector3.one * 1.04f;
            }

            HideNamed("Square Pad");
            HideNamed("Brooks Courtyard");
        }

        static void RelayoutYardProps()
        {
            PlaceRelative("Robert Electric Sedan", "Robert Residence", 0.14f, 0.16f, 1.7f);
            PlaceRelative("Sharon Palm A", "Sharon Hawaiian Residence", -0.24f, 0.10f, 0.62f);
            PlaceRelative("Sharon Palm B", "Sharon Hawaiian Residence", 0.24f, 0.12f, 0.58f);
            PlaceRelative("Sharon Tropical Tree", "Sharon Hawaiian Residence", -0.26f, 0.08f, 0.64f);
            PlaceRelative("Denise Palm A", "Denise Brooks Residence", -0.26f, 0.10f, 0.64f);
            PlaceRelative("Denise Palm B", "Denise Brooks Residence", 0.26f, 0.12f, 0.60f);
            PlaceRelative("Maguire Pickup", "Karen and Mike Ranch", 0.16f, 0.18f, 1.7f);
            PlaceRelative("Cowboy Christmas Tree", "Karen and Mike Ranch", -0.18f, 0.16f, 0.92f);
            PlaceRelative("Ranch Nativity", "Karen and Mike Ranch", 0.20f, 0.08f, 1.6f);
            PlaceRelative("Roadside Travel Stop", "Karen and Mike Ranch", 0.22f, -0.18f, 1.7f);
            PlaceLot("BROOKS Entrance", 258f, 0.70f, 1.7f);
            PlaceLot("HARVEY Sign", 37f, 0.68f, 1.7f);

            PlaceNamedOnSnow("Uncle David Aggie Detail", 37f, 0.74f, 0f);
            PlaceNamedOnSnow("Longhorn Yard Marker", 22f, 0.72f, 16f);
            PlaceNamedOnSnow("Aggie Yard Marker", 52f, 0.72f, 58f);
            PlaceNamedOnSnow("Rivalry Football", 37f, 0.70f, 0f);
        }

        static void PlaceLot(string name, float angleDeg, float radius, float scale)
        {
            float rad = angleDeg * Mathf.Deg2Rad;
            float x = Mathf.Sin(rad) * radius;
            float z = Mathf.Cos(rad) * radius;
            MoveOnSnow(name, x, z, angleDeg, scale);
        }

        static void PlaceRelative(string name, string homeName, float side, float back, float scale)
        {
            var home = GameObject.Find(homeName);
            var go = GameObject.Find(name);
            var village = GameObject.Find("Village");
            if (home == null || go == null || village == null)
                return;

            Vector3 world = home.transform.position + home.transform.right * side + home.transform.forward * back;
            Vector3 local = village.transform.InverseTransformPoint(world);
            float y = VillageMeshKit.FootprintY(local.x, local.z, 0.08f);
            go.transform.position = village.transform.TransformPoint(new Vector3(local.x, y, local.z));
            go.transform.rotation = home.transform.rotation;
            go.transform.localScale = Vector3.one * scale;
        }

        static void PlaceNamedOnSnow(string name, float angleDeg, float radius, float yaw)
        {
            float rad = angleDeg * Mathf.Deg2Rad;
            MoveOnSnow(name, Mathf.Sin(rad) * radius, Mathf.Cos(rad) * radius, yaw, -1f);
        }

        static void MoveOnSnow(string name, float x, float z, float yaw, float scale)
        {
            var go = GameObject.Find(name);
            var village = GameObject.Find("Village");
            if (go == null || village == null)
                return;

            float y = VillageMeshKit.FootprintY(x, z, 0.10f);
            go.transform.position = village.transform.TransformPoint(new Vector3(x, y, z));
            go.transform.rotation = village.transform.rotation * Quaternion.Euler(0f, yaw, 0f);
            if (scale > 0f)
                go.transform.localScale = Vector3.one * scale;
        }

        static void HideNamed(string name)
        {
            var go = GameObject.Find(name);
            if (go != null)
                go.SetActive(false);
        }

        static void BuildStreets(Transform parent, VillageLook.Palette palette, DeniseResidenceBuilder.Mats denise)
        {
            var streets = new GameObject("Village Streets");
            streets.transform.SetParent(parent, false);

            Material brick = BrickPathMat();
            Material walk = SidewalkMat(palette);
            Material curb = palette.Stone;
            Vector3[] loop = NeighborhoodLoop();

            Street(streets, "Neighborhood Loop", brick, walk, curb, StreetWidth, loop);
            AddOffsetStrip(streets, "Neighborhood Loop Snow L", loop, StreetWidth, 0.030f, 0.013f, palette.Snow, 1f);
            AddOffsetStrip(streets, "Neighborhood Loop Snow R", loop, StreetWidth, 0.030f, 0.013f, palette.Snow, -1f);

            BuildParkPaths(streets, brick, walk);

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
            const int samples = 80;
            var pts = new Vector3[samples + 1];
            for (int i = 0; i <= samples; i++)
            {
                float a = i / (float)samples * Mathf.PI * 2f;
                pts[i] = new Vector3(Mathf.Sin(a) * StreetRadius, 0f, Mathf.Cos(a) * StreetRadius);
            }

            return pts;
        }

        static void BuildParkPaths(GameObject streets, Material brick, Material walk)
        {
            Vector3[] ring = ParkRing(0.22f, 48);
            Street(streets, "Park Ring", brick, walk, walk, 0.058f, ring);

            float inner = StreetRadius - StreetWidth * 0.5f - 0.02f;
            AddParkSpoke(streets, brick, "Park Path South", 180f, inner, 0.24f);
            AddParkSpoke(streets, brick, "Park Path West", 270f, inner, 0.24f);
            AddParkSpoke(streets, brick, "Park Path North", 0f, inner, 0.24f);
            AddParkSpoke(streets, brick, "Park Path East", 90f, inner, 0.24f);
        }

        static Vector3[] ParkRing(float radius, int samples)
        {
            var pts = new Vector3[samples + 1];
            for (int i = 0; i <= samples; i++)
            {
                float a = i / (float)samples * Mathf.PI * 2f;
                pts[i] = new Vector3(Mathf.Sin(a) * radius, 0f, 0.02f + Mathf.Cos(a) * radius);
            }

            return pts;
        }

        static void AddParkSpoke(GameObject streets, Material brick, string name, float angleDeg, float outer, float inner)
        {
            float rad = angleDeg * Mathf.Deg2Rad;
            Vector3 dir = new Vector3(Mathf.Sin(rad), 0f, Mathf.Cos(rad));
            Vector3 a = dir * outer;
            Vector3 b = dir * inner + new Vector3(0f, 0f, 0.02f);
            AddStrip(streets, name, new[] { a, Vector3.Lerp(a, b, 0.5f), b }, 0.058f, 0.008f, brick);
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

            float[] lampAngles = { 37f, 88f, 149f, 206f, 258f, 306f, 352f };
            for (int i = 0; i < lampAngles.Length; i++)
            {
                float rad = lampAngles[i] * Mathf.Deg2Rad;
                Vector3 p = new Vector3(Mathf.Sin(rad) * StreetRadius, 0f, Mathf.Cos(rad) * StreetRadius);
                Vector3 inward = -new Vector3(p.x, 0f, p.z);
                if (inward.sqrMagnitude < 0.0001f)
                    inward = Vector3.back;
                inward.Normalize();
                Vector3 lamp = p + inward * 0.07f;
                PlaceOnSnow(streets.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Loop Lamp " + i, lamp.x, lamp.z, 0f, 0.94f);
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

            if ((pts[0] - pts[pts.Length - 1]).sqrMagnitude < 0.0000001f)
                offset[offset.Length - 1] = offset[0];

            AddStrip(parent, name, offset, walkWidth, lift, mat);
        }

        static Mesh LiftedStrip(string name, Vector3[] points, float width, float lift)
        {
            var verts = new System.Collections.Generic.List<Vector3>();
            var norms = new System.Collections.Generic.List<Vector3>();
            var uvs = new System.Collections.Generic.List<Vector2>();
            var tris = new System.Collections.Generic.List<int>();
            if (points == null || points.Length < 2)
                return new Mesh { name = name };

            bool closed = (points[0] - points[points.Length - 1]).sqrMagnitude < 0.0000001f;
            int rings = closed ? points.Length - 1 : points.Length;
            float dist = 0f;
            float half = width * 0.5f;

            for (int i = 0; i < rings; i++)
            {
                Vector3 prev = points[i == 0 ? (closed ? rings - 1 : 0) : i - 1];
                Vector3 next = points[i == rings - 1 ? (closed ? 0 : rings - 1) : i + 1];
                if (!closed && i == 0)
                    next = points[1];
                if (!closed && i == rings - 1)
                    prev = points[rings - 2];

                Vector3 dir = next - prev;
                dir.y = 0f;
                if (dir.sqrMagnitude < 0.00001f)
                    dir = Vector3.forward;
                dir.Normalize();
                Vector3 side = Vector3.Cross(Vector3.up, dir) * half;
                Vector3 left = points[i] - side;
                Vector3 right = points[i] + side;
                left.y = VillageMeshKit.SnowHeight(left.x, left.z) + lift;
                right.y = VillageMeshKit.SnowHeight(right.x, right.z) + lift;

                if (i > 0)
                {
                    Vector3 step = points[i] - points[i - 1];
                    step.y = 0f;
                    dist += step.magnitude;
                }

                float u = dist / 0.048f;
                verts.Add(left);
                verts.Add(right);
                norms.Add(Vector3.up);
                norms.Add(Vector3.up);
                uvs.Add(new Vector2(u, 0f));
                uvs.Add(new Vector2(u, 1f));
            }

            int segs = closed ? rings : rings - 1;
            for (int i = 0; i < segs; i++)
            {
                int a = i * 2;
                int b = ((i + 1) % rings) * 2;
                tris.Add(a); tris.Add(b + 1); tris.Add(a + 1);
                tris.Add(a); tris.Add(b); tris.Add(b + 1);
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

            PlaceGazebo(square.transform, palette, 0.28f, 0.16f, -70f);
            PlaceGazeboGarland(square.transform, palette, 0.28f, 0.16f);

            PlaceOnSnow(square.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Park Lamp W", -0.34f, 0.10f, 0f, 0.96f);
            PlaceOnSnow(square.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Park Lamp E", 0.34f, -0.08f, 0f, 0.96f);

            PlaceBench(square.transform, palette, "Park Bench SW", -0.18f, -0.18f, 45f);
            PlaceBench(square.transform, palette, "Park Bench SE", 0.18f, -0.18f, -45f);
            PlaceBench(square.transform, palette, "Park Bench NW", -0.18f, 0.22f, 135f);
            PlaceBench(square.transform, palette, "Park Bench NE", 0.18f, 0.22f, -135f);
            PlaceMailbox(square.transform, palette, "Park Notice", 0.20f, -0.30f, 20f);

            PlaceOnSnow(square.transform, "Assets/Prefabs/Village/VillageShrub.prefab", "Park Shrub A", -0.30f, -0.24f, 20f, 1.05f);
            PlaceOnSnow(square.transform, "Assets/Prefabs/Village/VillageShrub.prefab", "Park Shrub B", 0.30f, -0.24f, -16f, 1.00f);
            PlaceOnSnow(square.transform, "Assets/Prefabs/Village/VillageShrub.prefab", "Park Shrub C", -0.28f, 0.28f, 40f, 0.98f);
            PlaceOnSnow(square.transform, "Assets/Prefabs/Village/VillageShrub.prefab", "Park Shrub D", 0.28f, 0.28f, -30f, 1.02f);

            PlaceSnowman(square.transform, palette, "Park Snowman Papa", -0.18f, -0.32f, 155f, 0.56f, palette.Maroon, true, true);
            PlaceSnowman(square.transform, palette, "Park Snowman Mama", -0.26f, -0.28f, 140f, 0.50f, palette.BurntOrange, false, false);
            PlaceSnowman(square.transform, palette, "Park Snowman Kid", -0.21f, -0.37f, 168f, 0.42f, palette.TexasBlue, false, false);
            PlaceSnowman(square.transform, palette, "Park Snowman Gazebo", 0.32f, 0.12f, 230f, 0.48f, palette.TexasRed, true, false);
            PlacePresent(square.transform, palette, "Park Gift A", -0.15f, -0.40f, 18f, palette.OrnamentRed);
            PlacePresent(square.transform, palette, "Park Gift B", -0.25f, -0.36f, -24f, palette.OrnamentGold);
            PlacePresent(square.transform, palette, "Park Gift C", -0.19f, -0.42f, 40f, palette.Garland);
            PlaceSled(square.transform, palette, "Park Sled", -0.31f, -0.34f, 70f);
            PlaceSnowballPile(square.transform, palette, "Park Snowballs", -0.13f, -0.36f);
            PlaceCandyCane(square.transform, palette, "Park Cane S", 0.00f, -0.43f, 0f);
            PlaceCandyCane(square.transform, palette, "Park Cane N", 0.00f, 0.43f, 180f);
            PlaceCandyCane(square.transform, palette, "Park Cane W", -0.43f, 0.00f, 90f);
            PlaceCandyCane(square.transform, palette, "Park Cane E", 0.43f, 0.00f, -90f);
        }

        static void PlaceGazeboGarland(Transform parent, VillageLook.Palette palette, float x, float z)
        {
            float y = VillageMeshKit.FootprintY(x, z, 0.08f);
            var root = new GameObject("Park Gazebo Garland");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(x, y, z);
            var b = new VillageMeshBaker();
            b.Torus(palette.Garland, new Vector3(0f, 0.078f, 0f), 0.056f, 0.0042f, Vector3.up);
            b.Torus(palette.OrnamentGold, new Vector3(0f, 0.078f, 0f), 0.056f, 0.0016f, Vector3.up);
            b.Apply(root, "ParkGazeboGarland");
        }

        static void PlaceGazebo(Transform parent, VillageLook.Palette palette, float x, float z, float yaw)
        {
            float y = VillageMeshKit.FootprintY(x, z, 0.08f);
            var root = new GameObject("Park Gazebo");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(x, y, z);
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

            var b = new VillageMeshBaker();
            b.Cylinder(palette.Stone, Vector3.zero, 0.072f, 0.010f, 20);
            b.Cylinder(palette.Timber, new Vector3(0f, 0.010f, 0f), 0.064f, 0.006f, 20);
            for (int i = 0; i < 6; i++)
            {
                float a = i / 6f * Mathf.PI * 2f;
                Vector3 post = new Vector3(Mathf.Cos(a) * 0.052f, 0.016f, Mathf.Sin(a) * 0.052f);
                b.Cylinder(palette.WhiteTrim, post, 0.0045f, 0.070f, 12);
            }

            b.Cylinder(palette.DarkTimber, new Vector3(0f, 0.084f, 0f), 0.070f, 0.008f, 18);
            b.Cone(palette.Shingle, new Vector3(0f, 0.090f, 0f), 0.078f, 0.046f, 18);
            b.Cone(palette.Snow, new Vector3(0f, 0.104f, 0f), 0.070f, 0.028f, 18);
            b.Sphere(palette.OrnamentGold, new Vector3(0f, 0.138f, 0f), 0.008f, 12, 8);
            b.Sphere(palette.Lantern, new Vector3(0f, 0.048f, 0f), 0.008f, 14, 10);
            b.Apply(root, "ParkGazebo");
        }

        static void PlaceDenise(Transform parent, DeniseResidenceBuilder.Mats mats)
        {
            var lot = new GameObject("Denise Property");
            lot.transform.SetParent(parent, false);

            const float x = 0.00f;
            const float z = -0.78f;
            const float yaw = 180f;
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

            PlaceOnSnow(lot.transform, "Assets/Prefabs/Village/PalmTree.prefab", "Denise Palm A", -0.18f, -0.90f, 24f, 0.78f);
            PlaceOnSnow(lot.transform, "Assets/Prefabs/Village/PalmTree.prefab", "Denise Palm B", 0.18f, -0.90f, -18f, 0.74f);
            PlaceOnSnow(lot.transform, "Assets/Prefabs/Village/VillageShrub.prefab", "Denise Hedge A", -0.16f, -0.70f, 20f, 1.05f);
            PlaceOnSnow(lot.transform, "Assets/Prefabs/Village/VillageShrub.prefab", "Denise Hedge B", 0.16f, -0.70f, -12f, 1.00f);
            PlaceOnSnow(lot.transform, "Assets/Prefabs/Village/VillageFence.prefab", "Denise Fence", 0.00f, -0.94f, 180f, 1.15f);
            PlaceOnSnow(lot.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Denise Path Lamp", 0.24f, -0.62f, 0f, 0.92f);
        }

        static void PlaceNeighborhoodProps(Transform parent, VillageLook.Palette palette)
        {
            var props = new GameObject("Neighborhood Props");
            props.transform.SetParent(parent, false);

            PlaceMailboxAtHome(props.transform, palette, "Mailbox David", "David and Dori Retreat");
            PlaceMailboxAtHome(props.transform, palette, "Mailbox Robert", "Robert Residence");
            PlaceMailboxAtHome(props.transform, palette, "Mailbox Sharon", "Sharon Hawaiian Residence");
            PlaceMailboxAtHome(props.transform, palette, "Mailbox Alan", "Alan Harvey Residence");
            PlaceMailboxAtHome(props.transform, palette, "Mailbox John", "John Harvey Residence");
            PlaceMailboxAtHome(props.transform, palette, "Mailbox Maguire", "Karen and Mike Ranch");
            PlaceMailboxAtHome(props.transform, palette, "Mailbox Denise", "Denise Brooks Residence");

            PlaceHedge(props.transform, palette, "Hedge West", -0.92f, 0.02f, 90f);
            PlaceHedge(props.transform, palette, "Hedge North", 0.00f, 0.94f, 0f);
            PlaceHedge(props.transform, palette, "Hedge East", 0.94f, -0.08f, 80f);
            PlaceHedge(props.transform, palette, "Hedge South", 0.22f, -0.94f, 180f);

            PlaceYardSnowman(props.transform, palette, "Snowman Denise", "Denise Brooks Residence", 0.15f, 0.18f, 0.50f, palette.TexasRed, true);
            PlaceYardSnowman(props.transform, palette, "Snowman Robert", "Robert Residence", -0.14f, 0.17f, 0.50f, palette.Steel, false);
            PlaceYardSnowman(props.transform, palette, "Snowman David", "David and Dori Retreat", 0.15f, 0.20f, 0.52f, palette.Maroon, true);
            PlaceYardSnowman(props.transform, palette, "Snowman Sharon", "Sharon Hawaiian Residence", -0.14f, 0.17f, 0.50f, palette.FlowerPink, false);
            PlaceYardSnowman(props.transform, palette, "Snowman Alan", "Alan Harvey Residence", -0.14f, 0.17f, 0.52f, palette.BurntOrange, true);
            PlaceYardSnowman(props.transform, palette, "Snowman John", "John Harvey Residence", 0.14f, 0.17f, 0.50f, palette.Maroon, false);
            PlaceYardSnowman(props.transform, palette, "Snowman Maguire", "Karen and Mike Ranch", 0.18f, 0.22f, 0.52f, palette.TexasBlue, true);

            PlaceYardGift(props.transform, palette, "Gift Denise", "Denise Brooks Residence", -0.14f, 0.16f, palette.TexasRed);
            PlaceYardGift(props.transform, palette, "Gift Robert", "Robert Residence", 0.13f, 0.16f, palette.Steel);
            PlaceYardGift(props.transform, palette, "Gift David", "David and Dori Retreat", -0.13f, 0.16f, palette.Maroon);
            PlaceYardGift(props.transform, palette, "Gift Sharon", "Sharon Hawaiian Residence", 0.13f, 0.16f, palette.FlowerPink);
            PlaceYardGift(props.transform, palette, "Gift Alan", "Alan Harvey Residence", 0.13f, 0.16f, palette.BurntOrange);
            PlaceYardGift(props.transform, palette, "Gift John", "John Harvey Residence", -0.13f, 0.16f, palette.UtGold);
            PlaceYardGift(props.transform, palette, "Gift Maguire", "Karen and Mike Ranch", -0.16f, 0.18f, palette.TexasBlue);

            PlaceLoopCandyCanes(props.transform, palette);

            PlaceYardShrub(props.transform, "Yard Shrub Denise", "Denise Brooks Residence", -0.30f);
            PlaceYardShrub(props.transform, "Yard Shrub Robert", "Robert Residence", 0.30f);
            PlaceYardShrub(props.transform, "Yard Shrub David", "David and Dori Retreat", -0.30f);
            PlaceYardShrub(props.transform, "Yard Shrub Sharon", "Sharon Hawaiian Residence", 0.30f);
            PlaceYardShrub(props.transform, "Yard Shrub Alan", "Alan Harvey Residence", -0.28f);
            PlaceYardShrub(props.transform, "Yard Shrub John", "John Harvey Residence", 0.28f);
            PlaceYardShrub(props.transform, "Yard Shrub Maguire", "Karen and Mike Ranch", -0.36f);

            PlaceSnowDrifts(props.transform, palette);
            PlaceStoopSnow(props.transform, palette);
            AddLampLights(parent);
        }

        static bool TryYardLocal(string homeName, float along, float side, out Vector3 local, out float yaw)
        {
            local = Vector3.zero;
            yaw = 0f;
            var home = GameObject.Find(homeName);
            var village = GameObject.Find("Village");
            if (home == null || village == null)
                return false;

            Vector3 outward = -home.transform.forward;
            outward.y = 0f;
            if (outward.sqrMagnitude < 0.0001f)
                outward = Vector3.back;
            outward.Normalize();

            Vector3 right = home.transform.right;
            right.y = 0f;
            if (right.sqrMagnitude < 0.0001f)
                right = Vector3.right;
            right.Normalize();

            Vector3 world = home.transform.position + outward * along + right * side;
            local = village.transform.InverseTransformPoint(world);
            local.y = 0f;

            float radius = Mathf.Sqrt(local.x * local.x + local.z * local.z);
            float minRadius = StreetRadius + StreetWidth * 0.5f + 0.030f;
            if (radius > 0.05f && radius < minRadius)
            {
                local.x *= minRadius / radius;
                local.z *= minRadius / radius;
            }

            Vector3 face = village.transform.InverseTransformDirection(outward);
            yaw = Mathf.Atan2(face.x, face.z) * Mathf.Rad2Deg;
            return true;
        }

        static void PlaceYardSnowman(Transform parent, VillageLook.Palette palette, string name, string homeName, float side, float along, float scale, Material scarf, bool topHat)
        {
            if (!TryYardLocal(homeName, along, side, out Vector3 local, out float yaw))
                return;
            PlaceSnowman(parent, palette, name, local.x, local.z, yaw, scale, scarf, topHat, false);
        }

        static void PlaceYardGift(Transform parent, VillageLook.Palette palette, string name, string homeName, float side, float along, Material wrap)
        {
            if (!TryYardLocal(homeName, along, side, out Vector3 local, out float yaw))
                return;
            PlacePresent(parent, palette, name, local.x, local.z, yaw, wrap);
        }

        static void PlaceYardShrub(Transform parent, string name, string homeName, float side)
        {
            var home = GameObject.Find(homeName);
            var village = GameObject.Find("Village");
            if (home == null || village == null)
                return;

            Vector3 outward = -home.transform.forward;
            outward.y = 0f;
            if (outward.sqrMagnitude < 0.0001f)
                outward = Vector3.back;
            outward.Normalize();
            Vector3 world = home.transform.position + outward * 0.08f + home.transform.right * side;
            Vector3 local = village.transform.InverseTransformPoint(world);
            PlaceOnSnow(parent, "Assets/Prefabs/Village/VillageShrub.prefab", name, local.x, local.z, home.transform.eulerAngles.y, 1.08f);
        }

        static void PlaceSnowDrifts(Transform parent, VillageLook.Palette palette)
        {
            float[] angles = { 8f, 42f, 78f, 112f, 148f, 188f, 222f, 258f, 292f, 328f };
            for (int i = 0; i < angles.Length; i++)
            {
                float rad = angles[i] * Mathf.Deg2Rad;
                float radius = 1.04f + (i % 3) * 0.03f;
                PlaceSnowDrift(parent, palette, "Snow Drift " + i, Mathf.Sin(rad) * radius, Mathf.Cos(rad) * radius, 0.92f + (i % 2) * 0.12f);
            }
        }

        static void PlaceLoopCandyCanes(Transform parent, VillageLook.Palette palette)
        {
            float[] angles = { 8f, 48f, 96f, 142f, 188f, 236f, 278f, 322f };
            for (int i = 0; i < angles.Length; i++)
            {
                float rad = angles[i] * Mathf.Deg2Rad;
                float radius = StreetRadius + StreetWidth * 0.5f + 0.024f;
                PlaceCandyCane(parent, palette, "Loop Cane " + i, Mathf.Sin(rad) * radius, Mathf.Cos(rad) * radius, angles[i]);
            }
        }

        static void PlaceSnowDrift(Transform parent, VillageLook.Palette palette, string name, float x, float z, float scale)
        {
            float y = VillageMeshKit.FootprintY(x, z, 0.06f);
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(x, y, z);
            root.transform.localScale = new Vector3(scale, scale * 0.42f, scale * 0.78f);
            Material packed = PackedSnow();
            var b = new VillageMeshBaker();
            b.Sphere(packed, new Vector3(0f, 0.018f, 0f), 0.028f, 20, 14);
            b.Sphere(packed, new Vector3(0.016f, 0.014f, 0.008f), 0.020f, 16, 12);
            b.Apply(root, name.Replace(" ", ""));
        }

        static void PlaceSnowman(Transform parent, VillageLook.Palette palette, string name, float x, float z, float yaw, float scale, Material scarf, bool topHat, bool broom)
        {
            float y = VillageMeshKit.FootprintY(x, z, 0.05f);
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(x, y, z);
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            root.transform.localScale = Vector3.one * scale;

            Material packed = PackedSnow();
            var b = new VillageMeshBaker();
            b.Sphere(packed, new Vector3(0f, 0.006f, 0f), 0.034f, 22, 12);
            b.Sphere(packed, new Vector3(0.016f, 0.005f, 0.010f), 0.016f, 14, 10);
            b.Sphere(packed, new Vector3(-0.014f, 0.005f, -0.008f), 0.014f, 14, 10);

            b.Sphere(packed, new Vector3(0f, 0.028f, 0f), 0.034f, 32, 22);
            b.Sphere(packed, new Vector3(0f, 0.074f, 0f), 0.026f, 30, 20);
            b.Sphere(packed, new Vector3(0f, 0.114f, 0f), 0.020f, 28, 18);

            b.Sphere(palette.Tire, new Vector3(-0.0066f, 0.119f, 0.0168f), 0.0025f, 12, 8);
            b.Sphere(palette.Tire, new Vector3(0.0066f, 0.119f, 0.0168f), 0.0025f, 12, 8);
            b.Sphere(packed, new Vector3(-0.0058f, 0.1202f, 0.0186f), 0.0009f, 8, 6);
            b.Sphere(packed, new Vector3(0.0074f, 0.1202f, 0.0186f), 0.0009f, 8, 6);
            b.CylinderBetween(palette.BurntOrange, new Vector3(0f, 0.114f, 0.018f), new Vector3(0f, 0.112f, 0.038f), 0.0031f, 0.0008f, 12);
            for (int i = 0; i < 5; i++)
            {
                float t = (i - 2) / 2f;
                b.Sphere(palette.Tire, new Vector3(t * 0.0068f, 0.1084f - t * t * 0.0030f, 0.0178f), 0.0017f, 8, 6);
            }

            b.Sphere(palette.Tire, new Vector3(0f, 0.086f, 0.0246f), 0.0025f, 10, 8);
            b.Sphere(palette.Tire, new Vector3(0f, 0.073f, 0.0254f), 0.0025f, 10, 8);
            b.Sphere(palette.Tire, new Vector3(0f, 0.040f, 0.0322f), 0.0029f, 10, 8);
            b.Sphere(palette.Tire, new Vector3(0f, 0.027f, 0.0330f), 0.0029f, 10, 8);

            b.CylinderBetween(palette.DarkTimber, new Vector3(-0.024f, 0.078f, 0.002f), new Vector3(-0.060f, 0.096f, 0.012f), 0.0028f, 0.0018f, 8);
            b.CylinderBetween(palette.DarkTimber, new Vector3(0.024f, 0.078f, 0.002f), new Vector3(0.060f, 0.096f, 0.012f), 0.0028f, 0.0018f, 8);
            b.CylinderBetween(palette.DarkTimber, new Vector3(-0.060f, 0.096f, 0.012f), new Vector3(-0.070f, 0.108f, 0.006f), 0.0014f, 0.0009f, 6);
            b.CylinderBetween(palette.DarkTimber, new Vector3(-0.060f, 0.096f, 0.012f), new Vector3(-0.072f, 0.092f, 0.018f), 0.0014f, 0.0009f, 6);
            b.CylinderBetween(palette.DarkTimber, new Vector3(0.060f, 0.096f, 0.012f), new Vector3(0.070f, 0.108f, 0.006f), 0.0014f, 0.0009f, 6);
            b.CylinderBetween(palette.DarkTimber, new Vector3(0.060f, 0.096f, 0.012f), new Vector3(0.072f, 0.092f, 0.018f), 0.0014f, 0.0009f, 6);
            b.Sphere(scarf, new Vector3(-0.062f, 0.097f, 0.013f), 0.0054f, 12, 8);
            b.Sphere(scarf, new Vector3(0.062f, 0.097f, 0.013f), 0.0054f, 12, 8);

            b.Torus(scarf, new Vector3(0f, 0.096f, 0f), 0.0210f, 0.0050f, Vector3.up, 22, 10);
            b.Sphere(scarf, new Vector3(0.010f, 0.090f, 0.018f), 0.0062f, 12, 8);
            b.CylinderBetween(scarf, new Vector3(0.012f, 0.088f, 0.018f), new Vector3(0.014f, 0.062f, 0.016f), 0.0046f, 0.0038f, 10);
            b.CylinderBetween(scarf, new Vector3(0.014f, 0.062f, 0.016f), new Vector3(0.016f, 0.050f, 0.014f), 0.0038f, 0.0032f, 10);

            if (topHat)
            {
                b.Cylinder(palette.Tire, new Vector3(0f, 0.130f, 0f), 0.023f, 0.0036f, 20);
                b.Cylinder(palette.Tire, new Vector3(0f, 0.133f, 0f), 0.0148f, 0.026f, 20);
                b.Cylinder(palette.OrnamentGold, new Vector3(0f, 0.139f, 0f), 0.0154f, 0.0036f, 20);
                b.Sphere(packed, new Vector3(0f, 0.160f, 0f), 0.0046f, 12, 8);
            }
            else
            {
                b.Sphere(scarf, new Vector3(0f, 0.136f, 0f), 0.0164f, 22, 14);
                b.Torus(scarf, new Vector3(0f, 0.128f, 0f), 0.0176f, 0.0028f, Vector3.up, 18, 8);
                b.Sphere(packed, new Vector3(0f, 0.152f, 0f), 0.0056f, 12, 8);
            }

            if (broom)
            {
                b.CylinderBetween(palette.Timber, new Vector3(0.062f, 0.098f, 0.014f), new Vector3(0.076f, 0.012f, 0.024f), 0.0022f, 0.0018f, 8);
                b.CylinderBetween(palette.Cedar, new Vector3(0.076f, 0.012f, 0.024f), new Vector3(0.082f, 0.002f, 0.030f), 0.0074f, 0.0092f, 10);
            }

            b.Apply(root, name.Replace(" ", ""));
        }

        static Material PackedSnow()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Village/PackedSnow.mat");
            if (mat == null)
            {
                mat = SnowGlobeAssetFactory.CreateLit("PackedSnow", new Color(0.97f, 0.98f, 1f), 0.01f, 0.18f);
                AssetDatabase.CreateAsset(mat, "Assets/Materials/Village/PackedSnow.mat");
            }

            var snow = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Snow.mat");
            mat.SetColor("_BaseColor", new Color(0.95f, 0.97f, 1f));
            mat.SetFloat("_Metallic", 0.02f);
            mat.SetFloat("_Smoothness", 0.26f);
            if (snow != null)
            {
                mat.SetTexture("_BaseMap", snow.GetTexture("_BaseMap"));
                mat.SetTexture("_BumpMap", snow.GetTexture("_BumpMap"));
                mat.EnableKeyword("_NORMALMAP");
                mat.SetFloat("_BumpScale", 0.36f);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        static void PlacePresent(Transform parent, VillageLook.Palette palette, string name, float x, float z, float yaw, Material wrap)
        {
            float y = VillageMeshKit.FootprintY(x, z, 0.02f);
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(x, y, z);
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            var b = new VillageMeshBaker();
            b.Box(wrap, new Vector3(0f, 0.012f, 0f), new Vector3(0.024f, 0.020f, 0.020f));
            b.Box(palette.OrnamentGold, new Vector3(0f, 0.012f, 0f), new Vector3(0.025f, 0.004f, 0.004f));
            b.Box(palette.OrnamentGold, new Vector3(0f, 0.012f, 0f), new Vector3(0.004f, 0.021f, 0.021f));
            b.Sphere(palette.OrnamentGold, new Vector3(-0.005f, 0.026f, 0f), 0.0044f, 10, 8);
            b.Sphere(palette.OrnamentGold, new Vector3(0.005f, 0.026f, 0f), 0.0044f, 10, 8);
            b.Sphere(palette.OrnamentGold, new Vector3(0f, 0.027f, 0f), 0.0032f, 10, 8);
            b.Box(palette.Snow, new Vector3(0f, 0.023f, 0f), new Vector3(0.022f, 0.003f, 0.018f));
            b.Apply(root, name.Replace(" ", ""));
        }

        static void PlaceSled(Transform parent, VillageLook.Palette palette, string name, float x, float z, float yaw)
        {
            float y = VillageMeshKit.FootprintY(x, z, 0.04f);
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(x, y, z);
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            var b = new VillageMeshBaker();
            b.Box(palette.Timber, new Vector3(0f, 0.012f, 0f), new Vector3(0.028f, 0.004f, 0.062f));
            b.Box(palette.OrnamentRed, new Vector3(0f, 0.015f, 0f), new Vector3(0.024f, 0.003f, 0.056f));
            b.CylinderBetween(palette.DarkTimber, new Vector3(-0.012f, 0.006f, -0.028f), new Vector3(-0.012f, 0.006f, 0.030f), 0.0022f, 0.0022f, 8);
            b.CylinderBetween(palette.DarkTimber, new Vector3(0.012f, 0.006f, -0.028f), new Vector3(0.012f, 0.006f, 0.030f), 0.0022f, 0.0022f, 8);
            b.CylinderBetween(palette.DarkTimber, new Vector3(-0.012f, 0.006f, 0.030f), new Vector3(-0.012f, 0.016f, 0.036f), 0.0022f, 0.0018f, 8);
            b.CylinderBetween(palette.DarkTimber, new Vector3(0.012f, 0.006f, 0.030f), new Vector3(0.012f, 0.016f, 0.036f), 0.0022f, 0.0018f, 8);
            b.Apply(root, name.Replace(" ", ""));
        }

        static void PlaceCandyCane(Transform parent, VillageLook.Palette palette, string name, float x, float z, float yaw)
        {
            float y = VillageMeshKit.FootprintY(x, z, 0.02f);
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(x, y, z);
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            root.transform.localScale = Vector3.one * 0.82f;
            var b = new VillageMeshBaker();
            for (int i = 0; i < 8; i++)
            {
                Material stripe = i % 2 == 0 ? palette.OrnamentRed : palette.WhiteTrim;
                b.Cylinder(stripe, new Vector3(0f, 0.006f + i * 0.008f, 0f), 0.0034f, 0.0082f, 12);
            }

            b.CylinderBetween(palette.OrnamentRed, new Vector3(0f, 0.070f, 0f), new Vector3(0.008f, 0.078f, 0f), 0.0034f, 0.0032f, 10);
            b.CylinderBetween(palette.WhiteTrim, new Vector3(0.008f, 0.078f, 0f), new Vector3(0.016f, 0.074f, 0f), 0.0032f, 0.0030f, 10);
            b.CylinderBetween(palette.OrnamentRed, new Vector3(0.016f, 0.074f, 0f), new Vector3(0.018f, 0.066f, 0f), 0.0030f, 0.0028f, 10);
            b.Apply(root, name.Replace(" ", ""));
        }

        static void PlaceSnowballPile(Transform parent, VillageLook.Palette palette, string name, float x, float z)
        {
            float y = VillageMeshKit.FootprintY(x, z, 0.03f);
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(x, y, z);
            Material packed = PackedSnow();
            var b = new VillageMeshBaker();
            b.Sphere(packed, new Vector3(0f, 0.010f, 0f), 0.010f, 16, 12);
            b.Sphere(packed, new Vector3(0.012f, 0.009f, 0.006f), 0.009f, 14, 10);
            b.Sphere(packed, new Vector3(-0.010f, 0.008f, 0.008f), 0.008f, 14, 10);
            b.Sphere(packed, new Vector3(0.004f, 0.018f, 0.002f), 0.008f, 14, 10);
            b.Apply(root, name.Replace(" ", ""));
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
                    new Vector3(-1.02f, 0f, -0.18f),
                    new Vector3(-0.96f, 0f, 0.54f),
                    new Vector3(-0.14f, 0f, 1.05f),
                    new Vector3(0.64f, 0f, 0.88f),
                    new Vector3(1.06f, 0f, 0.04f),
                    new Vector3(0.58f, 0f, -0.94f),
                    new Vector3(-0.50f, 0f, -0.98f),
                    new Vector3(-1.00f, 0f, 0.20f)
                };
                for (int i = 0; i < landscape.transform.childCount && i < spots.Length; i++)
                {
                    Transform tree = landscape.transform.GetChild(i);
                    Vector3 local = spots[i];
                    local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                    tree.position = interior.transform.TransformPoint(local);
                    tree.rotation = interior.transform.rotation;
                    tree.localScale = Vector3.one * 0.34f;
                    KeepTreeInsideGlobe(tree);
                }
            }

            var village = GameObject.Find("Village");
            var edge = GameObject.Find("Village Edge Trees");
            if (village != null && edge != null)
            {
                Vector3[] spots =
                {
                    new Vector3(-0.78f, 0f, 0.62f),
                    new Vector3(0.22f, 0f, 0.86f),
                    new Vector3(0.86f, 0f, -0.42f),
                    new Vector3(-0.72f, 0f, -0.62f)
                };
                for (int i = 0; i < edge.transform.childCount && i < spots.Length; i++)
                {
                    Transform tree = edge.transform.GetChild(i);
                    Vector3 local = spots[i];
                    local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                    tree.position = village.transform.TransformPoint(local);
                    tree.rotation = village.transform.rotation;
                    tree.localScale = Vector3.one * 0.32f;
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
            const float maxRadius = 1.14f;
            const float minRadius = 0.92f;
            if (radius > maxRadius)
            {
                float scale = maxRadius / radius;
                local.x *= scale;
                local.z *= scale;
            }
            else if (radius < minRadius && radius > 0.0001f)
            {
                float scale = minRadius / radius;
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
            b.Box(palette.Timber, new Vector3(0f, 0.016f, 0f), new Vector3(0.052f, 0.005f, 0.018f));
            b.Box(palette.Timber, new Vector3(0f, 0.018f, 0.006f), new Vector3(0.052f, 0.004f, 0.006f));
            b.Box(palette.DarkTimber, new Vector3(0f, 0.030f, -0.007f), new Vector3(0.052f, 0.018f, 0.004f));
            b.Box(palette.DarkTimber, new Vector3(-0.024f, 0.008f, 0f), new Vector3(0.004f, 0.016f, 0.016f));
            b.Box(palette.DarkTimber, new Vector3(0.024f, 0.008f, 0f), new Vector3(0.004f, 0.016f, 0.016f));
            b.Box(palette.DarkTimber, new Vector3(-0.026f, 0.022f, 0.002f), new Vector3(0.004f, 0.012f, 0.014f));
            b.Box(palette.DarkTimber, new Vector3(0.026f, 0.022f, 0.002f), new Vector3(0.004f, 0.012f, 0.014f));
            b.Box(palette.Snow, new Vector3(0f, 0.020f, 0.001f), new Vector3(0.046f, 0.003f, 0.014f));
            b.Box(palette.Snow, new Vector3(0f, 0.040f, -0.007f), new Vector3(0.048f, 0.003f, 0.006f));
            b.Apply(root, name.Replace(" ", ""));
        }

        static void PlaceMailboxAtHome(Transform parent, VillageLook.Palette palette, string name, string homeName)
        {
            if (!TryYardLocal(homeName, 0.20f, 0.12f, out Vector3 local, out float yaw))
                return;
            PlaceMailbox(parent, palette, name, local.x, local.z, yaw);
        }

        static void PlaceMailbox(Transform parent, VillageLook.Palette palette, string name, float x, float z, float yaw)
        {
            float y = VillageMeshKit.FootprintY(x, z, 0.02f);
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(x, y, z);
            root.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            var b = new VillageMeshBaker();
            b.Cylinder(palette.DarkTimber, Vector3.zero, 0.0034f, 0.030f, 12);
            b.CylinderBetween(palette.Timber, new Vector3(0f, 0.034f, -0.010f), new Vector3(0f, 0.034f, 0.012f), 0.0084f, 0.0084f, 14);
            b.Sphere(palette.Timber, new Vector3(0f, 0.034f, -0.010f), 0.0084f, 14, 10);
            b.Sphere(palette.DarkTimber, new Vector3(0f, 0.034f, 0.0124f), 0.0076f, 12, 8);
            b.Box(palette.OrnamentRed, new Vector3(0.009f, 0.040f, 0.002f), new Vector3(0.0022f, 0.010f, 0.0032f));
            b.Box(palette.Snow, new Vector3(0f, 0.043f, 0.001f), new Vector3(0.014f, 0.003f, 0.022f));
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
            for (int i = 0; i < 5; i++)
            {
                float ox = (i - 2) * 0.018f;
                b.Sphere(palette.Shrub, new Vector3(ox, 0.016f, 0f), 0.016f, 14, 10);
                b.Sphere(palette.Snow, new Vector3(ox, 0.026f, 0f), 0.012f, 12, 8);
            }

            b.Apply(root, name.Replace(" ", ""));
        }

        static void PlaceStoopSnow(Transform parent, VillageLook.Palette palette)
        {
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

            for (int i = 0; i < homes.Length; i++)
            {
                if (!TryYardLocal(homes[i], 0.15f, -0.07f, out Vector3 left, out _))
                    continue;
                if (!TryYardLocal(homes[i], 0.15f, 0.07f, out Vector3 right, out _))
                    continue;
                PlaceSnowDrift(parent, palette, "Stoop Snow " + i + " L", left.x, left.z, 0.52f);
                PlaceSnowDrift(parent, palette, "Stoop Snow " + i + " R", right.x, right.z, 0.48f);
            }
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
                go.transform.localPosition = new Vector3(0f, 0.128f, 0f);
                var light = go.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = new Color(1f, 0.78f, 0.48f);
                light.intensity = 0.92f;
                light.range = 0.24f;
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

            mat.SetColor("_BaseColor", new Color(0.78f, 0.62f, 0.52f));
            mat.SetFloat("_Metallic", 0.03f);
            mat.SetFloat("_Smoothness", 0.22f);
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
            Check(sb, "Park Snowman Papa");
            Check(sb, "Park Snowman Mama");
            Check(sb, "Park Snowman Kid");
            Check(sb, "Park Snowman Gazebo");
            Check(sb, "Snowman Denise");
            Check(sb, "Snowman David");
            Check(sb, "Snowman Maguire");
            Check(sb, "Stoop Snow 0 L");
            Check(sb, "Park Gazebo");
            Check(sb, "Park Cane S");
            Check(sb, "Loop Cane 0");
            Check(sb, "Snow Drift 0");
            Check(sb, "Gift David");
            Check(sb, "Neighborhood Loop");
            Check(sb, "Park Path South");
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
