using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Extends the Phase 2 snow globe with the Phase 3 family village.
    /// Invoke with: -executeMethod SnowGlobe.Editor.VillageSceneBuilder.BuildAll
    /// </summary>
    public static class VillageSceneBuilder
    {
        const string ScenePath = "Assets/Scenes/SnowGlobe.unity";
        const string PreviewPath = "Assets/Generated/phase3-preview.png";
        const string PreviewAnglePath = "Assets/Generated/phase3-preview-angle2.png";
        const string PreviewClosePath = "Assets/Generated/phase3-preview-close.png";
        const string ReportPath = "Logs/phase3-build.txt";

        [MenuItem("Snow Globe/Build Phase 3 Village")]
        public static void BuildAll()
        {
            try
            {
                var palette = VillageLook.CreatePalette();
                VillageArchitecture.BuildAllPrefabs(palette);
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                PlaceVillage(palette);
                EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
                CapturePreviews();
                string verify = VerifyPhase2AndVillage();
                WriteReport("Phase 3 village built.\n" + verify);
                Debug.Log("Snow Globe Phase 3 village built.\n" + verify);
            }
            catch (System.Exception ex)
            {
                WriteReport("FAILED: " + ex);
                Debug.LogError(ex);
                throw;
            }
        }

        public static void CaptureOnly()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            CapturePreviews();
            WriteReport(VerifyPhase2AndVillage());
        }

        public static void RebuildVillage()
        {
            var palette = VillageLook.CreatePalette();
            VillageArchitecture.BuildAllPrefabs(palette);
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            PlaceVillage(palette);
            var village = GameObject.Find("Village");
            if (village != null)
            {
                village.transform.localScale = Vector3.one * 1.18f;
                village.transform.localPosition = new Vector3(0f, 0.2304f, 0f);
            }

            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
        }

        static void PlaceVillage(VillageLook.Palette palette)
        {
            var interior = GameObject.Find("Interior");
            if (interior == null)
                throw new System.Exception("Interior root missing; Phase 2 scene was not preserved.");

            var existing = interior.transform.Find("Village");
            if (existing != null)
                Object.DestroyImmediate(existing.gameObject);

            RelocatePhase2Landscape(interior.transform);

            var village = new GameObject("Village");
            village.transform.SetParent(interior.transform, false);
            village.transform.localScale = Vector3.one * 1.18f;
            village.transform.localPosition = new Vector3(0f, 0.2304f, 0f);

            // FIRST: layout footprints so territories read as one village.
            var layout = new GameObject("Layout Footprints");
            layout.transform.SetParent(village.transform, false);
            Footprint(layout, "Square Footprint", 0.00f, 0.02f, 0.22f, palette.Courtyard);
            Footprint(layout, "Brooks Courtyard", -0.56f, 0.06f, 0.16f, palette.Courtyard);
            Footprint(layout, "David Footprint", -0.74f, 0.26f, 0.14f, palette.Snow);
            Footprint(layout, "Robert Footprint", -0.72f, -0.26f, 0.15f, palette.Snow);
            Footprint(layout, "Sharon Footprint", -0.46f, 0.52f, 0.15f, palette.Snow);
            Footprint(layout, "Alan Footprint", -0.26f, 0.74f, 0.13f, palette.Snow);
            Footprint(layout, "John Footprint", 0.24f, 0.76f, 0.14f, palette.Snow);
            Footprint(layout, "Maguire Footprint", 0.66f, -0.30f, 0.18f, palette.Snow);
            Footprint(layout, "Travel Stop Footprint", 0.76f, 0.16f, 0.10f, palette.Path);
            layout.SetActive(false);

            PlaceRoads(village.transform, palette);
            PlaceSquare(village.transform, palette);
            PlaceBrooks(village.transform, palette);
            PlaceHarvey(village.transform, palette);
            PlaceMaguire(village.transform, palette);
            PlaceLandscaping(village.transform, palette);
            PlaceEdgeTrees(village.transform);
            SeatTreesOnSnow();
            SeparateTreesFromRoofs();
            SeatTreesOnSnow();
            PlaceHawaiianTreesNearSharon();
        }

        static void RelocatePhase2Landscape(Transform interior)
        {
            var trees = interior.Find("Landscape Trees");
            if (trees != null)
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
                for (int i = 0; i < trees.childCount && i < spots.Length; i++)
                {
                    var t = trees.GetChild(i);
                    float y = VillageMeshKit.SnowHeight(spots[i].x, spots[i].z);
                    t.localPosition = new Vector3(spots[i].x, y, spots[i].z);
                    t.localScale = Vector3.one * 0.46f;
                }
            }

            var rocks = interior.Find("Snow Rocks");
            if (rocks != null)
            {
                Vector3[] spots =
                {
                    new Vector3(-0.18f, 0f, -0.62f),
                    new Vector3(0.18f, 0f, 0.42f),
                    new Vector3(-0.92f, 0f, -0.22f)
                };
                for (int i = 0; i < rocks.childCount && i < spots.Length; i++)
                {
                    var r = rocks.GetChild(i);
                    float y = VillageMeshKit.SnowHeight(spots[i].x, spots[i].z) - 0.01f;
                    r.localPosition = new Vector3(spots[i].x, y, spots[i].z);
                }
            }

            var pond = interior.Find("Frozen Pond");
            if (pond != null)
            {
                float y = VillageMeshKit.SnowHeight(0.28f, -0.48f) + 0.004f;
                pond.localPosition = new Vector3(0.28f, y, -0.48f);
                pond.localScale = new Vector3(0.28f, 0.01f, 0.20f);
            }
        }

        static void PlaceRoads(Transform village, VillageLook.Palette palette)
        {
            var roads = new GameObject("Snow Roads");
            roads.transform.SetParent(village, false);

            AddRoad(roads, palette, "Road Brooks", new[]
            {
                new Vector3(-0.08f, 0f, 0.00f),
                new Vector3(-0.28f, 0f, 0.02f),
                new Vector3(-0.48f, 0f, 0.04f),
                new Vector3(-0.58f, 0f, 0.08f)
            });
            AddRoad(roads, palette, "Path David", new[]
            {
                new Vector3(-0.56f, 0f, 0.08f),
                new Vector3(-0.66f, 0f, 0.18f),
                new Vector3(-0.72f, 0f, 0.24f)
            });
            AddRoad(roads, palette, "Path Robert", new[]
            {
                new Vector3(-0.56f, 0f, 0.02f),
                new Vector3(-0.64f, 0f, -0.12f),
                new Vector3(-0.70f, 0f, -0.22f)
            });
            AddRoad(roads, palette, "Path Sharon", new[]
            {
                new Vector3(-0.52f, 0f, 0.12f),
                new Vector3(-0.48f, 0f, 0.32f),
                new Vector3(-0.46f, 0f, 0.46f)
            });
            AddRoad(roads, palette, "Road Harvey", new[]
            {
                new Vector3(0.00f, 0f, 0.10f),
                new Vector3(-0.02f, 0f, 0.32f),
                new Vector3(-0.02f, 0f, 0.52f),
                new Vector3(0.00f, 0f, 0.64f)
            });
            AddRoad(roads, palette, "Road Maguire", new[]
            {
                new Vector3(0.10f, 0f, -0.02f),
                new Vector3(0.32f, 0f, -0.10f),
                new Vector3(0.50f, 0f, -0.20f),
                new Vector3(0.62f, 0f, -0.26f)
            });
            AddRoad(roads, palette, "Path Travel Stop", new[]
            {
                new Vector3(0.50f, 0f, -0.18f),
                new Vector3(0.64f, 0f, -0.02f),
                new Vector3(0.74f, 0f, 0.12f)
            });
            AddRoad(roads, palette, "Village Ring", new[]
            {
                new Vector3(-0.20f, 0f, -0.18f),
                new Vector3(0.00f, 0f, -0.24f),
                new Vector3(0.22f, 0f, -0.16f)
            });
        }

        static void AddRoad(GameObject parent, VillageLook.Palette palette, string name, Vector3[] pts)
        {
            var mesh = VillageLook.SaveVillageMesh(VillageMeshKit.PathStrip(name, pts, 0.055f), name.Replace(" ", ""));
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = palette.Path;
        }

        static void PlaceSquare(Transform village, VillageLook.Palette palette)
        {
            var square = new GameObject("Village Square");
            square.transform.SetParent(village, false);
            float y = VillageMeshKit.FootprintY(0f, 0.02f, 0.16f);
            square.transform.localPosition = new Vector3(0f, y, 0.02f);

            var pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pad.name = "Square Pad";
            pad.transform.SetParent(square.transform, false);
            pad.transform.localPosition = new Vector3(0f, 0.004f, 0f);
            pad.transform.localScale = new Vector3(0.34f, 0.006f, 0.34f);
            pad.GetComponent<MeshRenderer>().sharedMaterial = palette.Courtyard;
            Object.DestroyImmediate(pad.GetComponent<Collider>());

            Spawn(square.transform, "Assets/Prefabs/Village/CommunalChristmasTree.prefab", "Communal Christmas Tree",
                new Vector3(0f, 0.01f, 0.02f), 0f, 1.12f);

            Spawn(square.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Square Lamp SW",
                new Vector3(-0.12f, 0.01f, -0.10f), 0f, 1f);
            Spawn(square.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Square Lamp SE",
                new Vector3(0.12f, 0.01f, -0.10f), 0f, 1f);
            Spawn(square.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Square Lamp NW",
                new Vector3(-0.12f, 0.01f, 0.12f), 0f, 1f);
            Spawn(square.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Square Lamp NE",
                new Vector3(0.12f, 0.01f, 0.12f), 0f, 1f);
        }

        static void PlaceBrooks(Transform village, VillageLook.Palette palette)
        {
            var estate = new GameObject("Brooks Estate");
            estate.transform.SetParent(village, false);

            PlaceOnSnow(estate.transform, "Assets/Prefabs/Village/BrooksCrest.prefab", "BROOKS Entrance",
                -0.40f, -0.02f, 78f, 1.7f);
            PlaceOnSnow(estate.transform, "Assets/Prefabs/Village/BrooksDavidDori.prefab", "David and Dori Retreat",
                -0.74f, 0.26f, 70f, 1.85f);
            PlaceOnSnow(estate.transform, "Assets/Prefabs/Village/BrooksRobert.prefab", "Robert Residence",
                -0.72f, -0.26f, 100f, 1.85f);
            PlaceOnSnow(estate.transform, "Assets/Prefabs/Village/ElectricSedan.prefab", "Robert Electric Sedan",
                -0.58f, -0.36f, 100f, 1.7f);
            PlaceOnSnow(estate.transform, "Assets/Prefabs/Village/BrooksSharon.prefab", "Sharon Hawaiian Residence",
                -0.46f, 0.52f, 318.5f, 1.85f);
            PlaceOnSnow(estate.transform, "Assets/Prefabs/Village/PalmTree.prefab", "Sharon Palm A",
                -0.92f, 0.54f, 28f, 0.74f);
            PlaceOnSnow(estate.transform, "Assets/Prefabs/Village/PalmTree.prefab", "Sharon Palm B",
                -0.64f, 0.80f, -22f, 0.70f);
            PlaceOnSnow(estate.transform, "Assets/Prefabs/Village/TropicalChristmasTree.prefab", "Sharon Tropical Tree",
                -0.94f, 0.30f, 12f, 0.72f);

            float cy = VillageMeshKit.FootprintY(-0.56f, 0.06f, 0.14f);
            var court = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            court.name = "Brooks Courtyard";
            court.transform.SetParent(estate.transform, false);
            court.transform.localPosition = new Vector3(-0.56f, cy + 0.004f, 0.06f);
            court.transform.localScale = new Vector3(0.22f, 0.005f, 0.22f);
            court.GetComponent<MeshRenderer>().sharedMaterial = palette.Courtyard;
            Object.DestroyImmediate(court.GetComponent<Collider>());

            PlaceOnSnow(estate.transform, "Assets/Prefabs/Village/VillageShrub.prefab", "Brooks Shrub A",
                -0.62f, 0.18f, 20f, 1.15f);
            PlaceOnSnow(estate.transform, "Assets/Prefabs/Village/VillageShrub.prefab", "Brooks Shrub B",
                -0.50f, -0.08f, -10f, 1.05f);
            PlaceOnSnow(estate.transform, "Assets/Prefabs/Village/VillageFence.prefab", "Brooks Fence A",
                -0.50f, 0.20f, 70f, 1.2f);
            PlaceOnSnow(estate.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Brooks Path Lamp",
                -0.50f, 0.04f, 0f, 1.05f);
        }

        static void PlaceHarvey(Transform village, VillageLook.Palette palette)
        {
            var territory = new GameObject("Harvey Territory");
            territory.transform.SetParent(village, false);

            PlaceOnSnow(territory.transform, "Assets/Prefabs/Village/HarveySign.prefab", "HARVEY Sign",
                -0.02f, 0.56f, 180f, 1.7f);
            PlaceOnSnow(territory.transform, "Assets/Prefabs/Village/HarveyAlan.prefab", "Alan Harvey Residence",
                -0.28f, 0.74f, 188f, 1.85f);
            PlaceOnSnow(territory.transform, "Assets/Prefabs/Village/HarveyJohn.prefab", "John Harvey Residence",
                0.26f, 0.76f, 172f, 1.85f);

            // Uncle David A&M-inspired maroon and white detail, kept in Harvey territory
            float uy = VillageMeshKit.SnowHeight(0.00f, 0.70f);
            var uncle = new GameObject("Uncle David Aggie Detail");
            uncle.transform.SetParent(territory.transform, false);
            uncle.transform.localPosition = new Vector3(0.00f, uy, 0.70f);
            var post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            post.name = "Maroon Post";
            post.transform.SetParent(uncle.transform, false);
            post.transform.localPosition = new Vector3(0f, 0.03f, 0f);
            post.transform.localScale = new Vector3(0.01f, 0.03f, 0.01f);
            post.GetComponent<MeshRenderer>().sharedMaterial = palette.Maroon;
            Object.DestroyImmediate(post.GetComponent<Collider>());
            var board = new GameObject("Uncle David Marker");
            board.transform.SetParent(uncle.transform, false);
            board.transform.localPosition = new Vector3(0f, 0.055f, -0.004f);
            board.transform.localScale = new Vector3(0.086f, 0.024f, 1f);
            board.AddComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Meshes/Village/VillageQuad.asset");
            board.AddComponent<MeshRenderer>().sharedMaterial = palette.SignUncle;
            var pennant = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pennant.name = "Maroon White Pennant";
            pennant.transform.SetParent(uncle.transform, false);
            pennant.transform.localPosition = new Vector3(0.02f, 0.07f, 0f);
            pennant.transform.localScale = new Vector3(0.028f, 0.016f, 0.003f);
            pennant.GetComponent<MeshRenderer>().sharedMaterial = palette.Maroon;
            Object.DestroyImmediate(pennant.GetComponent<Collider>());
            var stripe = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stripe.name = "White Pennant Stripe";
            stripe.transform.SetParent(uncle.transform, false);
            stripe.transform.localPosition = new Vector3(0.02f, 0.07f, -0.002f);
            stripe.transform.localScale = new Vector3(0.028f, 0.004f, 0.002f);
            stripe.GetComponent<MeshRenderer>().sharedMaterial = palette.WhiteTrim;
            Object.DestroyImmediate(stripe.GetComponent<Collider>());

            // Playful Longhorn vs Aggie rivalry: facing yard markers and a tiny football
            RivalMarker(territory.transform, palette, "Longhorn Yard Marker", new Vector3(-0.10f, 0f, 0.68f), palette.BurntOrange, palette.UtGold);
            RivalMarker(territory.transform, palette, "Aggie Yard Marker", new Vector3(0.10f, 0f, 0.68f), palette.Maroon, palette.WhiteTrim);
            float fy = VillageMeshKit.SnowHeight(0f, 0.66f);
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.name = "Rivalry Football";
            ball.transform.SetParent(territory.transform, false);
            ball.transform.localPosition = new Vector3(0f, fy + 0.01f, 0.66f);
            ball.transform.localScale = new Vector3(0.018f, 0.012f, 0.012f);
            ball.GetComponent<MeshRenderer>().sharedMaterial = palette.Leather;
            Object.DestroyImmediate(ball.GetComponent<Collider>());

            PlaceOnSnow(territory.transform, "Assets/Prefabs/Village/VillageShrub.prefab", "Harvey Shrub A",
                -0.16f, 0.62f, 12f, 1.1f);
            PlaceOnSnow(territory.transform, "Assets/Prefabs/Village/VillageShrub.prefab", "Harvey Shrub B",
                0.16f, 0.62f, -8f, 1.05f);
            PlaceOnSnow(territory.transform, "Assets/Prefabs/Village/VillageFence.prefab", "Harvey Fence",
                0.00f, 0.60f, 0f, 1.15f);
            PlaceOnSnow(territory.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Harvey Path Lamp",
                -0.08f, 0.50f, 0f, 1.05f);
        }

        static void PlaceMaguire(Transform village, VillageLook.Palette palette)
        {
            var territory = new GameObject("Maguire Territory");
            territory.transform.SetParent(village, false);

            PlaceOnSnow(territory.transform, "Assets/Prefabs/Village/MaguireSign.prefab", "MAGUIRE Sign",
                0.46f, -0.08f, -80f, 1.7f);
            PlaceOnSnow(territory.transform, "Assets/Prefabs/Village/MaguireRanch.prefab", "Karen and Mike Ranch",
                0.66f, -0.30f, -78f, 1.85f);
            PlaceOnSnow(territory.transform, "Assets/Prefabs/Village/PickupTruck.prefab", "Maguire Pickup",
                0.54f, -0.44f, -70f, 1.7f);
            PlaceOnSnow(territory.transform, "Assets/Prefabs/Village/CowboyChristmasTree.prefab", "Cowboy Christmas Tree",
                0.28f, 0.04f, 0f, 0.92f);
            PlaceOnSnow(territory.transform, "Assets/Prefabs/Village/RanchNativity.prefab", "Ranch Nativity",
                0.48f, -0.42f, -40f, 1.6f);
            PlaceOnSnow(territory.transform, "Assets/Prefabs/Village/TravelStop.prefab", "Roadside Travel Stop",
                0.76f, 0.16f, -90f, 1.7f);

            float fy = VillageMeshKit.SnowHeight(0.82f, -0.18f);
            var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.name = "Texas Flag Pole";
            pole.transform.SetParent(territory.transform, false);
            pole.transform.localPosition = new Vector3(0.82f, fy + 0.06f, -0.18f);
            pole.transform.localScale = new Vector3(0.008f, 0.06f, 0.008f);
            pole.GetComponent<MeshRenderer>().sharedMaterial = palette.Chrome;
            Object.DestroyImmediate(pole.GetComponent<Collider>());
            var flag = new GameObject("Texas Flag");
            flag.transform.SetParent(territory.transform, false);
            flag.transform.localPosition = new Vector3(0.845f, fy + 0.10f, -0.18f);
            flag.transform.localScale = new Vector3(0.05f, 0.032f, 1f);
            flag.AddComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Meshes/Village/VillageQuad.asset");
            flag.AddComponent<MeshRenderer>().sharedMaterial = palette.FlagTexas;

            PlaceOnSnow(territory.transform, "Assets/Prefabs/Village/VillageFence.prefab", "Ranch Fence A",
                0.58f, -0.36f, -70f, 1.25f);
            PlaceOnSnow(territory.transform, "Assets/Prefabs/Village/VillageFence.prefab", "Ranch Fence B",
                0.70f, -0.42f, -20f, 1.2f);
            PlaceOnSnow(territory.transform, "Assets/Prefabs/Village/VillageShrub.prefab", "Ranch Shrub",
                0.58f, -0.22f, 15f, 1.1f);
            PlaceOnSnow(territory.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Maguire Path Lamp",
                0.42f, -0.16f, 0f, 1.05f);
        }

        static void PlaceLandscaping(Transform village, VillageLook.Palette palette)
        {
            var land = new GameObject("Village Landscaping");
            land.transform.SetParent(village, false);

            Vector3[] shrubs =
            {
                new Vector3(-0.18f, 0f, -0.28f),
                new Vector3(0.20f, 0f, -0.26f),
                new Vector3(-0.34f, 0f, 0.22f),
                new Vector3(0.34f, 0f, 0.18f),
                new Vector3(-0.08f, 0f, 0.36f),
                new Vector3(0.10f, 0f, -0.40f)
            };
            for (int i = 0; i < shrubs.Length; i++)
            {
                PlaceOnSnow(land.transform, "Assets/Prefabs/Village/VillageShrub.prefab", "Village Shrub " + (i + 1),
                    shrubs[i].x, shrubs[i].z, i * 25f, 0.95f + (i % 3) * 0.08f);
            }

            PlaceOnSnow(land.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Road Lamp Brooks",
                -0.30f, 0.00f, 0f, 1.05f);
            PlaceOnSnow(land.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Road Lamp Harvey",
                0.00f, 0.28f, 0f, 1.05f);
            PlaceOnSnow(land.transform, "Assets/Prefabs/Village/VillageStreetLamp.prefab", "Road Lamp Maguire",
                0.30f, -0.10f, 0f, 1.05f);

            SnowClump(land, palette, new Vector3(-0.22f, 0f, 0.08f), 0.05f);
            SnowClump(land, palette, new Vector3(0.18f, 0f, 0.06f), 0.045f);
            SnowClump(land, palette, new Vector3(0.06f, 0f, -0.30f), 0.04f);
        }

        static void SnowClump(GameObject parent, VillageLook.Palette palette, Vector3 xz, float size)
        {
            float y = VillageMeshKit.SnowHeight(xz.x, xz.z);
            var clump = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            clump.name = "Snow Clump";
            clump.transform.SetParent(parent.transform, false);
            clump.transform.localPosition = new Vector3(xz.x, y + size * 0.25f, xz.z);
            clump.transform.localScale = new Vector3(size, size * 0.45f, size * 0.85f);
            clump.GetComponent<MeshRenderer>().sharedMaterial = palette.Snow;
            Object.DestroyImmediate(clump.GetComponent<Collider>());
        }

        static void PlaceEdgeTrees(Transform village)
        {
            var grove = new GameObject("Village Edge Trees");
            grove.transform.SetParent(village, false);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/EvergreenTree.prefab");
            if (prefab == null)
                return;
            Vector3[] spots =
            {
                new Vector3(-0.18f, 0f, 0.98f),
                new Vector3(0.52f, 0f, 0.86f),
                new Vector3(0.96f, 0f, 0.22f),
                new Vector3(-0.96f, 0f, 0.08f)
            };
            for (int i = 0; i < spots.Length; i++)
            {
                var tree = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                tree.name = "Edge Evergreen " + (i + 1);
                tree.transform.SetParent(grove.transform, false);
                float y = VillageMeshKit.SnowHeight(spots[i].x, spots[i].z);
                tree.transform.localPosition = new Vector3(spots[i].x, y, spots[i].z);
                tree.transform.localScale = Vector3.one * (0.42f + i * 0.03f);
            }
        }

        static readonly string[] HomeNames =
        {
            "David and Dori Retreat",
            "Robert Residence",
            "Sharon Hawaiian Residence",
            "Alan Harvey Residence",
            "John Harvey Residence",
            "Karen and Mike Ranch"
        };

        static void SeparateTreesFromRoofs()
        {
            var homes = CollectHomeBounds(0.10f);
            foreach (Transform tree in CollectTreeRoots())
            {
                if (!TryBounds(tree.gameObject, out Bounds treeBounds))
                    continue;

                for (int i = 0; i < 16; i++)
                {
                    bool hit = false;
                    foreach (Bounds home in homes)
                    {
                        if (!treeBounds.Intersects(home))
                            continue;
                        hit = true;
                        Vector3 push = tree.position - home.center;
                        push.y = 0f;
                        if (push.sqrMagnitude < 0.0001f)
                            push = tree.position;
                        push.y = 0f;
                        if (push.sqrMagnitude < 0.0001f)
                            push = Vector3.right;
                        push.Normalize();
                        tree.position += push * 0.035f;
                        SeatTreeOnSnow(tree);
                        break;
                    }

                    if (!hit)
                        break;
                    TryBounds(tree.gameObject, out treeBounds);
                }

                if (TryBounds(tree.gameObject, out treeBounds) && IntersectsAny(treeBounds, homes))
                    SlideTreeClearOfRoofs(tree, homes);

                if (TryBounds(tree.gameObject, out treeBounds) && IntersectsAny(treeBounds, homes))
                {
                    tree.localScale *= 0.90f;
                    SeatTreeOnSnow(tree);
                    SlideTreeClearOfRoofs(tree, homes);
                }
            }
        }

        static void SlideTreeClearOfRoofs(Transform tree, System.Collections.Generic.List<Bounds> homes)
        {
            var interior = GameObject.Find("Interior");
            if (interior == null)
                return;

            Vector3 start = interior.transform.InverseTransformPoint(tree.position);
            float radius = Mathf.Clamp(Mathf.Sqrt(start.x * start.x + start.z * start.z), 0.96f, 1.20f);
            float angle = Mathf.Atan2(start.z, start.x);
            Vector3 best = tree.position;
            float bestScore = float.NegativeInfinity;

            for (int step = 0; step <= 16; step++)
            {
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    if (step == 0 && sign > 0)
                        continue;
                    float a = angle + sign * step * 7f * Mathf.Deg2Rad;
                    Vector3 local = new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
                    local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                    tree.position = interior.transform.TransformPoint(local);
                    if (KeepHawaiianTreeNearSharon(tree) && local.x > -0.20f)
                        continue;
                    if (!TryBounds(tree.gameObject, out Bounds treeBounds))
                        continue;
                    if (IntersectsAny(treeBounds, homes))
                        continue;

                    float score = -step;
                    if (score > bestScore)
                    {
                        bestScore = score;
                        best = tree.position;
                    }
                }

                if (bestScore > float.NegativeInfinity)
                    break;
            }

            tree.position = bestScore > float.NegativeInfinity ? best : interior.transform.TransformPoint(
                new Vector3(start.x, VillageMeshKit.SnowHeight(start.x, start.z), start.z));
            SeatTreeOnSnow(tree);
        }

        static bool KeepHawaiianTreeNearSharon(Transform tree)
        {
            string n = tree.name;
            return n == "Sharon Palm A" || n == "Sharon Palm B" || n == "Sharon Tropical Tree";
        }

        static void PlaceHawaiianTreesNearSharon()
        {
            var interior = GameObject.Find("Interior");
            if (interior == null)
                return;

            Vector3[] spots =
            {
                new Vector3(-0.68f, 0f, -0.98f),
                new Vector3(-0.02f, 0f, -1.16f),
                new Vector3(-0.56f, 0f, 1.02f)
            };
            float[] scales = { 0.52f, 0.60f, 0.58f };

            string[] names = { "Sharon Palm A", "Sharon Tropical Tree", "Sharon Palm B" };
            for (int i = 0; i < names.Length; i++)
            {
                var tree = GameObject.Find(names[i]);
                if (tree == null)
                    continue;

                tree.transform.localScale = Vector3.one * scales[i];
                Vector3 local = spots[i];
                local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                tree.transform.position = interior.transform.TransformPoint(local);
            }
        }

        static void SeatTreesOnSnow()
        {
            foreach (Transform tree in CollectTreeRoots())
                SeatTreeOnSnow(tree);
        }

        static void SeatTreeOnSnow(Transform tree)
        {
            var interior = GameObject.Find("Interior");
            if (interior == null || tree == null)
                return;

            Vector3 local = interior.transform.InverseTransformPoint(tree.position);
            float radius = Mathf.Sqrt(local.x * local.x + local.z * local.z);
            const float maxRadius = 1.20f;
            if (radius > maxRadius && radius > 0.0001f)
            {
                local.x *= maxRadius / radius;
                local.z *= maxRadius / radius;
            }

            local.y = VillageMeshKit.SnowHeight(local.x, local.z);
            tree.position = interior.transform.TransformPoint(local);
        }

        public static void DumpTreeRoofClearance()
        {
            var sb = new StringBuilder();
            var homes = new System.Collections.Generic.List<(string name, Bounds bounds)>();
            foreach (string homeName in HomeNames)
            {
                var home = GameObject.Find(homeName);
                if (home == null || !TryBounds(home, out Bounds bounds))
                    continue;
                homes.Add((homeName, bounds));
            }

            int hits = 0;
            foreach (Transform tree in CollectTreeRoots())
            {
                if (!TryBounds(tree.gameObject, out Bounds treeBounds))
                    continue;
                var interior = GameObject.Find("Interior");
                Vector3 snowLocal = interior != null
                    ? interior.transform.InverseTransformPoint(tree.position)
                    : tree.position;
                float snowR = Mathf.Sqrt(snowLocal.x * snowLocal.x + snowLocal.z * snowLocal.z);
                float snowY = VillageMeshKit.SnowHeight(snowLocal.x, snowLocal.z);
                sb.Append(tree.name)
                    .Append(" pos=")
                    .Append(tree.position.ToString("F3"))
                    .Append(" scale=")
                    .Append(tree.lossyScale.x.ToString("F2"))
                    .Append(" snowR=")
                    .Append(snowR.ToString("F3"))
                    .Append(snowR > 1.22f ? " OFFSNOW" : " ONSNOW")
                    .Append(" yDelta=")
                    .Append((snowLocal.y - snowY).ToString("F3"))
                    .AppendLine();
                foreach (var home in homes)
                {
                    bool hit = treeBounds.Intersects(home.bounds);
                    if (hit)
                        hits++;
                    float gap = HorizontalGap(treeBounds, home.bounds);
                    sb.Append("  vs ")
                        .Append(home.name)
                        .Append(hit ? " HIT" : " clear")
                        .Append(" gap=")
                        .Append(gap.ToString("F3"))
                        .AppendLine();
                }
            }

            sb.Append("hits=").Append(hits).AppendLine();
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/tree-roof-clearance.txt", sb.ToString());
            Debug.Log(sb.ToString());
        }

        static System.Collections.Generic.List<Bounds> CollectHomeBounds(float pad)
        {
            var homes = new System.Collections.Generic.List<Bounds>();
            foreach (string homeName in HomeNames)
            {
                var home = GameObject.Find(homeName);
                if (home == null)
                    continue;
                if (TryBounds(home, out Bounds bounds))
                {
                    bounds.Expand(new Vector3(pad, 0.03f, pad));
                    homes.Add(bounds);
                }
            }

            return homes;
        }

        static System.Collections.Generic.List<Transform> CollectTreeRoots()
        {
            var trees = new System.Collections.Generic.List<Transform>();
            foreach (var transform in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                if (!IsTreeRoot(transform))
                    continue;
                trees.Add(transform);
            }

            return trees;
        }

        static bool IsTreeRoot(Transform transform)
        {
            if (transform == null || transform.parent == null)
                return false;
            if (!PrefabUtility.IsAnyPrefabInstanceRoot(transform.gameObject))
                return false;

            string n = transform.name;
            return n.StartsWith("Evergreen ", System.StringComparison.Ordinal)
                || n.StartsWith("Edge Evergreen ", System.StringComparison.Ordinal)
                || n == "Sharon Palm A"
                || n == "Sharon Palm B"
                || n == "Sharon Tropical Tree"
                || n == "Cowboy Christmas Tree"
                || n == "Communal Christmas Tree";
        }

        static bool IntersectsAny(Bounds treeBounds, System.Collections.Generic.List<Bounds> homes)
        {
            foreach (Bounds home in homes)
            {
                if (treeBounds.Intersects(home))
                    return true;
            }

            return false;
        }

        static float HorizontalGap(Bounds a, Bounds b)
        {
            float dx = Mathf.Max(0f, Mathf.Max(a.min.x - b.max.x, b.min.x - a.max.x));
            float dz = Mathf.Max(0f, Mathf.Max(a.min.z - b.max.z, b.min.z - a.max.z));
            if (dx <= 0f && dz <= 0f)
                return -Mathf.Min(Mathf.Min(a.max.x, b.max.x) - Mathf.Max(a.min.x, b.min.x),
                    Mathf.Min(a.max.z, b.max.z) - Mathf.Max(a.min.z, b.min.z));
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        static bool TryBounds(GameObject go, out Bounds bounds)
        {
            var renderers = go.GetComponentsInChildren<Renderer>();
            if (renderers == null || renderers.Length == 0)
            {
                bounds = new Bounds(go.transform.position, Vector3.zero);
                return false;
            }

            bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);
            return true;
        }

        static void Footprint(GameObject parent, string name, float x, float z, float radius, Material mat)
        {
            float y = VillageMeshKit.FootprintY(x, z, radius);
            var pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pad.name = name;
            pad.transform.SetParent(parent.transform, false);
            pad.transform.localPosition = new Vector3(x, y + 0.002f, z);
            pad.transform.localScale = new Vector3(radius * 2f, 0.003f, radius * 2f);
            pad.GetComponent<MeshRenderer>().sharedMaterial = mat;
            Object.DestroyImmediate(pad.GetComponent<Collider>());
        }

        static void PlaceOnSnow(Transform parent, string prefabPath, string name, float x, float z, float yaw, float scale)
        {
            float y = VillageMeshKit.FootprintY(x, z, 0.10f);
            Spawn(parent, prefabPath, name, new Vector3(x, y, z), yaw, scale);
        }

        static void Spawn(Transform parent, string prefabPath, string name, Vector3 localPos, float yaw, float scale)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            GameObject go = prefab != null
                ? (GameObject)PrefabUtility.InstantiatePrefab(prefab)
                : new GameObject(name + " MISSING");
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            go.transform.localScale = Vector3.one * scale;
        }

        static void Lamp(GameObject parent, VillageLook.Palette palette, Vector3 pos)
        {
            var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.name = "Square Lamp";
            pole.transform.SetParent(parent.transform, false);
            pole.transform.localPosition = pos + new Vector3(0f, 0.04f, 0f);
            pole.transform.localScale = new Vector3(0.008f, 0.04f, 0.008f);
            pole.GetComponent<MeshRenderer>().sharedMaterial = palette.DarkTimber;
            Object.DestroyImmediate(pole.GetComponent<Collider>());
            var glow = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            glow.name = "Lamp Glow";
            glow.transform.SetParent(parent.transform, false);
            glow.transform.localPosition = pos + new Vector3(0f, 0.085f, 0f);
            glow.transform.localScale = Vector3.one * 0.016f;
            glow.GetComponent<MeshRenderer>().sharedMaterial = palette.WarmWindow;
            glow.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            Object.DestroyImmediate(glow.GetComponent<Collider>());
        }

        static void RivalMarker(Transform parent, VillageLook.Palette palette, string name, Vector3 xz, Material a, Material b)
        {
            float y = VillageMeshKit.SnowHeight(xz.x, xz.z);
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(xz.x, y, xz.z);
            var post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            post.transform.SetParent(root.transform, false);
            post.transform.localPosition = new Vector3(0f, 0.025f, 0f);
            post.transform.localScale = new Vector3(0.008f, 0.025f, 0.008f);
            post.GetComponent<MeshRenderer>().sharedMaterial = a;
            Object.DestroyImmediate(post.GetComponent<Collider>());
            var flag = GameObject.CreatePrimitive(PrimitiveType.Cube);
            flag.transform.SetParent(root.transform, false);
            flag.transform.localPosition = new Vector3(0.012f, 0.042f, 0f);
            flag.transform.localScale = new Vector3(0.024f, 0.014f, 0.003f);
            flag.GetComponent<MeshRenderer>().sharedMaterial = b;
            Object.DestroyImmediate(flag.GetComponent<Collider>());
        }

        static void CapturePreviews()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                WriteReport("Screenshot skipped: no Main Camera.");
                return;
            }

            foreach (var particles in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
                particles.Simulate(3.5f, true, true);

            // Warm up URP so the first saved frame is fully lit.
            Capture(cam, PreviewPath, new Vector3(1.15f, 2.55f, -8.25f), new Vector3(0f, 2.12f, 0f), 30f);
            Capture(cam, PreviewPath, new Vector3(1.15f, 2.55f, -8.25f), new Vector3(0f, 2.12f, 0f), 30f);
            Capture(cam, PreviewAnglePath, new Vector3(-1.6f, 3.05f, -6.6f), new Vector3(0f, 1.35f, 0f), 34f);
            Capture(cam, PreviewClosePath, new Vector3(0.35f, 2.55f, -6.15f), new Vector3(0f, 1.15f, 0.05f), 28f);

            cam.fieldOfView = 30f;
            cam.transform.position = new Vector3(1.15f, 2.55f, -8.25f);
            cam.transform.LookAt(new Vector3(0f, 2.12f, 0f));
        }

        static void Capture(Camera cam, string path, Vector3 pos, Vector3 look, float fov)
        {
            cam.fieldOfView = fov;
            cam.transform.position = pos;
            cam.transform.LookAt(look);

            const int width = 1280;
            const int height = 720;
            var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            var prev = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(width, height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            tex.Apply();
            cam.targetTexture = prev;
            RenderTexture.active = null;

            Directory.CreateDirectory("Assets/Generated");
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            rt.Release();
            Object.DestroyImmediate(rt);
            AssetDatabase.ImportAsset(path);
            Debug.Log("Wrote preview screenshot to " + path);
        }

        static string VerifyPhase2AndVillage()
        {
            var sb = new StringBuilder();
            Check(sb, "Main Camera", GameObject.Find("Main Camera") != null);
            Check(sb, "Orbit Camera", Object.FindFirstObjectByType<SnowGlobeOrbitCamera>() != null);
            Check(sb, "Glass Outer", GameObject.Find("Glass Outer") != null);
            Check(sb, "Glass Inner", GameObject.Find("Glass Inner") != null);
            Check(sb, "OrnamentBase", GameObject.Find("OrnamentBase") != null);
            Check(sb, "Inscription Plaque", GameObject.Find("Inscription Plaque") != null);
            Check(sb, "Snow Terrain", GameObject.Find("Snow Terrain") != null);
            Check(sb, "Snowfall", GameObject.Find("Snowfall") != null);
            Check(sb, "SnowfallController", Object.FindFirstObjectByType<SnowfallController>() != null);
            Check(sb, "Moon Key", GameObject.Find("Moon Key") != null);
            Check(sb, "Warm Interior Glow", GameObject.Find("Warm Interior Glow") != null);
            Check(sb, "Village", GameObject.Find("Village") != null);
            Check(sb, "David and Dori Retreat", GameObject.Find("David and Dori Retreat") != null);
            Check(sb, "Robert Residence", GameObject.Find("Robert Residence") != null);
            Check(sb, "Sharon Hawaiian Residence", GameObject.Find("Sharon Hawaiian Residence") != null);
            Check(sb, "Alan Harvey Residence", GameObject.Find("Alan Harvey Residence") != null);
            Check(sb, "John Harvey Residence", GameObject.Find("John Harvey Residence") != null);
            Check(sb, "Karen and Mike Ranch", GameObject.Find("Karen and Mike Ranch") != null);
            Check(sb, "Communal Christmas Tree", GameObject.Find("Communal Christmas Tree") != null);
            Check(sb, "BROOKS Entrance", GameObject.Find("BROOKS Entrance") != null);
            Check(sb, "HARVEY Sign", GameObject.Find("HARVEY Sign") != null);
            Check(sb, "MAGUIRE Sign", GameObject.Find("MAGUIRE Sign") != null);
            Check(sb, "Roadside Travel Stop", GameObject.Find("Roadside Travel Stop") != null);
            Check(sb, "Ranch Nativity", GameObject.Find("Ranch Nativity") != null);
            Check(sb, "Uncle David Aggie Detail", GameObject.Find("Uncle David Aggie Detail") != null);
            return sb.ToString();
        }

        static void Check(StringBuilder sb, string name, bool ok)
        {
            sb.Append(ok ? "OK  " : "MISSING  ");
            sb.AppendLine(name);
        }

        static void WriteReport(string message)
        {
            Directory.CreateDirectory("Logs");
            File.WriteAllText(ReportPath, message + "\n" + System.DateTime.Now);
        }
    }
}
