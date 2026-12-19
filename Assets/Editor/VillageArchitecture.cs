using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Builds reusable Phase 3 residence prefabs and village props from original geometry.
    /// </summary>
    public static class VillageArchitecture
    {
        static VillageLook.Palette P;
        static Mesh Quad;
        static Mesh StarMesh;
        static Mesh Cylinder8;
        static Mesh Cylinder12;

        public static void BuildAllPrefabs(VillageLook.Palette palette)
        {
            P = palette;
            Quad = VillageLook.SaveVillageMesh(SnowGlobeAssetFactory.CreateQuad("VillageQuad"), "VillageQuad");
            StarMesh = VillageLook.SaveVillageMesh(VillageMeshKit.Star("VillageStar", 0.028f, 0.012f, 0.006f), "VillageStar");
            Cylinder8 = VillageLook.SaveVillageMesh(VillageMeshKit.Cylinder("VillageCyl8", 0.5f, 1f, 8), "VillageCyl8");
            Cylinder12 = VillageLook.SaveVillageMesh(VillageMeshKit.Cylinder("VillageCyl12", 0.5f, 1f, 12), "VillageCyl12");

            SavePrefab(BuildDavidDori(), "Assets/Prefabs/Village/BrooksDavidDori.prefab");
            SavePrefab(BuildRobert(), "Assets/Prefabs/Village/BrooksRobert.prefab");
            SavePrefab(BuildSharon(), "Assets/Prefabs/Village/BrooksSharon.prefab");
            SavePrefab(BuildHarvey(true), "Assets/Prefabs/Village/HarveyAlan.prefab");
            SavePrefab(BuildHarvey(false), "Assets/Prefabs/Village/HarveyJohn.prefab");
            SavePrefab(BuildMaguire(), "Assets/Prefabs/Village/MaguireRanch.prefab");
            SavePrefab(BuildCommunalTree(), "Assets/Prefabs/Village/CommunalChristmasTree.prefab");
            SavePrefab(BuildPalm(), "Assets/Prefabs/Village/PalmTree.prefab");
            SavePrefab(BuildEv(), "Assets/Prefabs/Village/ElectricSedan.prefab");
            SavePrefab(BuildTruck(), "Assets/Prefabs/Village/PickupTruck.prefab");
            SavePrefab(BuildTravelStop(), "Assets/Prefabs/Village/TravelStop.prefab");
            SavePrefab(BuildBrooksCrest(), "Assets/Prefabs/Village/BrooksCrest.prefab");
            SavePrefab(BuildSign("HARVEY Sign", P.SignHarvey, P.BurntOrange), "Assets/Prefabs/Village/HarveySign.prefab");
            SavePrefab(BuildSign("MAGUIRE Sign", P.SignMaguire, P.DarkTimber), "Assets/Prefabs/Village/MaguireSign.prefab");
            SavePrefab(BuildNativity(), "Assets/Prefabs/Village/RanchNativity.prefab");
            SavePrefab(BuildCowboyTree(), "Assets/Prefabs/Village/CowboyChristmasTree.prefab");
            SavePrefab(BuildTropicalTree(), "Assets/Prefabs/Village/TropicalChristmasTree.prefab");
            AssetDatabase.SaveAssets();
        }

        static GameObject BuildDavidDori()
        {
            var root = new GameObject("BrooksDavidDori");
            Foundation(root, 0.20f, 0.15f, 0.018f, P.Stone);
            Body(root, 0.18f, 0.13f, 0.09f, 0.018f, P.Stone);
            Body(root, 0.175f, 0.125f, 0.055f, 0.108f, P.Timber);
            TimberFrame(root, 0.18f, 0.13f, 0.09f, 0.108f);
            Gable(root, 0.20f, 0.15f, 0.163f, 0.07f, P.Shingle, true);
            Chimney(root, new Vector3(0.055f, 0.163f, 0.02f), 0.07f, P.Stone);
            Door(root, new Vector3(0f, 0.018f, -0.066f), 0.028f, 0.048f, P.DarkTimber);
            Window(root, new Vector3(-0.055f, 0.055f, -0.066f), 0.028f, 0.026f, P.WarmWindow, P.Timber);
            Window(root, new Vector3(0.055f, 0.055f, -0.066f), 0.028f, 0.026f, P.WarmWindow, P.Timber);
            Window(root, new Vector3(-0.05f, 0.125f, -0.064f), 0.024f, 0.022f, P.WarmWindow, P.Timber);
            Window(root, new Vector3(0.05f, 0.125f, -0.064f), 0.024f, 0.022f, P.WarmWindow, P.Timber);
            Window(root, new Vector3(-0.091f, 0.07f, 0f), 0.022f, 0.024f, P.WarmWindow, P.Timber, 90f);
            Porch(root, 0.12f, 0.04f, 0.018f, P.Timber, P.Stone);
            Wreath(root, new Vector3(0f, 0.055f, -0.072f), 0.012f, P.Wreath, P.OrnamentRed);
            Garland(root, new Vector3(0f, 0.10f, -0.068f), 0.14f);
            Woodpile(root, new Vector3(0.11f, 0.018f, 0.02f));
            return root;
        }

        static GameObject BuildRobert()
        {
            var root = new GameObject("BrooksRobert");
            Foundation(root, 0.22f, 0.14f, 0.012f, P.Steel);
            Body(root, 0.20f, 0.12f, 0.07f, 0.012f, P.WhiteTrim);
            // Curtain glass
            Panel(root, "Glass Front", new Vector3(0f, 0.048f, -0.061f), new Vector3(0.16f, 0.055f, 0.004f), P.GlassPane);
            Panel(root, "Glass Side", new Vector3(0.101f, 0.048f, 0f), new Vector3(0.004f, 0.055f, 0.09f), P.GlassPane);
            // Cantilevered upper volume
            Body(root, 0.16f, 0.10f, 0.045f, 0.082f, P.Steel);
            Panel(root, "Upper Glass", new Vector3(0.01f, 0.104f, -0.051f), new Vector3(0.12f, 0.032f, 0.004f), P.CoolWindow);
            FlatRoof(root, 0.22f, 0.14f, 0.082f, P.Steel);
            FlatRoof(root, 0.17f, 0.11f, 0.128f, P.WhiteTrim);
            Door(root, new Vector3(-0.06f, 0.012f, -0.062f), 0.024f, 0.046f, P.Steel);
            Window(root, new Vector3(0.04f, 0.05f, -0.063f), 0.05f, 0.04f, P.CoolWindow, P.Steel);
            // Electric-blue / silver holiday strip
            Panel(root, "Blue Light Strip", new Vector3(0f, 0.078f, -0.064f), new Vector3(0.18f, 0.006f, 0.005f), P.CoolWindow);
            Panel(root, "Glass Upper Band", new Vector3(0f, 0.104f, -0.052f), new Vector3(0.14f, 0.028f, 0.004f), P.GlassPane);
            Panel(root, "Silver Planter L", new Vector3(-0.09f, 0.02f, -0.08f), new Vector3(0.03f, 0.016f, 0.02f), P.Chrome);
            Panel(root, "Silver Planter R", new Vector3(0.09f, 0.02f, -0.08f), new Vector3(0.03f, 0.016f, 0.02f), P.Chrome);
            // Subtle coin garden marker, original B disc, not a brand mark
            var coin = Prim(root, "Garden Coin", PrimitiveType.Cylinder, new Vector3(0.08f, 0.018f, -0.09f), new Vector3(0.016f, 0.002f, 0.016f), P.Coin);
            coin.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var carport = Panel(root, "Carport", new Vector3(0.13f, 0.055f, 0.01f), new Vector3(0.07f, 0.004f, 0.10f), P.Steel);
            carport.transform.localPosition = new Vector3(0.13f, 0.055f, 0.01f);
            Prim(root, "Carport Post", PrimitiveType.Cylinder, new Vector3(0.155f, 0.028f, -0.03f), new Vector3(0.008f, 0.028f, 0.008f), P.Steel);
            return root;
        }

        static GameObject BuildSharon()
        {
            var root = new GameObject("BrooksSharon");
            // Raised lanai platform
            Panel(root, "Lanai Deck", new Vector3(0f, 0.016f, 0f), new Vector3(0.22f, 0.016f, 0.16f), P.TropicalWood);
            Body(root, 0.16f, 0.11f, 0.07f, 0.024f, P.TropicalWood);
            Panel(root, "Ocean Band", new Vector3(0f, 0.04f, 0f), new Vector3(0.164f, 0.012f, 0.114f), P.Ocean);
            Panel(root, "Cream Lanai Wall", new Vector3(0f, 0.07f, 0.04f), new Vector3(0.15f, 0.04f, 0.02f), P.Cream);
            // Open-air posts
            Post(root, new Vector3(-0.09f, 0.024f, -0.07f), 0.07f, P.TropicalWood);
            Post(root, new Vector3(0.09f, 0.024f, -0.07f), 0.07f, P.TropicalWood);
            Post(root, new Vector3(-0.09f, 0.024f, 0.07f), 0.07f, P.TropicalWood);
            Post(root, new Vector3(0.09f, 0.024f, 0.07f), 0.07f, P.TropicalWood);
            Hip(root, 0.24f, 0.18f, 0.094f, 0.035f, P.Ocean);
            Door(root, new Vector3(0f, 0.024f, -0.056f), 0.026f, 0.046f, P.Ocean);
            Window(root, new Vector3(-0.05f, 0.055f, -0.056f), 0.03f, 0.028f, P.TropicWindow, P.TropicalWood);
            Window(root, new Vector3(0.05f, 0.055f, -0.056f), 0.03f, 0.028f, P.TropicWindow, P.TropicalWood);
            // Legal library: shelves and bound volumes visible at the side opening
            Panel(root, "Library Shelf", new Vector3(-0.078f, 0.055f, 0.01f), new Vector3(0.01f, 0.05f, 0.06f), P.DarkTimber);
            Panel(root, "Law Volumes A", new Vector3(-0.074f, 0.048f, 0.00f), new Vector3(0.008f, 0.028f, 0.05f), P.Books);
            Panel(root, "Law Volumes B", new Vector3(-0.074f, 0.072f, 0.00f), new Vector3(0.008f, 0.016f, 0.05f), P.Leather);
            Panel(root, "Ocean Rail", new Vector3(0f, 0.038f, -0.078f), new Vector3(0.20f, 0.006f, 0.006f), P.Ocean);
            FlowerBed(root, new Vector3(-0.08f, 0.02f, -0.09f));
            FlowerBed(root, new Vector3(0.08f, 0.02f, -0.09f));
            return root;
        }

        static GameObject BuildHarvey(bool alan)
        {
            var root = new GameObject(alan ? "HarveyAlan" : "HarveyJohn");
            float w = alan ? 0.17f : 0.19f;
            float d = alan ? 0.13f : 0.14f;
            Foundation(root, w + 0.02f, d + 0.02f, 0.014f, P.Stone);
            Body(root, w, d, alan ? 0.085f : 0.10f, 0.014f, P.Cedar);
            if (!alan)
            {
                // John's house is an L with a side wing and dormer, distinct from Alan's simpler lodge
                Body(root, 0.08f, 0.08f, 0.07f, 0.014f, P.Cedar, new Vector3(0.10f, 0f, 0.02f));
                Panel(root, "Dormer", new Vector3(0f, 0.125f, -0.03f), new Vector3(0.05f, 0.03f, 0.04f), P.Cedar);
                Gable(root, 0.055f, 0.045f, 0.14f, 0.025f, P.Shingle, true, new Vector3(0f, 0f, -0.03f));
            }

            Gable(root, w + 0.02f, d + 0.02f, alan ? 0.099f : 0.114f, alan ? 0.065f : 0.055f, P.Shingle, true);
            Chimney(root, new Vector3(alan ? -0.05f : 0.055f, alan ? 0.099f : 0.114f, 0.02f), 0.055f, P.Stone);
            Door(root, new Vector3(alan ? -0.02f : 0.02f, 0.014f, -d * 0.5f - 0.001f), 0.026f, 0.046f, P.DarkTimber);
            Window(root, new Vector3(alan ? 0.04f : -0.045f, 0.055f, -d * 0.5f - 0.001f), 0.028f, 0.026f, P.HarveyWindow, P.WhiteTrim);
            Window(root, new Vector3(-0.045f, alan ? 0.055f : 0.07f, -d * 0.5f - 0.001f), 0.024f, 0.022f, P.HarveyWindow, P.WhiteTrim);
            if (alan)
                Window(root, new Vector3(0.086f, 0.055f, 0f), 0.022f, 0.024f, P.HarveyWindow, P.WhiteTrim, 90f);
            Porch(root, w * 0.7f, 0.035f, 0.014f, P.Cedar, P.BurntOrange);
            // UT-inspired original decorations: burnt orange shutters, gold star, horn wreath
            Panel(root, "Orange Shutter L", new Vector3(-0.058f, 0.055f, -d * 0.5f - 0.004f), new Vector3(0.012f, 0.034f, 0.005f), P.BurntOrange);
            Panel(root, "Orange Shutter R", new Vector3(0.058f, 0.055f, -d * 0.5f - 0.004f), new Vector3(0.012f, 0.034f, 0.005f), P.BurntOrange);
            Panel(root, "Orange Door Surround", new Vector3(alan ? -0.02f : 0.02f, 0.04f, -d * 0.5f - 0.005f), new Vector3(0.036f, 0.05f, 0.003f), P.BurntOrange);
            var star = MeshObj(root, "Gold Star", StarMesh, new Vector3(0f, alan ? 0.15f : 0.155f, -0.02f), Vector3.one * 1.6f, P.UtGold);
            star.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
            HornWreath(root, new Vector3(alan ? -0.02f : 0.02f, 0.055f, -d * 0.5f - 0.008f));
            GarlandColor(root, new Vector3(0f, 0.09f, -d * 0.5f - 0.004f), w * 0.85f, P.BurntOrange);
            Panel(root, "White Band", new Vector3(0f, 0.04f, -d * 0.5f - 0.003f), new Vector3(w * 0.9f, 0.008f, 0.003f), P.WhiteTrim);
            Panel(root, "Orange Fascia", new Vector3(0f, alan ? 0.098f : 0.113f, -d * 0.5f - 0.01f), new Vector3(w + 0.02f, 0.01f, 0.008f), P.BurntOrange);
            Panel(root, "Gold Fascia", new Vector3(0f, alan ? 0.090f : 0.105f, -d * 0.5f - 0.01f), new Vector3(w + 0.02f, 0.004f, 0.006f), P.UtGold);
            return root;
        }

        static GameObject BuildMaguire()
        {
            var root = new GameObject("MaguireRanch");
            Foundation(root, 0.28f, 0.14f, 0.016f, P.Stone);
            Body(root, 0.26f, 0.12f, 0.075f, 0.016f, P.Timber);
            // Stone wainscot
            Panel(root, "Stone Base", new Vector3(0f, 0.032f, 0f), new Vector3(0.262f, 0.032f, 0.122f), P.Stone);
            Shed(root, 0.28f, 0.15f, 0.091f, 0.028f, P.Shingle);
            Chimney(root, new Vector3(-0.09f, 0.091f, 0.01f), 0.06f, P.Stone);
            Door(root, new Vector3(-0.04f, 0.016f, -0.061f), 0.028f, 0.046f, P.DarkTimber);
            Window(root, new Vector3(0.04f, 0.052f, -0.061f), 0.03f, 0.026f, P.RanchWindow, P.Bronze);
            Window(root, new Vector3(0.09f, 0.052f, -0.061f), 0.026f, 0.024f, P.RanchWindow, P.Bronze);
            Window(root, new Vector3(-0.09f, 0.052f, -0.061f), 0.026f, 0.024f, P.RanchWindow, P.Bronze);
            Porch(root, 0.24f, 0.04f, 0.016f, P.Timber, P.Bronze);
            var star = MeshObj(root, "Texas Star", StarMesh, new Vector3(0.0f, 0.078f, -0.064f), Vector3.one * 1.15f, P.Bronze);
            star.transform.localScale = Vector3.one * 1.2f;
            // Hitching rail and wagon wheel
            Panel(root, "Hitch Rail", new Vector3(0.12f, 0.03f, -0.09f), new Vector3(0.06f, 0.006f, 0.006f), P.DarkTimber);
            var wheel = Prim(root, "Wagon Wheel", PrimitiveType.Cylinder, new Vector3(-0.14f, 0.03f, -0.04f), new Vector3(0.04f, 0.004f, 0.04f), P.DarkTimber);
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            // Illuminated ranch cross, integrated landscaping
            Panel(root, "Cross Upright", new Vector3(0.15f, 0.055f, 0.06f), new Vector3(0.008f, 0.07f, 0.008f), P.CrossGlow);
            Panel(root, "Cross Beam", new Vector3(0.15f, 0.072f, 0.06f), new Vector3(0.032f, 0.008f, 0.008f), P.CrossGlow);
            return root;
        }

        static GameObject BuildCommunalTree()
        {
            var root = new GameObject("CommunalChristmasTree");
            Prim(root, "Trunk", PrimitiveType.Cylinder, new Vector3(0f, 0.04f, 0f), new Vector3(0.03f, 0.04f, 0.03f), P.Bark);
            for (int i = 0; i < 5; i++)
            {
                float y = 0.06f + i * 0.07f;
                float s = 0.16f - i * 0.024f;
                var foliage = MeshObj(root, "Foliage" + i, VillageLook.SaveVillageMesh(SnowGlobeAssetFactory.CreateCone(s, 0.12f, 10), "CommunalFoliage" + i),
                    new Vector3(0f, y, 0f), Vector3.one, P.Evergreen);
                MeshObj(foliage, "Snow", VillageLook.SaveVillageMesh(SnowGlobeAssetFactory.CreateCone(s * 0.72f, 0.04f, 10), "CommunalSnow" + i),
                    new Vector3(0f, 0.08f, 0f), Vector3.one, P.Snow);
            }

            var star = MeshObj(root, "Tree Star", StarMesh, new Vector3(0f, 0.44f, 0f), Vector3.one * 1.6f, P.OrnamentGold);
            Color[] cols = { new Color(0.8f, 0.12f, 0.1f), new Color(0.85f, 0.7f, 0.2f), new Color(0.15f, 0.35f, 0.7f), new Color(0.8f, 0.8f, 0.85f) };
            for (int i = 0; i < 14; i++)
            {
                float a = i / 14f * Mathf.PI * 2f;
                float y = 0.10f + (i % 5) * 0.055f;
                float r = 0.09f - (i % 5) * 0.012f;
                var orn = Prim(root, "Ornament" + i, PrimitiveType.Sphere, new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r), Vector3.one * 0.016f,
                    i % 2 == 0 ? P.OrnamentRed : P.OrnamentGold);
                orn.GetComponent<MeshRenderer>().sharedMaterial = i % 2 == 0 ? P.OrnamentRed : P.OrnamentGold;
            }

            return root;
        }

        static GameObject BuildPalm()
        {
            var root = new GameObject("PalmTree");
            for (int i = 0; i < 5; i++)
            {
                var seg = Prim(root, "Trunk" + i, PrimitiveType.Cylinder, new Vector3(i * 0.004f, 0.03f + i * 0.035f, 0f),
                    new Vector3(0.018f - i * 0.0015f, 0.02f, 0.018f - i * 0.0015f), P.PalmBark);
                seg.transform.localRotation = Quaternion.Euler(0f, 0f, -6f);
            }

            for (int i = 0; i < 8; i++)
            {
                float a = i / 8f * 360f;
                var frond = Panel(root, "Frond" + i, new Vector3(0.045f, 0.195f, 0f), new Vector3(0.12f, 0.008f, 0.028f), P.PalmLeaf);
                frond.transform.localRotation = Quaternion.Euler(28f, a, 8f);
            }

            return root;
        }

        static GameObject BuildEv()
        {
            var root = new GameObject("ElectricSedan");
            Panel(root, "Body", new Vector3(0f, 0.016f, 0f), new Vector3(0.07f, 0.016f, 0.032f), P.CarBody);
            Panel(root, "Cabin", new Vector3(-0.004f, 0.028f, 0f), new Vector3(0.038f, 0.014f, 0.028f), P.GlassPane);
            Panel(root, "Nose", new Vector3(0.032f, 0.014f, 0f), new Vector3(0.012f, 0.01f, 0.028f), P.Chrome);
            Wheel(root, new Vector3(0.022f, 0.008f, 0.016f));
            Wheel(root, new Vector3(0.022f, 0.008f, -0.016f));
            Wheel(root, new Vector3(-0.022f, 0.008f, 0.016f));
            Wheel(root, new Vector3(-0.022f, 0.008f, -0.016f));
            Panel(root, "Blue Accent", new Vector3(0f, 0.012f, 0.0165f), new Vector3(0.05f, 0.003f, 0.002f), P.CoolWindow);
            return root;
        }

        static GameObject BuildTruck()
        {
            var root = new GameObject("PickupTruck");
            Panel(root, "Cab", new Vector3(-0.012f, 0.022f, 0f), new Vector3(0.032f, 0.024f, 0.034f), P.TruckBody);
            Panel(root, "Bed", new Vector3(0.024f, 0.016f, 0f), new Vector3(0.036f, 0.014f, 0.034f), P.TruckBody);
            Panel(root, "Cabin Glass", new Vector3(-0.012f, 0.03f, 0f), new Vector3(0.022f, 0.012f, 0.03f), P.GlassPane);
            Wheel(root, new Vector3(0.02f, 0.009f, 0.018f));
            Wheel(root, new Vector3(0.02f, 0.009f, -0.018f));
            Wheel(root, new Vector3(-0.02f, 0.009f, 0.018f));
            Wheel(root, new Vector3(-0.02f, 0.009f, -0.018f));
            return root;
        }

        static GameObject BuildTravelStop()
        {
            var root = new GameObject("TravelStop");
            Panel(root, "Pad", new Vector3(0f, 0.006f, 0f), new Vector3(0.12f, 0.008f, 0.08f), P.Path);
            Panel(root, "Canopy", new Vector3(0f, 0.055f, 0f), new Vector3(0.10f, 0.006f, 0.06f), P.WhiteTrim);
            Post(root, new Vector3(-0.04f, 0.01f, -0.02f), 0.045f, P.Steel);
            Post(root, new Vector3(0.04f, 0.01f, -0.02f), 0.045f, P.Steel);
            Post(root, new Vector3(-0.04f, 0.01f, 0.02f), 0.045f, P.Steel);
            Post(root, new Vector3(0.04f, 0.01f, 0.02f), 0.045f, P.Steel);
            Panel(root, "Pump A", new Vector3(-0.02f, 0.022f, 0f), new Vector3(0.012f, 0.028f, 0.01f), P.TexasRed);
            Panel(root, "Pump B", new Vector3(0.02f, 0.022f, 0f), new Vector3(0.012f, 0.028f, 0.01f), P.TexasRed);
            // Original festive beaver mascot, not a brand logo
            Prim(root, "Beaver Body", PrimitiveType.Sphere, new Vector3(0.055f, 0.028f, -0.03f), new Vector3(0.028f, 0.032f, 0.022f), P.Beaver);
            Prim(root, "Beaver Head", PrimitiveType.Sphere, new Vector3(0.055f, 0.048f, -0.03f), new Vector3(0.02f, 0.018f, 0.018f), P.Beaver);
            Panel(root, "Beaver Teeth", new Vector3(0.055f, 0.044f, -0.02f), new Vector3(0.008f, 0.006f, 0.004f), P.WhiteTrim);
            Panel(root, "Beaver Cap", new Vector3(0.055f, 0.058f, -0.03f), new Vector3(0.022f, 0.008f, 0.02f), P.BeaverCap);
            Panel(root, "Beaver Scarf", new Vector3(0.055f, 0.038f, -0.03f), new Vector3(0.024f, 0.006f, 0.02f), P.OrnamentRed);
            Panel(root, "Festive Lights", new Vector3(0f, 0.052f, -0.03f), new Vector3(0.09f, 0.003f, 0.003f), P.WarmWindow);
            return root;
        }

        static GameObject BuildBrooksCrest()
        {
            var root = new GameObject("BrooksCrest");
            Panel(root, "Stone Pier L", new Vector3(-0.05f, 0.04f, 0f), new Vector3(0.028f, 0.08f, 0.028f), P.Stone);
            Panel(root, "Stone Pier R", new Vector3(0.05f, 0.04f, 0f), new Vector3(0.028f, 0.08f, 0.028f), P.Stone);
            Panel(root, "Lintel", new Vector3(0f, 0.085f, 0f), new Vector3(0.13f, 0.016f, 0.03f), P.Stone);
            var plaque = MeshObj(root, "BROOKS Plaque", Quad, new Vector3(0f, 0.055f, -0.016f), new Vector3(0.09f, 0.028f, 1f), P.SignBrooks);
            plaque.transform.localRotation = Quaternion.identity;
            MeshObj(root, "Crest Star", StarMesh, new Vector3(0f, 0.10f, -0.01f), Vector3.one * 0.7f, P.OrnamentGold);
            return root;
        }

        static GameObject BuildSign(string name, Material sign, Material postMat)
        {
            var root = new GameObject(name);
            Post(root, new Vector3(-0.03f, 0f, 0f), 0.05f, postMat);
            Post(root, new Vector3(0.03f, 0f, 0f), 0.05f, postMat);
            MeshObj(root, "Board", Quad, new Vector3(0f, 0.055f, -0.004f), new Vector3(0.08f, 0.024f, 1f), sign);
            return root;
        }

        static GameObject BuildNativity()
        {
            var root = new GameObject("RanchNativity");
            Panel(root, "Stable Floor", new Vector3(0f, 0.006f, 0f), new Vector3(0.07f, 0.008f, 0.05f), P.Timber);
            Panel(root, "Stable Back", new Vector3(0f, 0.028f, 0.02f), new Vector3(0.07f, 0.04f, 0.006f), P.Timber);
            Gable(root, 0.075f, 0.055f, 0.048f, 0.018f, P.Shingle, false);
            // Simple original figures: adult silhouettes and a manger, respectful landscaping
            Prim(root, "Figure Left", PrimitiveType.Capsule, new Vector3(-0.016f, 0.022f, 0f), new Vector3(0.01f, 0.016f, 0.01f), P.Cream);
            Prim(root, "Figure Right", PrimitiveType.Capsule, new Vector3(0.016f, 0.022f, 0f), new Vector3(0.01f, 0.016f, 0.01f), P.Leather);
            Panel(root, "Manger", new Vector3(0f, 0.012f, -0.006f), new Vector3(0.018f, 0.008f, 0.012f), P.DarkTimber);
            Prim(root, "Manger Glow", PrimitiveType.Sphere, new Vector3(0f, 0.016f, -0.006f), Vector3.one * 0.008f, P.WarmWindow);
            return root;
        }

        static GameObject BuildCowboyTree()
        {
            var root = new GameObject("CowboyChristmasTree");
            Prim(root, "Trunk", PrimitiveType.Cylinder, new Vector3(0f, 0.025f, 0f), new Vector3(0.016f, 0.025f, 0.016f), P.Bark);
            for (int i = 0; i < 4; i++)
            {
                MeshObj(root, "Foliage" + i,
                    VillageLook.SaveVillageMesh(SnowGlobeAssetFactory.CreateCone(0.07f - i * 0.012f, 0.07f, 8), "CowboyFoliage" + i),
                    new Vector3(0f, 0.03f + i * 0.045f, 0f), Vector3.one, P.Evergreen);
            }

            MeshObj(root, "Star", StarMesh, new Vector3(0f, 0.23f, 0f), Vector3.one, P.Bronze);
            Prim(root, "Ornament", PrimitiveType.Sphere, new Vector3(0.03f, 0.08f, 0.02f), Vector3.one * 0.012f, P.TexasRed);
            Prim(root, "Ornament2", PrimitiveType.Sphere, new Vector3(-0.025f, 0.11f, -0.015f), Vector3.one * 0.012f, P.OrnamentGold);
            return root;
        }

        static GameObject BuildTropicalTree()
        {
            var root = new GameObject("TropicalChristmasTree");
            Prim(root, "Trunk", PrimitiveType.Cylinder, new Vector3(0f, 0.04f, 0f), new Vector3(0.014f, 0.04f, 0.014f), P.PalmBark);
            for (int i = 0; i < 6; i++)
            {
                float a = i / 6f * 360f;
                var leaf = Panel(root, "Leaf" + i, new Vector3(0f, 0.09f, 0f), new Vector3(0.07f, 0.006f, 0.018f), P.PalmLeaf);
                leaf.transform.localRotation = Quaternion.Euler(25f, a, 0f);
            }

            Prim(root, "Flower Ornament", PrimitiveType.Sphere, new Vector3(0.02f, 0.10f, 0.01f), Vector3.one * 0.012f, P.FlowerPink);
            Prim(root, "Gold Ornament", PrimitiveType.Sphere, new Vector3(-0.018f, 0.085f, -0.012f), Vector3.one * 0.01f, P.OrnamentGold);
            MeshObj(root, "Star", StarMesh, new Vector3(0f, 0.14f, 0f), Vector3.one * 0.8f, P.OrnamentGold);
            return root;
        }

        static void Foundation(GameObject root, float w, float d, float h, Material mat)
        {
            Panel(root, "Foundation", new Vector3(0f, h * 0.5f, 0f), new Vector3(w, h, d), mat);
        }

        static void Body(GameObject root, float w, float d, float h, float y, Material mat, Vector3? offset = null)
        {
            Vector3 o = offset ?? Vector3.zero;
            Panel(root, "Walls", o + new Vector3(0f, y + h * 0.5f, 0f), new Vector3(w, h, d), mat);
        }

        static void TimberFrame(GameObject root, float w, float d, float h, float y)
        {
            Panel(root, "Beam Top", new Vector3(0f, y + h, -d * 0.5f), new Vector3(w, 0.008f, 0.008f), P.DarkTimber);
            Panel(root, "Post L", new Vector3(-w * 0.5f, y + h * 0.5f, -d * 0.5f), new Vector3(0.008f, h, 0.008f), P.DarkTimber);
            Panel(root, "Post R", new Vector3(w * 0.5f, y + h * 0.5f, -d * 0.5f), new Vector3(0.008f, h, 0.008f), P.DarkTimber);
            Panel(root, "Cross", new Vector3(0f, y + h * 0.5f, -d * 0.5f), new Vector3(0.006f, h, 0.006f), P.DarkTimber);
        }

        static void Gable(GameObject root, float w, float d, float wallTop, float rise, Material mat, bool snow, Vector3? offset = null)
        {
            Vector3 o = offset ?? Vector3.zero;
            var mesh = VillageLook.SaveVillageMesh(VillageMeshKit.GableRoof("Gable_" + w + "_" + d + "_" + rise, w, d, rise, 0.012f),
                "Gable_" + Mathf.RoundToInt(w * 1000) + "_" + Mathf.RoundToInt(d * 1000) + "_" + Mathf.RoundToInt(rise * 1000));
            MeshObj(root, "Roof", mesh, o + new Vector3(0f, wallTop, 0f), Vector3.one, mat);
            if (snow)
            {
                var snowMesh = VillageLook.SaveVillageMesh(VillageMeshKit.GableRoof("GableSnow_" + w, w * 0.72f, d * 0.72f, rise * 0.55f, 0.004f),
                    "GableSnow_" + Mathf.RoundToInt(w * 1000));
                MeshObj(root, "Roof Snow", snowMesh, o + new Vector3(0f, wallTop + rise * 0.38f, 0f), Vector3.one, P.Snow);
            }
        }

        static void Hip(GameObject root, float w, float d, float wallTop, float rise, Material mat)
        {
            var mesh = VillageLook.SaveVillageMesh(VillageMeshKit.HipRoof("Hip_" + w, w, d, rise, 0.016f),
                "Hip_" + Mathf.RoundToInt(w * 1000));
            MeshObj(root, "Hip Roof", mesh, new Vector3(0f, wallTop, 0f), Vector3.one, mat);
        }

        static void Shed(GameObject root, float w, float d, float wallTop, float rise, Material mat)
        {
            var draft = new VillageMeshKit.Draft();
            draft.AddShedRoof(w, d, 0f, rise, 0.012f);
            var mesh = VillageLook.SaveVillageMesh(draft.Bake("ShedRoof"), "MaguireShedRoof");
            MeshObj(root, "Shed Roof", mesh, new Vector3(0f, wallTop, 0f), Vector3.one, mat);
            var snow = new VillageMeshKit.Draft();
            snow.AddShedRoof(w * 0.96f, d * 0.96f, 0f, rise * 0.9f, 0.008f);
            MeshObj(root, "Roof Snow", VillageLook.SaveVillageMesh(snow.Bake("ShedSnow"), "MaguireShedSnow"),
                new Vector3(0f, wallTop + 0.012f, 0.01f), Vector3.one * 0.7f, P.Snow);
        }

        static void FlatRoof(GameObject root, float w, float d, float y, Material mat)
        {
            Panel(root, "Flat Roof", new Vector3(0f, y + 0.006f, 0f), new Vector3(w, 0.01f, d), mat);
            Panel(root, "Roof Snow", new Vector3(0f, y + 0.013f, 0f), new Vector3(w * 0.55f, 0.003f, d * 0.55f), P.Snow);
        }

        static void Chimney(GameObject root, Vector3 pos, float h, Material mat)
        {
            Panel(root, "Chimney", pos + new Vector3(0f, h * 0.5f, 0f), new Vector3(0.022f, h, 0.022f), mat);
            Panel(root, "Chimney Cap", pos + new Vector3(0f, h + 0.004f, 0f), new Vector3(0.028f, 0.006f, 0.028f), P.Snow);
        }

        static void Door(GameObject root, Vector3 pos, float w, float h, Material mat)
        {
            Panel(root, "Door", pos + new Vector3(0f, h * 0.5f, 0f), new Vector3(w, h, 0.006f), mat);
            Panel(root, "Door Frame", pos + new Vector3(0f, h * 0.5f, -0.002f), new Vector3(w + 0.006f, h + 0.006f, 0.003f), P.WhiteTrim);
        }

        static void Window(GameObject root, Vector3 pos, float w, float h, Material glass, Material frame, float yaw = 0f)
        {
            var holder = new GameObject("Window");
            holder.transform.SetParent(root.transform, false);
            holder.transform.localPosition = pos;
            holder.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            Panel(holder, "Frame", new Vector3(0f, 0f, 0f), new Vector3(w + 0.006f, h + 0.006f, 0.004f), frame);
            Panel(holder, "Pane", new Vector3(0f, 0f, -0.003f), new Vector3(w, h, 0.003f), glass);
            Panel(holder, "Muntin V", new Vector3(0f, 0f, -0.004f), new Vector3(0.002f, h, 0.002f), frame);
            Panel(holder, "Muntin H", new Vector3(0f, 0f, -0.004f), new Vector3(w, 0.002f, 0.002f), frame);
        }

        static void Porch(GameObject root, float w, float depth, float y, Material deck, Material post)
        {
            Panel(root, "Porch Deck", new Vector3(0f, y + 0.004f, -depth - 0.04f), new Vector3(w, 0.008f, depth), deck);
            Post(root, new Vector3(-w * 0.4f, y, -depth - 0.055f), 0.045f, post);
            Post(root, new Vector3(w * 0.4f, y, -depth - 0.055f), 0.045f, post);
            Panel(root, "Porch Roof", new Vector3(0f, y + 0.05f, -depth - 0.04f), new Vector3(w + 0.01f, 0.006f, depth + 0.01f), deck);
        }

        static void Post(GameObject root, Vector3 basePos, float h, Material mat)
        {
            Prim(root, "Post", PrimitiveType.Cylinder, basePos + new Vector3(0f, h * 0.5f, 0f), new Vector3(0.01f, h * 0.5f, 0.01f), mat);
        }

        static void Wreath(GameObject root, Vector3 pos, float r, Material wreath, Material bow)
        {
            var t = Prim(root, "Wreath", PrimitiveType.Cylinder, pos, new Vector3(r * 2f, 0.003f, r * 2f), wreath);
            t.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Prim(root, "Bow", PrimitiveType.Sphere, pos + new Vector3(0f, -r * 0.7f, -0.002f), Vector3.one * 0.008f, bow);
        }

        static void Garland(GameObject root, Vector3 pos, float width)
        {
            Panel(root, "Garland", pos, new Vector3(width, 0.008f, 0.008f), P.Garland);
        }

        static void GarlandColor(GameObject root, Vector3 pos, float width, Material mat)
        {
            Panel(root, "Color Garland", pos, new Vector3(width, 0.008f, 0.008f), mat);
        }

        static void HornWreath(GameObject root, Vector3 pos)
        {
            Wreath(root, pos, 0.012f, P.Wreath, P.BurntOrange);
            var horns = new VillageMeshKit.Draft();
            horns.AddHorn(Vector3.zero, 0.018f, 1.1f, 6, true);
            horns.AddHorn(Vector3.zero, 0.018f, 1.1f, 6, false);
            MeshObj(root, "Horn Motif", VillageLook.SaveVillageMesh(horns.Bake("HornMotif"), "HornMotif"), pos + new Vector3(0f, 0.01f, -0.004f), Vector3.one, P.UtGold);
        }

        static void Woodpile(GameObject root, Vector3 pos)
        {
            for (int i = 0; i < 4; i++)
            {
                var log = Prim(root, "Log" + i, PrimitiveType.Cylinder, pos + new Vector3(0f, 0.008f + (i % 2) * 0.01f, (i / 2) * 0.012f),
                    new Vector3(0.01f, 0.018f, 0.01f), P.Bark);
                log.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            }
        }

        static void FlowerBed(GameObject root, Vector3 pos)
        {
            Prim(root, "Bloom A", PrimitiveType.Sphere, pos + new Vector3(0f, 0.01f, 0f), Vector3.one * 0.012f, P.FlowerPink);
            Prim(root, "Bloom B", PrimitiveType.Sphere, pos + new Vector3(0.012f, 0.009f, 0.006f), Vector3.one * 0.01f, P.FlowerYellow);
        }

        static void Wheel(GameObject root, Vector3 pos)
        {
            var w = Prim(root, "Wheel", PrimitiveType.Cylinder, pos, new Vector3(0.014f, 0.004f, 0.014f), P.Tire);
            w.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        }

        static GameObject Panel(GameObject root, string name, Vector3 pos, Vector3 size, Material mat)
        {
            return Prim(root, name, PrimitiveType.Cube, pos, size, mat);
        }

        static GameObject Prim(GameObject root, string name, PrimitiveType type, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            go.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.On;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        static GameObject MeshObj(GameObject root, string name, Mesh mesh, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            return go;
        }

        static void SavePrefab(GameObject root, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }
    }
}
