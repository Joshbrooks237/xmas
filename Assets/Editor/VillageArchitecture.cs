using UnityEditor;
using UnityEngine;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Builds Phase 4 residence prefabs and village props from original combined geometry.
    /// </summary>
    public static class VillageArchitecture
    {
        static VillageLook.Palette P;

        public static void RebuildFamilyHomes(VillageLook.Palette palette)
        {
            P = palette;
            ReplacePrefabContents("Assets/Prefabs/Village/BrooksDavidDori.prefab", BuildDavidDori());
            ReplacePrefabContents("Assets/Prefabs/Village/BrooksRobert.prefab", BuildRobert());
            ReplacePrefabContents("Assets/Prefabs/Village/HarveyAlan.prefab", BuildHarvey(true));
            ReplacePrefabContents("Assets/Prefabs/Village/HarveyJohn.prefab", BuildHarvey(false));
            ReplacePrefabContents("Assets/Prefabs/Village/MaguireRanch.prefab", BuildMaguire());
            ReplacePrefabContents("Assets/Prefabs/Village/HarveySign.prefab", BuildSign("HARVEY Sign", P.SignHarvey, P.BurntOrange));
            ReplacePrefabContents("Assets/Prefabs/Village/BrooksCrest.prefab", BuildBrooksCrest());
            AssetDatabase.SaveAssets();
        }

        static void ReplacePrefabContents(string path, GameObject built)
        {
            GameObject contents = PrefabUtility.LoadPrefabContents(path);
            try
            {
                for (int i = contents.transform.childCount - 1; i >= 0; i--)
                    Object.DestroyImmediate(contents.transform.GetChild(i).gameObject);

                for (int i = built.transform.childCount - 1; i >= 0; i--)
                    built.transform.GetChild(i).SetParent(contents.transform, false);

                PrefabUtility.SaveAsPrefabAsset(contents, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(contents);
                Object.DestroyImmediate(built);
            }
        }

        public static void BuildAllPrefabs(VillageLook.Palette palette)
        {
            P = palette;
            VillageLook.SaveVillageMesh(SnowGlobeAssetFactory.CreateQuad("VillageQuad"), "VillageQuad");
            VillageLook.SaveVillageMesh(VillageMeshKit.Star("VillageStar", 0.028f, 0.012f, 0.006f), "VillageStar");
            VillageLook.SaveVillageMesh(VillageMeshKit.Cylinder("VillageCyl8", 0.5f, 1f, 8), "VillageCyl8");
            VillageLook.SaveVillageMesh(VillageMeshKit.Cylinder("VillageCyl12", 0.5f, 1f, 12), "VillageCyl12");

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
            SavePrefab(BuildShrub(), "Assets/Prefabs/Village/VillageShrub.prefab");
            SavePrefab(BuildFence(), "Assets/Prefabs/Village/VillageFence.prefab");
            SavePrefab(BuildStreetLamp(), "Assets/Prefabs/Village/VillageStreetLamp.prefab");
            AssetDatabase.SaveAssets();
        }

        static GameObject BuildDavidDori()
        {
            var root = new GameObject("BrooksDavidDori");
            var b = new VillageMeshBaker();

            b.Box(P.Stone, new Vector3(0f, 0.010f, 0f), new Vector3(0.208f, 0.020f, 0.158f));
            b.Box(P.Mortar, new Vector3(0f, 0.021f, 0f), new Vector3(0.200f, 0.004f, 0.150f));
            StoneWalls(b, 0.186f, 0.136f, 0.022f, 0.058f);
            CornerQuoins(b, 0.186f, 0.136f, 0.022f, 0.058f);
            b.Box(P.Timber, new Vector3(0f, 0.110f, 0f), new Vector3(0.176f, 0.058f, 0.126f));
            TimberFrame(b, 0.176f, 0.126f, 0.058f, 0.081f);
            Siding(b, P.Timber, 0.176f, 0.126f, 0.081f, 0.058f, false);

            b.Gable(P.Shingle, 0.206f, 0.156f, 0.139f, 0.074f, 0.014f);
            b.GableWall(P.Timber, 0.176f, 0.139f, 0.070f, -0.063f, true);
            b.GableWall(P.Timber, 0.176f, 0.139f, 0.070f, 0.063f, false);
            b.Box(P.DarkTimber, new Vector3(0f, 0.136f, -0.080f), new Vector3(0.208f, 0.006f, 0.008f));
            b.Box(P.DarkTimber, new Vector3(0f, 0.136f, 0.080f), new Vector3(0.208f, 0.006f, 0.008f));
            BargeBoards(b, P.DarkTimber, 0.206f, 0.156f, 0.139f, 0.074f, 0.014f);
            b.GableSnow(P.Snow, 0.188f, 0.136f, 0.142f, 0.066f, 0.008f);
            b.Box(P.Snow, new Vector3(0f, 0.210f, 0f), new Vector3(0.014f, 0.004f, 0.128f));
            b.Box(P.DarkTimber, new Vector3(0f, 0.214f, 0f), new Vector3(0.010f, 0.008f, 0.150f));
            b.Box(P.Timber, new Vector3(0f, 0.168f, -0.078f), new Vector3(0.046f, 0.028f, 0.036f));
            b.Gable(P.Shingle, 0.052f, 0.040f, 0.182f, 0.022f, 0.006f);
            b.GableWall(P.Timber, 0.046f, 0.182f, 0.020f, -0.096f, true);
            Window(b, new Vector3(0f, 0.168f, -0.096f), 0.018f, 0.016f, P.WarmWindow, P.Timber, 0f);

            Chimney(b, new Vector3(0.058f, 0.139f, 0.018f), 0.078f, P.Stone);
            Door(b, new Vector3(0f, 0.022f, -0.070f), 0.028f, 0.046f, P.DarkTimber);
            Window(b, new Vector3(-0.054f, 0.050f, -0.070f), 0.026f, 0.024f, P.WarmWindow, P.Timber, 0f);
            Window(b, new Vector3(0.054f, 0.050f, -0.070f), 0.026f, 0.024f, P.WarmWindow, P.Timber, 0f);
            Window(b, new Vector3(-0.048f, 0.112f, -0.065f), 0.022f, 0.020f, P.WarmWindow, P.DarkTimber, 0f);
            Window(b, new Vector3(0.048f, 0.112f, -0.065f), 0.022f, 0.020f, P.WarmWindow, P.DarkTimber, 0f);
            Window(b, new Vector3(-0.094f, 0.052f, 0.000f), 0.020f, 0.022f, P.WarmWindow, P.Timber, 90f);
            Window(b, new Vector3(0.094f, 0.112f, 0.010f), 0.018f, 0.018f, P.WarmWindow, P.DarkTimber, -90f);
            Shutters(b, new Vector3(-0.054f, 0.050f, -0.072f), 0.026f, 0.024f, P.DarkTimber);
            Shutters(b, new Vector3(0.054f, 0.050f, -0.072f), 0.026f, 0.024f, P.DarkTimber);

            Porch(b, 0.128f, 0.046f, 0.022f, P.Timber, P.Stone, true);
            b.Steps(P.Stone, new Vector3(0f, 0.000f, -0.118f), 0.046f, 3, 0.007f, 0.012f, Vector3.back);
            Wreath(b, new Vector3(0f, 0.056f, -0.076f), 0.013f);
            Garland(b, new Vector3(0f, 0.086f, -0.072f), 0.146f, P.Garland);
            Lantern(b, new Vector3(-0.048f, 0.048f, -0.078f));
            Lantern(b, new Vector3(0.048f, 0.048f, -0.078f));
            Woodpile(b, new Vector3(0.112f, 0.022f, 0.018f));
            b.Box(P.Snow, new Vector3(-0.070f, 0.026f, -0.086f), new Vector3(0.040f, 0.008f, 0.018f));
            DressDavidDori(b);

            b.Apply(root, "DavidDori");
            return root;
        }

        static GameObject BuildRobert()
        {
            var root = new GameObject("BrooksRobert");
            var b = new VillageMeshBaker();

            b.Box(P.Steel, new Vector3(0f, 0.007f, 0f), new Vector3(0.226f, 0.014f, 0.148f));
            b.Box(P.WhiteTrim, new Vector3(0f, 0.050f, 0.006f), new Vector3(0.198f, 0.072f, 0.118f));
            b.Box(P.Slate, new Vector3(0.004f, 0.050f, -0.048f), new Vector3(0.160f, 0.052f, 0.008f));
            b.Box(P.GlassPane, new Vector3(0.004f, 0.050f, -0.055f), new Vector3(0.168f, 0.058f, 0.006f));
            b.Box(P.GlassPane, new Vector3(0.100f, 0.050f, 0.006f), new Vector3(0.006f, 0.058f, 0.096f));
            Mullions(b, new Vector3(0.004f, 0.050f, -0.059f), 0.168f, 0.058f, 5, 3, P.Steel);
            Mullions(b, new Vector3(0.104f, 0.050f, 0.006f), 0.096f, 0.058f, 3, 3, P.Steel, 90f);

            b.Box(P.Steel, new Vector3(0.012f, 0.104f, 0.010f), new Vector3(0.158f, 0.044f, 0.100f));
            b.Box(P.CoolWindow, new Vector3(0.012f, 0.104f, -0.042f), new Vector3(0.132f, 0.032f, 0.005f));
            Mullions(b, new Vector3(0.012f, 0.104f, -0.045f), 0.132f, 0.032f, 4, 2, P.Chrome);
            b.Box(P.Steel, new Vector3(0f, 0.090f, 0f), new Vector3(0.226f, 0.010f, 0.148f));
            b.Box(P.WhiteTrim, new Vector3(0.012f, 0.130f, 0.010f), new Vector3(0.168f, 0.010f, 0.110f));
            b.Box(P.Snow, new Vector3(0.012f, 0.137f, 0.010f), new Vector3(0.090f, 0.004f, 0.058f));

            Door(b, new Vector3(-0.062f, 0.014f, -0.061f), 0.024f, 0.046f, P.Steel);
            b.Box(P.CoolWindow, new Vector3(0f, 0.082f, -0.062f), new Vector3(0.186f, 0.005f, 0.004f));
            b.Box(P.Chrome, new Vector3(-0.092f, 0.022f, -0.082f), new Vector3(0.030f, 0.016f, 0.020f));
            b.Box(P.Chrome, new Vector3(0.092f, 0.022f, -0.082f), new Vector3(0.030f, 0.016f, 0.020f));
            b.Sphere(P.Shrub, new Vector3(-0.092f, 0.034f, -0.082f), 0.010f);
            b.Sphere(P.Shrub, new Vector3(0.092f, 0.034f, -0.082f), 0.010f);

            b.Cylinder(P.Coin, new Vector3(0.078f, 0.016f, -0.094f), 0.009f, 0.003f, 12);
            b.Box(P.Coin, new Vector3(0.078f, 0.018f, -0.094f), new Vector3(0.006f, 0.002f, 0.010f));

            b.Box(P.Steel, new Vector3(0.132f, 0.056f, 0.012f), new Vector3(0.072f, 0.005f, 0.102f));
            b.Cylinder(P.Steel, new Vector3(0.158f, 0.014f, -0.028f), 0.004f, 0.042f, 8);
            b.Cylinder(P.Steel, new Vector3(0.158f, 0.014f, 0.050f), 0.004f, 0.042f, 8);
            b.Box(P.Driveway, new Vector3(0.128f, 0.004f, -0.070f), new Vector3(0.070f, 0.006f, 0.078f));
            b.Box(P.Chrome, new Vector3(0.150f, 0.028f, -0.092f), new Vector3(0.010f, 0.036f, 0.010f));
            b.Box(P.CoolWindow, new Vector3(0.150f, 0.044f, -0.092f), new Vector3(0.008f, 0.006f, 0.008f));
            b.CylinderBetween(P.DarkTimber, new Vector3(0.150f, 0.030f, -0.092f), new Vector3(0.132f, 0.016f, -0.078f), 0.002f, 0.002f, 6);

            Lantern(b, new Vector3(-0.078f, 0.062f, -0.064f));
            Lantern(b, new Vector3(0.070f, 0.062f, -0.064f));
            b.Box(P.CoolWindow, new Vector3(-0.100f, 0.050f, -0.020f), new Vector3(0.004f, 0.010f, 0.018f));
            b.Box(P.CoolWindow, new Vector3(-0.100f, 0.050f, 0.028f), new Vector3(0.004f, 0.010f, 0.018f));
            DressRobert(b);

            b.Apply(root, "Robert");
            return root;
        }

        static GameObject BuildSharon()
        {
            return SharonPavilionBuilder.BuildResidence(SharonPavilionBuilder.CreateMaterials());
        }

        static GameObject BuildHarvey(bool alan)
        {
            var root = new GameObject(alan ? "HarveyAlan" : "HarveyJohn");
            var b = new VillageMeshBaker();
            float w = alan ? 0.168f : 0.192f;
            float d = alan ? 0.128f : 0.140f;
            float wallH = alan ? 0.086f : 0.078f;
            float rise = alan ? 0.068f : 0.050f;
            float wallTop = 0.014f + wallH;

            b.Box(P.Stone, new Vector3(0f, 0.008f, 0f), new Vector3(w + 0.022f, 0.016f, d + 0.022f));
            b.Box(P.Cedar, new Vector3(0f, 0.014f + wallH * 0.5f, 0f), new Vector3(w, wallH, d));
            Siding(b, P.Cedar, w, d, 0.014f, wallH, alan);

            if (!alan)
            {
                b.Box(P.Cedar, new Vector3(0.102f, 0.050f, 0.022f), new Vector3(0.078f, 0.072f, 0.078f));
                Siding(b, P.Cedar, 0.078f, 0.078f, 0.014f, 0.072f, false, new Vector3(0.102f, 0f, 0.022f));
                b.Box(P.Cedar, new Vector3(0f, 0.128f, -0.028f), new Vector3(0.050f, 0.030f, 0.040f));
                b.Gable(P.Shingle, 0.056f, 0.046f, 0.143f, 0.026f, 0.006f);
                b.GableWall(P.Cedar, 0.050f, 0.143f, 0.024f, -0.050f, true);
                Window(b, new Vector3(0f, 0.128f, -0.050f), 0.018f, 0.016f, P.HarveyWindow, P.WhiteTrim, 0f);
                b.Gable(P.Shingle, 0.086f, 0.086f, 0.086f, 0.032f, 0.008f);
                b.GableWall(P.Cedar, 0.078f, 0.086f, 0.030f, -0.017f, true);
            }

            b.Gable(P.Shingle, w + 0.024f, d + 0.024f, wallTop, rise, 0.012f);
            b.GableWall(P.Cedar, w, wallTop, rise - 0.004f, -d * 0.5f, true);
            b.GableWall(P.Cedar, w, wallTop, rise - 0.004f, d * 0.5f, false);
            b.Box(P.DarkTimber, new Vector3(0f, wallTop - 0.002f, -d * 0.5f - 0.012f), new Vector3(w + 0.026f, 0.006f, 0.008f));
            b.Box(P.DarkTimber, new Vector3(0f, wallTop - 0.002f, d * 0.5f + 0.012f), new Vector3(w + 0.026f, 0.006f, 0.008f));
            BargeBoards(b, P.DarkTimber, w + 0.024f, d + 0.024f, wallTop, rise, 0.012f);
            b.GableSnow(P.Snow, w + 0.006f, d + 0.004f, wallTop + 0.002f, rise * 0.92f, 0.006f);
            b.Box(P.Snow, new Vector3(0f, wallTop + rise * 0.92f + 0.004f, 0f), new Vector3(0.012f, 0.0035f, d * 0.78f));
            b.Box(P.Snow, new Vector3(0f, wallTop + 0.005f, -d * 0.5f - 0.014f), new Vector3(w * 0.88f, 0.0028f, 0.008f));
            Chimney(b, new Vector3(alan ? -0.050f : 0.056f, wallTop, 0.018f), 0.056f, P.Stone);

            float doorX = alan ? -0.022f : 0.022f;
            Door(b, new Vector3(doorX, 0.014f, -d * 0.5f - 0.002f), 0.026f, 0.046f, P.DarkTimber);
            Window(b, new Vector3(alan ? 0.042f : -0.046f, 0.056f, -d * 0.5f - 0.002f), 0.026f, 0.024f, P.HarveyWindow, P.WhiteTrim, 0f);
            Window(b, new Vector3(alan ? -0.050f : 0.050f, alan ? 0.056f : 0.050f, -d * 0.5f - 0.002f), 0.022f, 0.020f, P.HarveyWindow, P.WhiteTrim, 0f);
            if (alan)
            {
                Window(b, new Vector3(0.086f, 0.056f, 0f), 0.020f, 0.022f, P.HarveyWindow, P.WhiteTrim, -90f);
                Window(b, new Vector3(-0.086f, 0.056f, 0.010f), 0.018f, 0.020f, P.HarveyWindow, P.WhiteTrim, 90f);
            }
            else
            {
                Window(b, new Vector3(0.102f, 0.050f, -0.018f), 0.020f, 0.020f, P.HarveyWindow, P.WhiteTrim, -90f);
                Window(b, new Vector3(-0.098f, 0.052f, 0.000f), 0.020f, 0.022f, P.HarveyWindow, P.WhiteTrim, 90f);
            }

            Shutters(b, new Vector3(alan ? 0.042f : -0.046f, 0.056f, -d * 0.5f - 0.004f), 0.026f, 0.024f, P.BurntOrange);
            Shutters(b, new Vector3(alan ? -0.050f : 0.050f, alan ? 0.056f : 0.050f, -d * 0.5f - 0.004f), 0.022f, 0.020f, P.BurntOrange);

            Porch(b, w * 0.72f, alan ? 0.038f : 0.034f, 0.014f, P.Cedar, P.BurntOrange, alan);
            if (!alan)
                b.Railing(P.WhiteTrim, new Vector3(-w * 0.28f, 0.014f, -d * 0.5f - 0.046f), new Vector3(w * 0.28f, 0.014f, -d * 0.5f - 0.046f), 0.020f, 0.024f);

            b.Box(P.BurntOrange, new Vector3(doorX, 0.040f, -d * 0.5f - 0.006f), new Vector3(0.036f, 0.050f, 0.003f));
            HornWreath(b, new Vector3(doorX, 0.056f, -d * 0.5f - 0.010f));
            b.Star(P.UtGold, new Vector3(0f, wallTop + rise * 0.72f, -d * 0.5f - 0.012f), 0.016f, 0.007f, 0.004f);
            Garland(b, new Vector3(0f, 0.090f, -d * 0.5f - 0.006f), w * 0.82f, P.BurntOrange);
            b.Box(P.WhiteTrim, new Vector3(0f, 0.040f, -d * 0.5f - 0.004f), new Vector3(w * 0.90f, 0.006f, 0.003f));
            b.Box(P.BurntOrange, new Vector3(0f, wallTop - 0.002f, -d * 0.5f - 0.010f), new Vector3(w + 0.018f, 0.008f, 0.006f));
            b.Box(P.UtGold, new Vector3(0f, wallTop - 0.010f, -d * 0.5f - 0.010f), new Vector3(w + 0.018f, 0.003f, 0.005f));
            Lantern(b, new Vector3(doorX - 0.028f, 0.046f, -d * 0.5f - 0.012f));
            b.Sphere(P.Shrub, new Vector3(-w * 0.55f, 0.022f, -d * 0.55f), 0.016f);
            b.Sphere(P.Shrub, new Vector3(w * 0.55f, 0.020f, -d * 0.52f), 0.014f);
            b.Box(P.Snow, new Vector3(0.040f, 0.020f, -d * 0.62f), new Vector3(0.036f, 0.008f, 0.016f));
            DressHarvey(b, alan, w, d);

            b.Apply(root, alan ? "HarveyAlan" : "HarveyJohn");
            return root;
        }

        static GameObject BuildMaguire()
        {
            var root = new GameObject("MaguireRanch");
            var b = new VillageMeshBaker();

            b.Box(P.Stone, new Vector3(0f, 0.009f, 0f), new Vector3(0.286f, 0.018f, 0.148f));
            b.Box(P.Timber, new Vector3(0f, 0.056f, 0f), new Vector3(0.262f, 0.076f, 0.122f));
            b.Box(P.Stone, new Vector3(0f, 0.034f, 0f), new Vector3(0.266f, 0.034f, 0.126f));
            Siding(b, P.Timber, 0.262f, 0.122f, 0.050f, 0.044f, false);
            CornerQuoins(b, 0.266f, 0.126f, 0.018f, 0.034f);

            b.Shed(P.RoofMetal, 0.286f, 0.156f, 0.094f, 0.030f, 0.014f);
            b.Shed(P.DarkTimber, 0.278f, 0.148f, 0.086f, 0.028f, 0.010f);
            b.Box(P.DarkTimber, new Vector3(0f, 0.090f, -0.082f), new Vector3(0.292f, 0.010f, 0.010f));
            b.Box(P.DarkTimber, new Vector3(0f, 0.122f, 0.082f), new Vector3(0.292f, 0.010f, 0.010f));
            b.Box(P.DarkTimber, new Vector3(-0.150f, 0.106f, 0.000f), new Vector3(0.010f, 0.028f, 0.168f));
            b.Box(P.DarkTimber, new Vector3(0.150f, 0.106f, 0.000f), new Vector3(0.010f, 0.028f, 0.168f));
            b.Box(P.Timber, new Vector3(-0.131f, 0.108f, 0.000f), new Vector3(0.006f, 0.026f, 0.122f));
            b.Box(P.Timber, new Vector3(0.131f, 0.108f, 0.000f), new Vector3(0.006f, 0.026f, 0.122f));
            b.Shed(P.Snow, 0.248f, 0.122f, 0.100f, 0.022f, 0.004f);
            Chimney(b, new Vector3(-0.092f, 0.094f, 0.012f), 0.062f, P.Stone);

            Door(b, new Vector3(-0.040f, 0.018f, -0.063f), 0.028f, 0.046f, P.DarkTimber);
            Window(b, new Vector3(0.042f, 0.054f, -0.063f), 0.028f, 0.024f, P.RanchWindow, P.Bronze, 0f);
            Window(b, new Vector3(0.092f, 0.054f, -0.063f), 0.024f, 0.022f, P.RanchWindow, P.Bronze, 0f);
            Window(b, new Vector3(-0.092f, 0.054f, -0.063f), 0.024f, 0.022f, P.RanchWindow, P.Bronze, 0f);
            Window(b, new Vector3(0.132f, 0.054f, 0.000f), 0.020f, 0.022f, P.RanchWindow, P.Bronze, -90f);
            Shutters(b, new Vector3(0.042f, 0.054f, -0.065f), 0.028f, 0.024f, P.DarkTimber);

            Porch(b, 0.246f, 0.044f, 0.018f, P.Timber, P.Timber, true);
            b.Railing(P.DarkTimber, new Vector3(-0.110f, 0.018f, -0.108f), new Vector3(-0.028f, 0.018f, -0.108f), 0.022f, 0.024f);
            b.Railing(P.DarkTimber, new Vector3(0.028f, 0.018f, -0.108f), new Vector3(0.110f, 0.018f, -0.108f), 0.022f, 0.024f);
            b.Steps(P.Stone, new Vector3(-0.040f, 0.000f, -0.112f), 0.040f, 2, 0.008f, 0.012f, Vector3.back);

            b.Star(P.Bronze, new Vector3(0.000f, 0.080f, -0.066f), 0.014f, 0.006f, 0.004f);
            b.Box(P.DarkTimber, new Vector3(0.124f, 0.032f, -0.096f), new Vector3(0.062f, 0.006f, 0.006f));
            b.Cylinder(P.DarkTimber, new Vector3(0.096f, 0.018f, -0.096f), 0.004f, 0.028f, 8);
            b.Cylinder(P.DarkTimber, new Vector3(0.152f, 0.018f, -0.096f), 0.004f, 0.028f, 8);
            b.Torus(P.DarkTimber, new Vector3(-0.142f, 0.032f, -0.042f), 0.018f, 0.0035f, Vector3.right);
            b.Cylinder(P.DarkTimber, new Vector3(-0.142f, 0.032f, -0.042f), 0.003f, 0.004f, 8);

            b.Box(P.Stone, new Vector3(0.152f, 0.012f, 0.062f), new Vector3(0.028f, 0.016f, 0.028f));
            b.Box(P.CrossGlow, new Vector3(0.152f, 0.058f, 0.062f), new Vector3(0.007f, 0.072f, 0.007f));
            b.Box(P.CrossGlow, new Vector3(0.152f, 0.074f, 0.062f), new Vector3(0.034f, 0.007f, 0.007f));
            Lantern(b, new Vector3(-0.070f, 0.050f, -0.070f));
            Lantern(b, new Vector3(0.010f, 0.050f, -0.070f));
            Garland(b, new Vector3(0f, 0.086f, -0.066f), 0.200f, P.Garland);
            b.Sphere(P.Shrub, new Vector3(-0.150f, 0.022f, 0.050f), 0.016f);
            Woodpile(b, new Vector3(0.150f, 0.018f, -0.020f));
            DressMaguire(b);

            b.Apply(root, "Maguire");
            return root;
        }

        static GameObject BuildCommunalTree()
        {
            var root = new GameObject("CommunalChristmasTree");
            var b = new VillageMeshBaker();
            b.Cylinder(P.Bark, new Vector3(0f, 0f, 0f), 0.016f, 0.080f, 10);
            for (int i = 0; i < 6; i++)
            {
                float y = 0.050f + i * 0.062f;
                float s = 0.168f - i * 0.022f;
                b.Cone(P.Evergreen, new Vector3(0f, y, 0f), s, 0.118f, 12);
                b.Cone(P.Snow, new Vector3(0f, y + 0.078f, 0f), s * 0.70f, 0.036f, 10);
            }

            b.Star(P.OrnamentGold, new Vector3(0f, 0.455f, 0f), 0.028f, 0.012f, 0.006f);
            for (int i = 0; i < 18; i++)
            {
                float a = i / 18f * Mathf.PI * 2f;
                float y = 0.090f + (i % 6) * 0.050f;
                float r = 0.092f - (i % 6) * 0.011f;
                Material mat = i % 3 == 0 ? P.OrnamentGold : (i % 3 == 1 ? P.OrnamentRed : P.Lantern);
                b.Sphere(mat, new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r), 0.008f, 7, 5);
            }

            b.Torus(P.Garland, new Vector3(0f, 0.120f, 0f), 0.078f, 0.006f, Vector3.up);
            b.Torus(P.Garland, new Vector3(0f, 0.210f, 0f), 0.058f, 0.005f, Vector3.up);
            b.Apply(root, "CommunalTree");
            return root;
        }

        static GameObject BuildPalm()
        {
            return SharonPavilionBuilder.BuildPalm(SharonPavilionBuilder.CreateMaterials());
        }

        static GameObject BuildEv()
        {
            var root = new GameObject("ElectricSedan");
            var b = new VillageMeshBaker();
            b.Box(P.CarBody, new Vector3(0f, 0.016f, 0f), new Vector3(0.074f, 0.016f, 0.034f));
            b.Box(P.CarBody, new Vector3(0.028f, 0.014f, 0f), new Vector3(0.018f, 0.010f, 0.030f));
            b.Box(P.CarBody, new Vector3(-0.030f, 0.015f, 0f), new Vector3(0.014f, 0.012f, 0.030f));
            b.Box(P.GlassPane, new Vector3(-0.002f, 0.028f, 0f), new Vector3(0.040f, 0.014f, 0.028f));
            b.Box(P.Steel, new Vector3(-0.002f, 0.036f, 0f), new Vector3(0.036f, 0.004f, 0.026f));
            b.Box(P.Chrome, new Vector3(0.036f, 0.014f, 0f), new Vector3(0.006f, 0.006f, 0.028f));
            b.Box(P.CoolWindow, new Vector3(0.036f, 0.016f, 0.010f), new Vector3(0.004f, 0.004f, 0.006f));
            b.Box(P.CoolWindow, new Vector3(0.036f, 0.016f, -0.010f), new Vector3(0.004f, 0.004f, 0.006f));
            b.Box(P.CoolWindow, new Vector3(0f, 0.012f, 0.017f), new Vector3(0.052f, 0.003f, 0.002f));
            Wheel(b, new Vector3(0.022f, 0.008f, 0.017f));
            Wheel(b, new Vector3(0.022f, 0.008f, -0.017f));
            Wheel(b, new Vector3(-0.022f, 0.008f, 0.017f));
            Wheel(b, new Vector3(-0.022f, 0.008f, -0.017f));
            b.Apply(root, "Sedan");
            return root;
        }

        static GameObject BuildTruck()
        {
            var root = new GameObject("PickupTruck");
            var b = new VillageMeshBaker();
            b.Box(P.TruckBody, new Vector3(-0.014f, 0.020f, 0f), new Vector3(0.034f, 0.018f, 0.034f));
            b.Box(P.TruckBody, new Vector3(-0.014f, 0.032f, 0f), new Vector3(0.030f, 0.016f, 0.032f));
            b.Box(P.GlassPane, new Vector3(-0.014f, 0.034f, 0f), new Vector3(0.022f, 0.012f, 0.028f));
            b.Box(P.TruckBody, new Vector3(0.024f, 0.016f, 0f), new Vector3(0.038f, 0.012f, 0.034f));
            b.Box(P.DarkTimber, new Vector3(0.024f, 0.024f, 0.016f), new Vector3(0.036f, 0.010f, 0.003f));
            b.Box(P.DarkTimber, new Vector3(0.024f, 0.024f, -0.016f), new Vector3(0.036f, 0.010f, 0.003f));
            b.Box(P.DarkTimber, new Vector3(0.042f, 0.024f, 0f), new Vector3(0.003f, 0.010f, 0.032f));
            b.Box(P.Chrome, new Vector3(-0.032f, 0.014f, 0f), new Vector3(0.006f, 0.006f, 0.032f));
            b.Box(P.RanchWindow, new Vector3(-0.032f, 0.018f, 0.010f), new Vector3(0.003f, 0.004f, 0.006f));
            b.Box(P.RanchWindow, new Vector3(-0.032f, 0.018f, -0.010f), new Vector3(0.003f, 0.004f, 0.006f));
            b.Torus(P.Wreath, new Vector3(-0.033f, 0.020f, 0f), 0.007f, 0.002f, Vector3.right);
            Wheel(b, new Vector3(0.022f, 0.009f, 0.018f));
            Wheel(b, new Vector3(0.022f, 0.009f, -0.018f));
            Wheel(b, new Vector3(-0.020f, 0.009f, 0.018f));
            Wheel(b, new Vector3(-0.020f, 0.009f, -0.018f));
            b.Apply(root, "Truck");
            return root;
        }

        static GameObject BuildTravelStop()
        {
            var root = new GameObject("TravelStop");
            var b = new VillageMeshBaker();
            b.Box(P.Path, new Vector3(0f, 0.004f, 0f), new Vector3(0.124f, 0.008f, 0.084f));
            b.Box(P.Cream, new Vector3(-0.018f, 0.028f, 0.018f), new Vector3(0.070f, 0.040f, 0.036f));
            b.Box(P.TexasRed, new Vector3(-0.018f, 0.050f, 0.018f), new Vector3(0.074f, 0.006f, 0.040f));
            b.Box(P.WarmWindow, new Vector3(-0.018f, 0.030f, -0.001f), new Vector3(0.028f, 0.018f, 0.004f));
            b.Box(P.DarkTimber, new Vector3(-0.040f, 0.022f, -0.001f), new Vector3(0.012f, 0.024f, 0.004f));
            b.Box(P.WhiteTrim, new Vector3(0.010f, 0.056f, -0.004f), new Vector3(0.104f, 0.006f, 0.062f));
            b.Box(P.TexasRed, new Vector3(0.010f, 0.060f, -0.004f), new Vector3(0.108f, 0.004f, 0.066f));
            Post(b, new Vector3(-0.036f, 0.008f, -0.026f), 0.048f, P.Steel);
            Post(b, new Vector3(0.048f, 0.008f, -0.026f), 0.048f, P.Steel);
            Post(b, new Vector3(-0.036f, 0.008f, 0.018f), 0.048f, P.Steel);
            Post(b, new Vector3(0.048f, 0.008f, 0.018f), 0.048f, P.Steel);
            b.Box(P.TexasRed, new Vector3(-0.012f, 0.024f, -0.010f), new Vector3(0.012f, 0.028f, 0.010f));
            b.Box(P.TexasRed, new Vector3(0.024f, 0.024f, -0.010f), new Vector3(0.012f, 0.028f, 0.010f));
            b.Box(P.WarmWindow, new Vector3(0.010f, 0.052f, -0.034f), new Vector3(0.092f, 0.003f, 0.003f));

            Vector3 beaver = new Vector3(0.058f, 0f, -0.032f);
            b.Sphere(P.Beaver, beaver + new Vector3(0f, 0.028f, 0f), 0.014f, 8, 6);
            b.Sphere(P.Beaver, beaver + new Vector3(0f, 0.048f, 0f), 0.011f, 8, 6);
            b.Sphere(P.Beaver, beaver + new Vector3(-0.008f, 0.056f, 0f), 0.005f);
            b.Sphere(P.Beaver, beaver + new Vector3(0.008f, 0.056f, 0f), 0.005f);
            b.Box(P.WhiteTrim, beaver + new Vector3(0f, 0.044f, 0.010f), new Vector3(0.008f, 0.006f, 0.004f));
            b.Box(P.BeaverCap, beaver + new Vector3(0f, 0.058f, 0f), new Vector3(0.022f, 0.008f, 0.020f));
            b.Box(P.OrnamentRed, beaver + new Vector3(0f, 0.038f, 0f), new Vector3(0.024f, 0.006f, 0.018f));
            b.CylinderBetween(P.Beaver, beaver + new Vector3(0.010f, 0.022f, -0.008f), beaver + new Vector3(0.022f, 0.016f, -0.016f), 0.004f, 0.007f, 6);
            b.Sphere(P.OrnamentGold, beaver + new Vector3(0.012f, 0.030f, 0.008f), 0.003f);
            b.Apply(root, "TravelStop");
            return root;
        }

        static GameObject BuildBrooksCrest()
        {
            var root = new GameObject("BrooksCrest");
            var b = new VillageMeshBaker();
            b.Box(P.Stone, new Vector3(-0.052f, 0.042f, 0f), new Vector3(0.030f, 0.084f, 0.030f));
            b.Box(P.Stone, new Vector3(0.052f, 0.042f, 0f), new Vector3(0.030f, 0.084f, 0.030f));
            CornerQuoins(b, 0.030f, 0.030f, 0.000f, 0.084f, new Vector3(-0.052f, 0f, 0f));
            CornerQuoins(b, 0.030f, 0.030f, 0.000f, 0.084f, new Vector3(0.052f, 0f, 0f));
            b.Box(P.Stone, new Vector3(0f, 0.090f, 0f), new Vector3(0.136f, 0.018f, 0.032f));
            b.Box(P.Snow, new Vector3(0f, 0.102f, 0f), new Vector3(0.140f, 0.006f, 0.034f));
            b.Star(P.OrnamentGold, new Vector3(0f, 0.112f, -0.012f), 0.012f, 0.005f, 0.004f);
            Lantern(b, new Vector3(-0.052f, 0.078f, -0.018f));
            Lantern(b, new Vector3(0.052f, 0.078f, -0.018f));
            b.Apply(root, "Crest");

            var plaque = new GameObject("BROOKS Plaque");
            plaque.transform.SetParent(root.transform, false);
            plaque.transform.localPosition = new Vector3(0f, 0.056f, -0.018f);
            plaque.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            plaque.transform.localScale = new Vector3(0.092f, 0.028f, 1f);
            plaque.AddComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Meshes/Village/VillageQuad.asset");
            plaque.AddComponent<MeshRenderer>().sharedMaterial = P.SignBrooks;
            var plaqueBack = new GameObject("BROOKS Plaque Back");
            plaqueBack.transform.SetParent(root.transform, false);
            plaqueBack.transform.localPosition = new Vector3(0f, 0.056f, 0.018f);
            plaqueBack.transform.localRotation = Quaternion.identity;
            plaqueBack.transform.localScale = new Vector3(0.092f, 0.028f, 1f);
            plaqueBack.AddComponent<MeshFilter>().sharedMesh = VillageLook.SignQuad(false);
            plaqueBack.AddComponent<MeshRenderer>().sharedMaterial = P.SignBrooks;
            return root;
        }

        static GameObject BuildSign(string name, Material sign, Material postMat)
        {
            var root = new GameObject(name);
            var b = new VillageMeshBaker();
            Post(b, new Vector3(-0.032f, 0f, 0f), 0.054f, postMat);
            Post(b, new Vector3(0.032f, 0f, 0f), 0.054f, postMat);
            b.Box(P.Snow, new Vector3(0f, 0.056f, 0f), new Vector3(0.078f, 0.004f, 0.008f));
            b.Apply(root, name.Replace(" ", ""));
            var board = new GameObject("Board");
            board.transform.SetParent(root.transform, false);
            board.transform.localPosition = new Vector3(0f, 0.056f, -0.005f);
            board.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            board.transform.localScale = new Vector3(0.082f, 0.024f, 1f);
            board.AddComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Meshes/Village/VillageQuad.asset");
            board.AddComponent<MeshRenderer>().sharedMaterial = sign;
            var back = new GameObject("Board Back");
            back.transform.SetParent(root.transform, false);
            back.transform.localPosition = new Vector3(0f, 0.056f, 0.005f);
            back.transform.localRotation = Quaternion.identity;
            back.transform.localScale = new Vector3(0.082f, 0.024f, 1f);
            back.AddComponent<MeshFilter>().sharedMesh = VillageLook.SignQuad(false);
            back.AddComponent<MeshRenderer>().sharedMaterial = sign;
            return root;
        }

        static GameObject BuildNativity()
        {
            var root = new GameObject("RanchNativity");
            var b = new VillageMeshBaker();
            b.Box(P.Timber, new Vector3(0f, 0.005f, 0f), new Vector3(0.078f, 0.010f, 0.056f));
            b.Box(P.Timber, new Vector3(0f, 0.030f, 0.024f), new Vector3(0.078f, 0.042f, 0.006f));
            b.Box(P.Timber, new Vector3(-0.036f, 0.028f, 0.004f), new Vector3(0.006f, 0.040f, 0.046f));
            b.Box(P.Timber, new Vector3(0.036f, 0.028f, 0.004f), new Vector3(0.006f, 0.040f, 0.046f));
            Post(b, new Vector3(-0.034f, 0.010f, -0.022f), 0.040f, P.DarkTimber);
            Post(b, new Vector3(0.034f, 0.010f, -0.022f), 0.040f, P.DarkTimber);
            b.Gable(P.Shingle, 0.086f, 0.062f, 0.050f, 0.020f, 0.006f);
            b.Box(P.Snow, new Vector3(0f, 0.066f, 0f), new Vector3(0.050f, 0.004f, 0.030f));

            b.Cylinder(P.Cream, new Vector3(-0.016f, 0.010f, 0.002f), 0.005f, 0.022f, 8);
            b.Sphere(P.Cream, new Vector3(-0.016f, 0.036f, 0.002f), 0.006f);
            b.Cylinder(P.Leather, new Vector3(0.016f, 0.010f, 0.002f), 0.005f, 0.022f, 8);
            b.Sphere(P.Leather, new Vector3(0.016f, 0.036f, 0.002f), 0.006f);
            b.Box(P.DarkTimber, new Vector3(0f, 0.014f, -0.008f), new Vector3(0.020f, 0.008f, 0.012f));
            b.Sphere(P.WarmWindow, new Vector3(0f, 0.020f, -0.008f), 0.005f);
            b.Sphere(P.Cream, new Vector3(-0.026f, 0.016f, -0.016f), 0.006f);
            b.Sphere(P.Cream, new Vector3(0.026f, 0.016f, -0.016f), 0.006f);
            b.Sphere(P.Lantern, new Vector3(0f, 0.058f, 0.000f), 0.004f);
            b.Apply(root, "Nativity");
            return root;
        }

        static GameObject BuildCowboyTree()
        {
            var root = new GameObject("CowboyChristmasTree");
            var b = new VillageMeshBaker();
            b.Cylinder(P.Bark, new Vector3(0f, 0f, 0f), 0.010f, 0.050f, 8);
            for (int i = 0; i < 4; i++)
            {
                b.Cone(P.Evergreen, new Vector3(0f, 0.028f + i * 0.046f, 0f), 0.072f - i * 0.012f, 0.070f, 9);
                b.Cone(P.Snow, new Vector3(0f, 0.078f + i * 0.046f, 0f), 0.046f - i * 0.008f, 0.022f, 8);
            }

            b.Star(P.Bronze, new Vector3(0f, 0.236f, 0f), 0.016f, 0.007f, 0.004f);
            b.Sphere(P.TexasRed, new Vector3(0.030f, 0.080f, 0.018f), 0.007f);
            b.Sphere(P.OrnamentGold, new Vector3(-0.026f, 0.112f, -0.014f), 0.006f);
            b.Box(P.Leather, new Vector3(0.018f, 0.070f, -0.022f), new Vector3(0.010f, 0.012f, 0.006f));
            b.Torus(P.Bronze, new Vector3(-0.016f, 0.096f, 0.020f), 0.008f, 0.002f, Vector3.up);
            CowboyHat(b, new Vector3(0.022f, 0.128f, 0.016f), 0.85f);
            b.Box(P.Leather, new Vector3(-0.020f, 0.078f, -0.018f), new Vector3(0.008f, 0.014f, 0.005f));
            b.Box(P.Leather, new Vector3(-0.012f, 0.078f, -0.018f), new Vector3(0.008f, 0.014f, 0.005f));
            b.Apply(root, "CowboyTree");
            return root;
        }

        static GameObject BuildTropicalTree()
        {
            return SharonPavilionBuilder.BuildTropicalTree(SharonPavilionBuilder.CreateMaterials());
        }

        static GameObject BuildShrub()
        {
            var root = new GameObject("VillageShrub");
            var b = new VillageMeshBaker();
            b.Sphere(P.Shrub, new Vector3(0f, 0.016f, 0f), 0.016f, 8, 6);
            b.Sphere(P.Evergreen, new Vector3(0.010f, 0.014f, 0.006f), 0.012f, 7, 5);
            b.Sphere(P.Shrub, new Vector3(-0.008f, 0.013f, -0.006f), 0.011f, 7, 5);
            b.Sphere(P.Snow, new Vector3(0f, 0.026f, 0f), 0.010f, 7, 5);
            b.Apply(root, "Shrub");
            return root;
        }

        static GameObject BuildFence()
        {
            var root = new GameObject("VillageFence");
            var b = new VillageMeshBaker();
            b.Cylinder(P.DarkTimber, new Vector3(-0.040f, 0f, 0f), 0.004f, 0.036f, 6);
            b.Cylinder(P.DarkTimber, new Vector3(0.040f, 0f, 0f), 0.004f, 0.036f, 6);
            b.Box(P.Timber, new Vector3(0f, 0.026f, 0f), new Vector3(0.084f, 0.005f, 0.005f));
            b.Box(P.Timber, new Vector3(0f, 0.014f, 0f), new Vector3(0.084f, 0.005f, 0.005f));
            b.Box(P.Snow, new Vector3(0f, 0.030f, 0f), new Vector3(0.080f, 0.003f, 0.006f));
            b.Apply(root, "Fence");
            return root;
        }

        static GameObject BuildStreetLamp()
        {
            var root = new GameObject("VillageStreetLamp");
            var b = new VillageMeshBaker();
            b.Cylinder(P.DarkTimber, new Vector3(0f, 0f, 0f), 0.004f, 0.078f, 8);
            b.Box(P.DarkTimber, new Vector3(0f, 0.080f, 0f), new Vector3(0.016f, 0.006f, 0.016f));
            b.Sphere(P.Lantern, new Vector3(0f, 0.090f, 0f), 0.008f, 8, 6);
            b.Box(P.Snow, new Vector3(0f, 0.084f, 0f), new Vector3(0.018f, 0.003f, 0.018f));
            b.Apply(root, "StreetLamp");
            return root;
        }

        static void StoneWalls(VillageMeshBaker b, float w, float d, float y, float h)
        {
            b.Box(P.Stone, new Vector3(0f, y + h * 0.5f, 0f), new Vector3(w, h, d));
            int courses = 3;
            for (int i = 1; i < courses; i++)
            {
                float cy = y + h * (i / (float)courses);
                b.Box(P.Mortar, new Vector3(0f, cy, -d * 0.5f - 0.001f), new Vector3(w * 0.98f, 0.0025f, 0.003f));
                b.Box(P.Mortar, new Vector3(0f, cy, d * 0.5f + 0.001f), new Vector3(w * 0.98f, 0.0025f, 0.003f));
            }
        }

        static void CornerQuoins(VillageMeshBaker b, float w, float d, float y, float h, Vector3? offset = null)
        {
            Vector3 o = offset ?? Vector3.zero;
            float[] xs = { -w * 0.5f, w * 0.5f };
            float[] zs = { -d * 0.5f, d * 0.5f };
            foreach (float x in xs)
            {
                foreach (float z in zs)
                    b.Box(P.Stone, o + new Vector3(x, y + h * 0.5f, z), new Vector3(0.016f, h, 0.016f));
            }
        }

        static void TimberFrame(VillageMeshBaker b, float w, float d, float h, float y)
        {
            float z = -d * 0.5f - 0.001f;
            b.Box(P.DarkTimber, new Vector3(0f, y + h, z), new Vector3(w, 0.008f, 0.008f));
            b.Box(P.DarkTimber, new Vector3(-w * 0.5f, y + h * 0.5f, z), new Vector3(0.008f, h, 0.008f));
            b.Box(P.DarkTimber, new Vector3(w * 0.5f, y + h * 0.5f, z), new Vector3(0.008f, h, 0.008f));
            b.Box(P.DarkTimber, new Vector3(0f, y + h * 0.5f, z), new Vector3(0.006f, h, 0.006f));
            b.CylinderBetween(P.DarkTimber, new Vector3(-w * 0.46f, y + 0.006f, z), new Vector3(-0.010f, y + h - 0.006f, z), 0.0035f, 0.0035f, 6);
            b.CylinderBetween(P.DarkTimber, new Vector3(w * 0.46f, y + 0.006f, z), new Vector3(0.010f, y + h - 0.006f, z), 0.0035f, 0.0035f, 6);
            b.Box(P.DarkTimber, new Vector3(-w * 0.5f, y + h * 0.5f, d * 0.5f), new Vector3(0.008f, h, 0.008f));
            b.Box(P.DarkTimber, new Vector3(w * 0.5f, y + h * 0.5f, d * 0.5f), new Vector3(0.008f, h, 0.008f));
        }

        static void Siding(VillageMeshBaker b, Material mat, float w, float d, float y, float h, bool vertical, Vector3? offset = null)
        {
            Vector3 o = offset ?? Vector3.zero;
            if (vertical)
            {
                int n = Mathf.Max(4, Mathf.RoundToInt(w / 0.016f));
                for (int i = 0; i <= n; i++)
                {
                    float x = -w * 0.5f + w * (i / (float)n);
                    b.Box(mat, o + new Vector3(x, y + h * 0.5f, -d * 0.5f - 0.0015f), new Vector3(0.003f, h * 0.96f, 0.003f));
                }
            }
            else
            {
                int n = Mathf.Max(3, Mathf.RoundToInt(h / 0.012f));
                for (int i = 1; i < n; i++)
                {
                    float yy = y + h * (i / (float)n);
                    b.Box(mat, o + new Vector3(0f, yy, -d * 0.5f - 0.0015f), new Vector3(w * 0.98f, 0.0025f, 0.003f));
                }
            }
        }

        static void Mullions(VillageMeshBaker b, Vector3 center, float w, float h, int cols, int rows, Material mat, float yaw = 0f)
        {
            Quaternion rot = Quaternion.Euler(0f, yaw, 0f);
            for (int i = 1; i < cols; i++)
            {
                float x = -w * 0.5f + w * (i / (float)cols);
                Vector3 p = center + rot * new Vector3(x, 0f, 0f);
                Vector3 size = yaw == 0f ? new Vector3(0.003f, h, 0.003f) : new Vector3(0.003f, h, 0.003f);
                b.Box(mat, p, size);
            }

            for (int i = 1; i < rows; i++)
            {
                float y = -h * 0.5f + h * (i / (float)rows);
                Vector3 p = center + new Vector3(0f, y, 0f);
                Vector3 size = yaw == 0f ? new Vector3(w, 0.003f, 0.003f) : new Vector3(0.003f, 0.003f, w);
                b.Box(mat, p, size);
            }
        }

        static void Chimney(VillageMeshBaker b, Vector3 pos, float h, Material mat)
        {
            b.Box(mat, pos + new Vector3(0f, h * 0.5f, 0f), new Vector3(0.024f, h, 0.024f));
            b.Box(P.Mortar, pos + new Vector3(0f, h * 0.35f, 0f), new Vector3(0.026f, 0.003f, 0.026f));
            b.Box(P.Mortar, pos + new Vector3(0f, h * 0.70f, 0f), new Vector3(0.026f, 0.003f, 0.026f));
            b.Box(P.Snow, pos + new Vector3(0f, h + 0.004f, 0f), new Vector3(0.030f, 0.006f, 0.030f));
            b.Cylinder(P.DarkTimber, pos + new Vector3(0f, h + 0.006f, 0f), 0.006f, 0.010f, 8);
        }

        static void Door(VillageMeshBaker b, Vector3 pos, float w, float h, Material mat)
        {
            b.Box(P.WhiteTrim, pos + new Vector3(0f, h * 0.5f, -0.001f), new Vector3(w + 0.008f, h + 0.008f, 0.004f));
            b.Box(mat, pos + new Vector3(0f, h * 0.5f, -0.003f), new Vector3(w, h, 0.005f));
            b.Sphere(P.OrnamentGold, pos + new Vector3(w * 0.28f, h * 0.48f, -0.007f), 0.0025f);
        }

        static void Window(VillageMeshBaker b, Vector3 pos, float w, float h, Material glass, Material frame, float yaw)
        {
            Quaternion rot = Quaternion.Euler(0f, yaw, 0f);
            Vector3 F(Vector3 local) => pos + rot * local;
            Vector3 S(Vector3 size) => yaw == 0f || Mathf.Abs(yaw) == 180f
                ? size
                : new Vector3(size.z, size.y, size.x);
            b.Box(frame, F(new Vector3(0f, 0f, 0f)), S(new Vector3(w + 0.007f, h + 0.007f, 0.004f)));
            b.Box(glass, F(new Vector3(0f, 0f, -0.003f)), S(new Vector3(w, h, 0.003f)));
            b.Box(frame, F(new Vector3(0f, 0f, -0.0045f)), S(new Vector3(0.002f, h, 0.002f)));
            b.Box(frame, F(new Vector3(0f, 0f, -0.0045f)), S(new Vector3(w, 0.002f, 0.002f)));
            b.Box(frame, F(new Vector3(0f, -h * 0.5f - 0.004f, -0.002f)), S(new Vector3(w + 0.012f, 0.004f, 0.008f)));
        }

        static void Shutters(VillageMeshBaker b, Vector3 pos, float w, float h, Material mat)
        {
            b.Box(mat, pos + new Vector3(-w * 0.5f - 0.008f, 0f, 0f), new Vector3(0.010f, h + 0.004f, 0.004f));
            b.Box(mat, pos + new Vector3(w * 0.5f + 0.008f, 0f, 0f), new Vector3(0.010f, h + 0.004f, 0.004f));
        }

        static void BargeBoards(VillageMeshBaker b, Material mat, float width, float depth, float wallTop, float rise, float overhang)
        {
            float hw = width * 0.5f + overhang;
            float hd = depth * 0.5f + overhang;
            float len = Mathf.Sqrt(hw * hw + rise * rise);
            float pitch = Mathf.Atan2(rise, hw) * Mathf.Rad2Deg;
            Quaternion left = Quaternion.Euler(0f, 0f, pitch);
            Quaternion right = Quaternion.Euler(0f, 0f, -pitch);
            b.OrientedBox(mat, new Vector3(-hw * 0.5f, wallTop + rise * 0.5f, -hd), new Vector3(len, 0.006f, 0.007f), left);
            b.OrientedBox(mat, new Vector3(hw * 0.5f, wallTop + rise * 0.5f, -hd), new Vector3(len, 0.006f, 0.007f), right);
            b.OrientedBox(mat, new Vector3(-hw * 0.5f, wallTop + rise * 0.5f, hd), new Vector3(len, 0.006f, 0.007f), left);
            b.OrientedBox(mat, new Vector3(hw * 0.5f, wallTop + rise * 0.5f, hd), new Vector3(len, 0.006f, 0.007f), right);
        }

        static void Porch(VillageMeshBaker b, float w, float depth, float y, Material deck, Material post, bool rail)
        {
            b.Box(deck, new Vector3(0f, y + 0.004f, -depth - 0.042f), new Vector3(w, 0.008f, depth));
            Post(b, new Vector3(-w * 0.42f, y, -depth - 0.058f), 0.052f, post);
            Post(b, new Vector3(w * 0.42f, y, -depth - 0.058f), 0.052f, post);
            Post(b, new Vector3(-w * 0.14f, y, -depth - 0.058f), 0.052f, post);
            Post(b, new Vector3(w * 0.14f, y, -depth - 0.058f), 0.052f, post);
            b.Box(P.DarkTimber, new Vector3(0f, y + 0.052f, -depth * 0.52f - 0.028f), new Vector3(w + 0.010f, 0.006f, depth + 0.028f));
            b.Box(P.DarkTimber, new Vector3(0f, y + 0.048f, -depth - 0.042f - depth * 0.5f - 0.006f), new Vector3(w + 0.012f, 0.008f, 0.008f));
            b.Box(P.DarkTimber, new Vector3(0f, y + 0.048f, -0.018f), new Vector3(w + 0.006f, 0.007f, 0.010f));
            b.Box(P.Snow, new Vector3(-w * 0.42f, y + 0.054f, -depth - 0.058f), new Vector3(0.012f, 0.0025f, 0.012f));
            b.Box(P.Snow, new Vector3(w * 0.42f, y + 0.054f, -depth - 0.058f), new Vector3(0.012f, 0.0025f, 0.012f));
            b.Box(P.Snow, new Vector3(0f, y + 0.055f, -depth * 0.52f - 0.028f), new Vector3(w * 0.74f, 0.0024f, depth * 0.64f));
            if (rail)
            {
                b.Railing(P.DarkTimber, new Vector3(-w * 0.42f, y, -depth - 0.058f), new Vector3(-0.018f, y, -depth - 0.058f), 0.022f, 0.022f);
                b.Railing(P.DarkTimber, new Vector3(0.018f, y, -depth - 0.058f), new Vector3(w * 0.42f, y, -depth - 0.058f), 0.022f, 0.022f);
            }
        }

        static void Post(VillageMeshBaker b, Vector3 basePos, float h, Material mat)
        {
            b.Cylinder(P.Stone, basePos, 0.0072f, 0.008f, 14);
            b.Cylinder(mat, basePos + new Vector3(0f, 0.006f, 0f), 0.0052f, h - 0.004f, 16);
        }

        static void Wreath(VillageMeshBaker b, Vector3 pos, float r)
        {
            b.Torus(P.Wreath, pos, r, 0.0035f, Vector3.forward);
            b.Sphere(P.OrnamentRed, pos + new Vector3(0f, -r * 0.75f, -0.002f), 0.004f);
        }

        static void Garland(VillageMeshBaker b, Vector3 pos, float width, Material mat)
        {
            b.Box(mat, pos, new Vector3(width, 0.007f, 0.007f));
            int n = Mathf.Max(3, Mathf.RoundToInt(width / 0.028f));
            for (int i = 0; i < n; i++)
            {
                float x = -width * 0.5f + width * ((i + 0.5f) / n);
                b.Sphere(P.Lantern, pos + new Vector3(x, -0.006f, -0.002f), 0.003f, 6, 4);
            }
        }

        static void HornWreath(VillageMeshBaker b, Vector3 pos)
        {
            Wreath(b, pos, 0.012f);
            b.Horn(P.UtGold, pos + new Vector3(0f, 0.010f, -0.004f), 0.018f, 1.1f, true);
            b.Horn(P.UtGold, pos + new Vector3(0f, 0.010f, -0.004f), 0.018f, 1.1f, false);
        }

        static void Woodpile(VillageMeshBaker b, Vector3 pos)
        {
            for (int i = 0; i < 5; i++)
            {
                Vector3 p = pos + new Vector3(0f, 0.006f + (i % 2) * 0.010f, (i / 2) * 0.012f);
                b.CylinderBetween(P.Bark, p + new Vector3(-0.018f, 0f, 0f), p + new Vector3(0.018f, 0f, 0f), 0.005f, 0.005f, 7);
            }
        }

        static void FlowerCluster(VillageMeshBaker b, Vector3 pos)
        {
            b.Sphere(P.Shrub, pos + new Vector3(0f, 0.008f, 0f), 0.010f);
            b.Sphere(P.FlowerPink, pos + new Vector3(0f, 0.016f, 0f), 0.006f);
            b.Sphere(P.FlowerYellow, pos + new Vector3(0.010f, 0.014f, 0.006f), 0.005f);
            b.Sphere(P.FlowerWhite, pos + new Vector3(-0.008f, 0.013f, 0.005f), 0.005f);
        }

        static void Lantern(VillageMeshBaker b, Vector3 pos)
        {
            b.Box(P.DarkTimber, pos, new Vector3(0.008f, 0.012f, 0.008f));
            b.Sphere(P.Lantern, pos + new Vector3(0f, 0.002f, -0.002f), 0.004f, 6, 4);
        }

        static void Wheel(VillageMeshBaker b, Vector3 pos)
        {
            b.CylinderBetween(P.Tire, pos + new Vector3(0f, 0f, -0.004f), pos + new Vector3(0f, 0f, 0.004f), 0.008f, 0.008f, 10);
            b.CylinderBetween(P.Chrome, pos + new Vector3(0f, 0f, -0.002f), pos + new Vector3(0f, 0f, 0.002f), 0.004f, 0.004f, 8);
        }

        static void DressDavidDori(VillageMeshBaker b)
        {
            RockingChair(b, new Vector3(-0.038f, 0.026f, -0.092f), 12f, P.Timber, P.Leather);
            RockingChair(b, new Vector3(0.040f, 0.026f, -0.090f), -10f, P.Timber, P.Leather);
            Bench(b, new Vector3(-0.118f, 0.022f, -0.070f), 90f, P.Timber);
            YardTree(b, new Vector3(-0.128f, 0.018f, 0.062f), 0.78f, P.OrnamentGold, P.OrnamentRed);
            WindowBox(b, new Vector3(-0.054f, 0.034f, -0.078f), P.Garland);
            WindowBox(b, new Vector3(0.054f, 0.034f, -0.078f), P.Garland);
            Smoke(b, new Vector3(0.058f, 0.226f, 0.018f));
            b.Box(P.Leather, new Vector3(0.018f, 0.034f, -0.086f), new Vector3(0.016f, 0.006f, 0.012f));
            b.Cylinder(P.Cream, new Vector3(0.018f, 0.037f, -0.086f), 0.004f, 0.008f, 8);
        }

        static void DressRobert(VillageMeshBaker b)
        {
            b.Box(P.CoolWindow, new Vector3(0.004f, 0.086f, -0.062f), new Vector3(0.176f, 0.004f, 0.004f));
            b.Box(P.CoolWindow, new Vector3(0.108f, 0.086f, 0.006f), new Vector3(0.004f, 0.004f, 0.100f));
            YardTree(b, new Vector3(-0.128f, 0.014f, -0.070f), 0.72f, P.Chrome, P.CoolWindow);
            Planter(b, new Vector3(-0.118f, 0.014f, 0.052f));
            Planter(b, new Vector3(0.070f, 0.014f, 0.062f));
            b.Box(P.Steel, new Vector3(-0.020f, 0.018f, -0.108f), new Vector3(0.070f, 0.006f, 0.028f));
            b.Box(P.CoolWindow, new Vector3(-0.020f, 0.022f, -0.108f), new Vector3(0.062f, 0.002f, 0.022f));
            b.Cylinder(P.Coin, new Vector3(0.078f, 0.020f, -0.094f), 0.012f, 0.004f, 14);
        }

        static void DressHarvey(VillageMeshBaker b, bool alan, float w, float d)
        {
            if (alan)
            {
                RockingChair(b, new Vector3(-0.046f, 0.018f, -d * 0.5f - 0.050f), 8f, P.Cedar, P.BurntOrange);
                b.Sphere(P.BurntOrange, new Vector3(0.052f, 0.024f, -d * 0.5f - 0.058f), 0.008f, 8, 6);
                b.Box(P.WhiteTrim, new Vector3(0.052f, 0.024f, -d * 0.5f - 0.058f), new Vector3(0.014f, 0.002f, 0.003f));
                YardTree(b, new Vector3(-w * 0.62f, 0.014f, 0.040f), 0.70f, P.UtGold, P.BurntOrange);
            }
            else
            {
                Bench(b, new Vector3(0.000f, 0.018f, -d * 0.5f - 0.052f), 0f, P.Cedar);
                b.Star(P.UtGold, new Vector3(0.070f, 0.078f, -d * 0.5f - 0.014f), 0.012f, 0.005f, 0.003f);
                YardTree(b, new Vector3(w * 0.58f, 0.014f, 0.048f), 0.66f, P.UtGold, P.WhiteTrim);
                b.Box(P.BurntOrange, new Vector3(-0.070f, 0.022f, -d * 0.5f - 0.056f), new Vector3(0.018f, 0.010f, 0.012f));
            }
        }

        static void DressMaguire(VillageMeshBaker b)
        {
            CowboyHat(b, new Vector3(-0.078f, 0.050f, -0.078f), 1f);
            CowboyBoots(b, new Vector3(-0.018f, 0.018f, -0.086f));
            RockingChair(b, new Vector3(0.062f, 0.022f, -0.096f), -14f, P.Timber, P.Leather);
            b.Box(P.TexasRed, new Vector3(0.118f, 0.028f, -0.078f), new Vector3(0.028f, 0.018f, 0.018f));
            b.Box(P.WhiteTrim, new Vector3(0.118f, 0.038f, -0.078f), new Vector3(0.030f, 0.004f, 0.020f));
            b.Torus(P.Bronze, new Vector3(-0.142f, 0.048f, -0.018f), 0.014f, 0.003f, Vector3.right);
            b.Star(P.Bronze, new Vector3(0.000f, 0.080f, -0.070f), 0.022f, 0.009f, 0.005f);
            b.Torus(P.Leather, new Vector3(0.132f, 0.024f, -0.048f), 0.012f, 0.0025f, Vector3.up);
            YardTree(b, new Vector3(-0.168f, 0.016f, -0.020f), 0.62f, P.Bronze, P.TexasRed);
        }

        static void RockingChair(VillageMeshBaker b, Vector3 pos, float yaw, Material wood, Material cushion)
        {
            Quaternion rot = Quaternion.Euler(0f, yaw, 0f);
            Vector3 F(Vector3 local) => pos + rot * local;
            b.Box(wood, F(new Vector3(0f, 0.010f, 0f)), new Vector3(0.024f, 0.005f, 0.022f));
            b.Box(cushion, F(new Vector3(0f, 0.014f, 0.001f)), new Vector3(0.020f, 0.004f, 0.018f));
            b.Box(wood, F(new Vector3(0f, 0.024f, 0.010f)), new Vector3(0.022f, 0.022f, 0.004f));
            b.Torus(wood, F(new Vector3(-0.010f, 0.004f, 0f)), 0.010f, 0.0018f, Vector3.right);
            b.Torus(wood, F(new Vector3(0.010f, 0.004f, 0f)), 0.010f, 0.0018f, Vector3.right);
        }

        static void Bench(VillageMeshBaker b, Vector3 pos, float yaw, Material wood)
        {
            Quaternion rot = Quaternion.Euler(0f, yaw, 0f);
            Vector3 F(Vector3 local) => pos + rot * local;
            b.Box(wood, F(new Vector3(0f, 0.012f, 0f)), new Vector3(0.046f, 0.006f, 0.016f));
            b.Box(wood, F(new Vector3(0f, 0.024f, 0.007f)), new Vector3(0.046f, 0.016f, 0.004f));
            b.Box(wood, F(new Vector3(-0.018f, 0.006f, 0f)), new Vector3(0.004f, 0.012f, 0.014f));
            b.Box(wood, F(new Vector3(0.018f, 0.006f, 0f)), new Vector3(0.004f, 0.012f, 0.014f));
            b.Box(P.Snow, F(new Vector3(0f, 0.016f, 0f)), new Vector3(0.040f, 0.003f, 0.012f));
        }

        static void YardTree(VillageMeshBaker b, Vector3 pos, float scale, Material ornamentA, Material ornamentB)
        {
            b.Cylinder(P.Bark, pos, 0.006f * scale, 0.028f * scale, 7);
            b.Cone(P.Evergreen, pos + new Vector3(0f, 0.018f * scale, 0f), 0.034f * scale, 0.046f * scale, 8);
            b.Cone(P.Snow, pos + new Vector3(0f, 0.048f * scale, 0f), 0.022f * scale, 0.016f * scale, 7);
            b.Cone(P.Evergreen, pos + new Vector3(0f, 0.046f * scale, 0f), 0.024f * scale, 0.038f * scale, 8);
            b.Star(ornamentA, pos + new Vector3(0f, 0.086f * scale, 0f), 0.008f * scale, 0.0035f * scale, 0.0025f);
            b.Sphere(ornamentA, pos + new Vector3(0.012f * scale, 0.040f * scale, 0.010f * scale), 0.004f * scale);
            b.Sphere(ornamentB, pos + new Vector3(-0.010f * scale, 0.052f * scale, -0.008f * scale), 0.0035f * scale);
        }

        static void WindowBox(VillageMeshBaker b, Vector3 pos, Material plant)
        {
            b.Box(P.DarkTimber, pos, new Vector3(0.030f, 0.008f, 0.010f));
            b.Sphere(plant, pos + new Vector3(-0.008f, 0.008f, 0f), 0.006f);
            b.Sphere(P.OrnamentRed, pos + new Vector3(0.006f, 0.008f, 0.001f), 0.004f);
            b.Box(P.Snow, pos + new Vector3(0f, 0.006f, 0f), new Vector3(0.026f, 0.003f, 0.008f));
        }

        static void Planter(VillageMeshBaker b, Vector3 pos)
        {
            b.Box(P.Steel, pos + new Vector3(0f, 0.008f, 0f), new Vector3(0.024f, 0.016f, 0.024f));
            b.Sphere(P.Shrub, pos + new Vector3(0f, 0.020f, 0f), 0.010f);
            b.Box(P.CoolWindow, pos + new Vector3(0f, 0.016f, 0f), new Vector3(0.026f, 0.002f, 0.026f));
        }

        static void Smoke(VillageMeshBaker b, Vector3 pos)
        {
            b.Sphere(P.Snow, pos + new Vector3(0.000f, 0.010f, 0.000f), 0.008f, 7, 5);
            b.Sphere(P.Snow, pos + new Vector3(0.006f, 0.022f, 0.004f), 0.010f, 7, 5);
            b.Sphere(P.Snow, pos + new Vector3(-0.004f, 0.036f, 0.002f), 0.012f, 7, 5);
        }

        static void CowboyHat(VillageMeshBaker b, Vector3 pos, float scale)
        {
            b.Cylinder(P.Leather, pos, 0.016f * scale, 0.003f * scale, 12);
            b.Cylinder(P.Leather, pos + new Vector3(0f, 0.003f * scale, 0f), 0.009f * scale, 0.010f * scale, 10);
            b.Cylinder(P.DarkTimber, pos + new Vector3(0f, 0.006f * scale, 0f), 0.0095f * scale, 0.002f * scale, 10);
        }

        static void CowboyBoots(VillageMeshBaker b, Vector3 pos)
        {
            b.Box(P.Leather, pos + new Vector3(-0.006f, 0.010f, 0f), new Vector3(0.008f, 0.018f, 0.010f));
            b.Box(P.Leather, pos + new Vector3(-0.006f, 0.004f, -0.006f), new Vector3(0.008f, 0.006f, 0.016f));
            b.Box(P.Leather, pos + new Vector3(0.006f, 0.010f, 0.002f), new Vector3(0.008f, 0.018f, 0.010f));
            b.Box(P.Leather, pos + new Vector3(0.006f, 0.004f, -0.004f), new Vector3(0.008f, 0.006f, 0.016f));
        }

        static void SavePrefab(GameObject root, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }
    }
}
