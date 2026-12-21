using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Builds Denise Brooks's Southern California suburban residence.
    /// The house and patio are separate so the backyard stays walkable.
    /// </summary>
    public static class DeniseResidenceBuilder
    {
        public class Mats
        {
            public Material Stucco;
            public Material StuccoWarm;
            public Material Trim;
            public Material Roof;
            public Material Fascia;
            public Material Soffit;
            public Material Stone;
            public Material Drive;
            public Material Patio;
            public Material Wood;
            public Material DarkWood;
            public Material Glass;
            public Material WarmWindow;
            public Material Interior;
            public Material Door;
            public Material Snow;
            public Material Shrub;
            public Material FlowerPink;
            public Material FlowerYellow;
            public Material FlowerWhite;
            public Material Garland;
            public Material Lantern;
            public Material Wreath;
            public Material OrnamentRed;
            public Material OrnamentGold;
            public Material Evergreen;
            public Material Bark;
            public Material Cream;
            public Material Leather;
            public Material Cross;
            public Material Sign;
            public Material Lawn;
        }

        public static Mats CreateMaterials()
        {
            EnsureFolder("Assets/Materials/Village");
            EnsureFolder("Assets/Textures/Village");
            EnsureFolder("Assets/Prefabs/Village");
            EnsureFolder("Assets/Meshes/Village");

            var stuccoTex = SaveTex(StuccoAlbedo(512), "DeniseStuccoAlbedo", true);
            var stuccoN = SaveNormal(StuccoHeight(512), "DeniseStuccoNormal", 1.15f);
            var roofTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/Village/DeniseRoofShingle.png")
                ?? SaveTex(TileAlbedo(512), "DeniseRoofAlbedo", true);
            var roofN = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/Village/DeniseRoofShingleNormal.png")
                ?? SaveNormal(TileHeight(512), "DeniseRoofNormal", 1.7f);
            var patioTex = SaveTex(Pavers(512), "DenisePatioAlbedo", true);
            var patioN = SaveNormal(PaversHeight(512), "DenisePatioNormal", 1.45f);
            var woodTex = SaveTex(Grain(512), "DeniseWoodAlbedo", true);
            var woodN = SaveNormal(GrainHeight(512), "DeniseWoodNormal", 1.35f);
            var driveTex = SaveTex(Concrete(512), "DeniseDriveAlbedo", true);
            var lawnTex = SaveTex(LawnAlbedo(512), "DeniseLawnAlbedo", true);

            return new Mats
            {
                Stucco = Lit("DeniseStucco", new Color(0.98f, 0.94f, 0.86f), 0.02f, 0.24f, stuccoTex, stuccoN),
                StuccoWarm = Lit("DeniseStuccoWarm", new Color(0.92f, 0.80f, 0.64f), 0.02f, 0.22f, stuccoTex, stuccoN),
                Trim = Lit("DeniseTrim", new Color(0.98f, 0.96f, 0.92f), 0.03f, 0.40f),
                Roof = Lit("DeniseRoof", new Color(0.78f, 0.42f, 0.26f), 0.06f, 0.20f, roofTex, roofN),
                Fascia = Lit("DeniseFascia", new Color(0.78f, 0.72f, 0.64f), 0.03f, 0.28f, woodTex, woodN),
                Soffit = Lit("DeniseSoffit", new Color(0.62f, 0.52f, 0.40f), 0.02f, 0.18f),
                Stone = Lit("DeniseStone", new Color(0.72f, 0.68f, 0.60f), 0.04f, 0.20f, patioTex, patioN),
                Drive = Lit("DeniseDrive", new Color(0.55f, 0.54f, 0.52f), 0.04f, 0.18f, driveTex, null),
                Patio = Lit("DenisePatio", new Color(0.78f, 0.70f, 0.58f), 0.03f, 0.22f, patioTex, patioN),
                Wood = Lit("DeniseWood", new Color(0.62f, 0.42f, 0.24f), 0.03f, 0.30f, woodTex, woodN),
                DarkWood = Lit("DeniseDarkWood", new Color(0.32f, 0.20f, 0.12f), 0.04f, 0.26f, woodTex, woodN),
                Glass = Transparent("DeniseGlass", new Color(0.62f, 0.76f, 0.82f, 0.32f), 0.90f),
                WarmWindow = Emissive("DeniseWarmWindow", new Color(1f, 0.84f, 0.52f), new Color(1.85f, 1.12f, 0.38f)),
                Interior = Emissive("DeniseInterior", new Color(1f, 0.80f, 0.48f), new Color(1.55f, 0.92f, 0.32f)),
                Door = Lit("DeniseDoor", new Color(0.42f, 0.22f, 0.12f), 0.04f, 0.34f, woodTex, woodN),
                Snow = Load("Assets/Materials/Snow.mat") ?? Lit("DeniseSnow", Color.white, 0.02f, 0.32f),
                Shrub = Load("Assets/Materials/Village/VillageShrub.mat") ?? Lit("DeniseShrub", new Color(0.10f, 0.28f, 0.12f), 0.02f, 0.24f),
                FlowerPink = Load("Assets/Materials/Village/VillageFlowerPink.mat") ?? Lit("DeniseFlowerPink", new Color(0.86f, 0.32f, 0.48f), 0.02f, 0.40f),
                FlowerYellow = Load("Assets/Materials/Village/VillageFlowerYellow.mat") ?? Lit("DeniseFlowerYellow", new Color(0.92f, 0.74f, 0.18f), 0.02f, 0.40f),
                FlowerWhite = Load("Assets/Materials/Village/VillageFlowerWhite.mat") ?? Lit("DeniseFlowerWhite", new Color(0.94f, 0.92f, 0.86f), 0.02f, 0.42f),
                Garland = Load("Assets/Materials/Village/VillageGarland.mat") ?? Lit("DeniseGarland", new Color(0.08f, 0.28f, 0.12f), 0.02f, 0.28f),
                Lantern = Load("Assets/Materials/Village/VillageLantern.mat") ?? Emissive("DeniseLantern", new Color(1f, 0.82f, 0.46f), new Color(2.4f, 1.4f, 0.45f)),
                Wreath = Load("Assets/Materials/Village/VillageWreath.mat") ?? Lit("DeniseWreath", new Color(0.10f, 0.32f, 0.14f), 0.02f, 0.30f),
                OrnamentRed = Load("Assets/Materials/Village/VillageOrnamentRed.mat") ?? Lit("DeniseOrnamentRed", new Color(0.72f, 0.10f, 0.10f), 0.25f, 0.70f),
                OrnamentGold = Load("Assets/Materials/AntiqueGold.mat") ?? Lit("DeniseGold", new Color(0.83f, 0.66f, 0.28f), 1f, 0.86f),
                Evergreen = Load("Assets/Materials/Evergreen.mat") ?? Lit("DeniseEvergreen", new Color(0.06f, 0.16f, 0.08f), 0f, 0.22f),
                Bark = Load("Assets/Materials/Bark.mat") ?? Lit("DeniseBark", new Color(0.22f, 0.13f, 0.07f), 0.02f, 0.22f),
                Cream = Load("Assets/Materials/Village/VillageCream.mat") ?? Lit("DeniseCream", new Color(0.90f, 0.86f, 0.76f), 0.03f, 0.36f),
                Leather = Load("Assets/Materials/Village/VillageLeather.mat") ?? Lit("DeniseLeather", new Color(0.28f, 0.14f, 0.08f), 0.08f, 0.34f),
                Cross = Emissive("DeniseCross", new Color(0.92f, 0.86f, 0.70f), new Color(0.55f, 0.46f, 0.28f)),
                Sign = UnlitSign("DeniseLiveLaughLove", VillageLook.CreateSignTexture("LIVE LAUGH LOVE", new Color(0.93f, 0.88f, 0.78f), new Color(0.38f, 0.24f, 0.16f))),
                Lawn = Lit("DeniseLawn", new Color(0.78f, 0.82f, 0.74f), 0.02f, 0.18f, lawnTex, null)
            };
        }

        public static GameObject BuildResidence(Mats m)
        {
            var root = new GameObject("BrooksDenise");
            var b = new VillageMeshBaker();

            const float wallW = 0.198f;
            const float wallD = 0.132f;
            const float wallH = 0.062f;
            const float baseY = 0.018f;
            const float plateY = baseY + wallH;

            b.Box(m.Stone, new Vector3(0f, 0.008f, 0.004f), new Vector3(0.228f, 0.016f, 0.168f));
            b.Box(m.Stucco, new Vector3(0f, 0.017f, 0.004f), new Vector3(0.216f, 0.006f, 0.156f));

            b.Box(m.Stucco, new Vector3(-0.012f, baseY + wallH * 0.5f, 0.004f), new Vector3(wallW, wallH, wallD));
            b.Box(m.StuccoWarm, new Vector3(-0.012f, baseY + 0.010f, 0.004f), new Vector3(wallW + 0.004f, 0.016f, wallD + 0.004f));
            CornerTrim(b, m.Trim, -0.012f, 0.004f, wallW, wallD, baseY, wallH);

            // Attached garage wing, kept lower so the main house stays the focus.
            b.Box(m.Stucco, new Vector3(0.118f, 0.040f, 0.010f), new Vector3(0.072f, 0.048f, 0.108f));
            b.Box(m.Trim, new Vector3(0.118f, 0.028f, -0.046f), new Vector3(0.050f, 0.036f, 0.006f));
            b.Box(m.DarkWood, new Vector3(0.118f, 0.028f, -0.049f), new Vector3(0.044f, 0.030f, 0.004f));
            b.Box(m.Trim, new Vector3(0.118f, 0.028f, -0.051f), new Vector3(0.002f, 0.030f, 0.002f));

            b.ThickHipOuter(m.Roof, 0.214f, 0.150f, plateY, 0.064f, 0.018f, 0.012f, 0.010f);
            b.ThickHipSoffit(m.Soffit, 0.214f, 0.150f, plateY, 0.064f, 0.018f, 0.012f, 0.010f);
            b.Box(m.Fascia, new Vector3(-0.012f, plateY + 0.002f, -0.080f), new Vector3(0.230f, 0.008f, 0.008f));
            b.Box(m.Fascia, new Vector3(-0.012f, plateY + 0.002f, 0.088f), new Vector3(0.230f, 0.008f, 0.008f));
            b.ThickHipOuter(m.Snow, 0.168f, 0.112f, plateY + 0.010f, 0.048f, 0.004f, 0.003f, 0.002f);
            b.Box(m.Snow, new Vector3(-0.012f, plateY + 0.058f, 0.004f), new Vector3(0.048f, 0.0025f, 0.016f));
            b.OrientedBox(m.Roof, new Vector3(0.118f, 0.072f, 0.010f), new Vector3(0.084f, 0.010f, 0.122f), Quaternion.Euler(8f, 0f, 0f));
            b.Box(m.Fascia, new Vector3(0.118f, 0.066f, -0.048f), new Vector3(0.086f, 0.006f, 0.006f));
            b.Box(m.Snow, new Vector3(0.118f, 0.078f, 0.010f), new Vector3(0.042f, 0.0035f, 0.056f));

            Door(b, m, new Vector3(-0.012f, baseY, -0.064f));
            Window(b, m, new Vector3(-0.068f, 0.050f, -0.064f), 0.030f, 0.028f, 0f, true);
            Window(b, m, new Vector3(0.044f, 0.050f, -0.064f), 0.030f, 0.028f, 0f, false);
            Window(b, m, new Vector3(-0.068f, 0.050f, 0.072f), 0.028f, 0.026f, 180f, false);
            Window(b, m, new Vector3(0.036f, 0.050f, 0.072f), 0.028f, 0.026f, 180f, false);
            Window(b, m, new Vector3(-0.113f, 0.050f, 0.004f), 0.024f, 0.026f, 90f, false);
            Window(b, m, new Vector3(0.154f, 0.046f, 0.018f), 0.020f, 0.020f, -90f, false);

            Porch(b, m);
            b.Steps(m.Stone, new Vector3(-0.012f, 0.000f, -0.122f), 0.052f, 3, 0.006f, 0.013f, Vector3.back);

            Wreath(b, m, new Vector3(-0.012f, 0.052f, -0.072f));
            Garland(b, m, new Vector3(-0.012f, 0.078f, -0.070f), 0.150f);
            Lantern(b, m, new Vector3(-0.046f, 0.046f, -0.074f));
            Lantern(b, m, new Vector3(0.022f, 0.046f, -0.074f));

            // Subtle Christian Christmas detail beside the entry.
            b.Box(m.Cross, new Vector3(0.028f, 0.058f, -0.073f), new Vector3(0.003f, 0.016f, 0.003f));
            b.Box(m.Cross, new Vector3(0.028f, 0.062f, -0.073f), new Vector3(0.010f, 0.003f, 0.003f));

            SignBoard(root, m);
            InteriorTree(b, m);
            FrontYard(b, m);
            Nativity(b, m);
            InteriorRooms(b, m);

            b.Apply(root, "Denise");
            AddWarmLights(root);
            return root;
        }

        public static GameObject BuildPatio(Mats m)
        {
            var root = new GameObject("DenisePatio");
            var b = new VillageMeshBaker();
            b.Box(m.Patio, new Vector3(0f, 0.007f, 0.128f), new Vector3(0.168f, 0.012f, 0.096f));
            b.Box(m.Stone, new Vector3(0f, 0.004f, 0.128f), new Vector3(0.178f, 0.006f, 0.106f));
            b.Box(m.Snow, new Vector3(-0.070f, 0.014f, 0.162f), new Vector3(0.030f, 0.003f, 0.018f));
            b.Box(m.Snow, new Vector3(0.066f, 0.014f, 0.100f), new Vector3(0.024f, 0.003f, 0.016f));

            Chair(b, m, new Vector3(-0.040f, 0.014f, 0.122f), 18f);
            Chair(b, m, new Vector3(0.038f, 0.014f, 0.126f), -16f);
            Chair(b, m, new Vector3(-0.008f, 0.014f, 0.148f), 180f);
            b.Cylinder(m.Wood, new Vector3(0.000f, 0.014f, 0.132f), 0.018f, 0.014f, 14);
            b.Cylinder(m.Trim, new Vector3(0.000f, 0.028f, 0.132f), 0.020f, 0.004f, 14);
            b.Sphere(m.Lantern, new Vector3(0.000f, 0.036f, 0.132f), 0.005f, 8, 6);

            // Open lanai: posts, beams, and a light slatted cover that still reads as a patio.
            Post(b, m.Trim, new Vector3(-0.074f, 0.014f, 0.096f), 0.052f);
            Post(b, m.Trim, new Vector3(0.074f, 0.014f, 0.096f), 0.052f);
            Post(b, m.Trim, new Vector3(-0.074f, 0.014f, 0.164f), 0.052f);
            Post(b, m.Trim, new Vector3(0.074f, 0.014f, 0.164f), 0.052f);
            b.Box(m.Wood, new Vector3(0f, 0.070f, 0.168f), new Vector3(0.164f, 0.008f, 0.008f));
            b.Box(m.Wood, new Vector3(0f, 0.070f, 0.092f), new Vector3(0.164f, 0.008f, 0.008f));
            b.Box(m.Wood, new Vector3(-0.078f, 0.070f, 0.130f), new Vector3(0.008f, 0.008f, 0.084f));
            b.Box(m.Wood, new Vector3(0.078f, 0.070f, 0.130f), new Vector3(0.008f, 0.008f, 0.084f));
            b.Box(m.Fascia, new Vector3(0f, 0.068f, 0.170f), new Vector3(0.166f, 0.008f, 0.006f));
            b.Box(m.Fascia, new Vector3(0f, 0.068f, 0.090f), new Vector3(0.166f, 0.008f, 0.006f));
            for (int i = 0; i < 9; i++)
            {
                float z = 0.098f + i * 0.008f;
                b.Box(m.DarkWood, new Vector3(0f, 0.074f, z), new Vector3(0.154f, 0.003f, 0.0035f));
            }

            b.Box(m.Snow, new Vector3(-0.046f, 0.077f, 0.130f), new Vector3(0.028f, 0.0025f, 0.018f));
            b.Box(m.Snow, new Vector3(0.050f, 0.077f, 0.142f), new Vector3(0.022f, 0.0025f, 0.014f));
            b.Box(m.Garland, new Vector3(0f, 0.060f, 0.168f), new Vector3(0.148f, 0.004f, 0.004f));
            FlowerBed(b, m, new Vector3(-0.086f, 0.010f, 0.164f));
            FlowerBed(b, m, new Vector3(0.086f, 0.010f, 0.164f));
            PatioShrub(b, m, new Vector3(-0.092f, 0.014f, 0.112f));
            PatioShrub(b, m, new Vector3(0.092f, 0.014f, 0.112f));
            b.Apply(root, "DenisePatio");
            AddPointLight(root, "Patio Warm Light", new Vector3(0f, 0.048f, 0.132f), new Color(1f, 0.80f, 0.50f), 0.92f, 0.090f);
            AddPointLight(root, "Patio Fill Light", new Vector3(0f, 0.030f, 0.118f), new Color(1f, 0.76f, 0.46f), 0.62f, 0.074f);
            return root;
        }

        static void Porch(VillageMeshBaker b, Mats m)
        {
            b.Box(m.Wood, new Vector3(-0.012f, 0.020f, -0.094f), new Vector3(0.128f, 0.010f, 0.054f));
            b.Box(m.Stone, new Vector3(-0.012f, 0.014f, -0.094f), new Vector3(0.136f, 0.006f, 0.060f));
            b.Box(m.Trim, new Vector3(-0.012f, 0.070f, -0.094f), new Vector3(0.136f, 0.006f, 0.060f));
            b.Box(m.Soffit, new Vector3(-0.012f, 0.066f, -0.094f), new Vector3(0.126f, 0.003f, 0.052f));
            b.Box(m.Roof, new Vector3(-0.012f, 0.076f, -0.094f), new Vector3(0.140f, 0.005f, 0.064f));
            b.Box(m.Fascia, new Vector3(-0.012f, 0.068f, -0.122f), new Vector3(0.138f, 0.008f, 0.006f));
            b.Box(m.Snow, new Vector3(-0.012f, 0.080f, -0.094f), new Vector3(0.078f, 0.003f, 0.028f));
            SquarePost(b, m.Trim, new Vector3(-0.066f, 0.020f, -0.114f), 0.048f);
            SquarePost(b, m.Trim, new Vector3(0.042f, 0.020f, -0.114f), 0.048f);
            SquarePost(b, m.Trim, new Vector3(-0.030f, 0.020f, -0.114f), 0.048f);
            SquarePost(b, m.Trim, new Vector3(0.006f, 0.020f, -0.114f), 0.048f);
            b.Railing(m.Trim, new Vector3(-0.066f, 0.026f, -0.114f), new Vector3(-0.030f, 0.026f, -0.114f), 0.022f, 0.016f);
            b.Railing(m.Trim, new Vector3(0.006f, 0.026f, -0.114f), new Vector3(0.042f, 0.026f, -0.114f), 0.022f, 0.016f);
        }

        static void FrontYard(VillageMeshBaker b, Mats m)
        {
            b.Box(m.Drive, new Vector3(0.118f, 0.004f, -0.108f), new Vector3(0.062f, 0.006f, 0.090f));
            b.Box(m.Lawn, new Vector3(-0.070f, 0.003f, -0.108f), new Vector3(0.090f, 0.004f, 0.070f));
            FlowerBed(b, m, new Vector3(-0.086f, 0.008f, -0.086f));
            FlowerBed(b, m, new Vector3(0.046f, 0.008f, -0.086f));
            PatioShrub(b, m, new Vector3(-0.108f, 0.008f, -0.070f), 0.012f);
            PatioShrub(b, m, new Vector3(0.070f, 0.008f, -0.078f), 0.011f);
        }

        static void Nativity(VillageMeshBaker b, Mats m)
        {
            Vector3 o = new Vector3(-0.086f, 0.008f, -0.128f);
            b.Box(m.Wood, o + new Vector3(0f, 0.005f, 0f), new Vector3(0.058f, 0.008f, 0.040f));
            b.Box(m.Wood, o + new Vector3(0f, 0.026f, 0.016f), new Vector3(0.058f, 0.034f, 0.005f));
            b.Box(m.Wood, o + new Vector3(-0.026f, 0.024f, 0.000f), new Vector3(0.005f, 0.032f, 0.034f));
            b.Box(m.Wood, o + new Vector3(0.026f, 0.024f, 0.000f), new Vector3(0.005f, 0.032f, 0.034f));
            LocalGable(b, m.Roof, o + new Vector3(0f, 0.040f, 0f), 0.064f, 0.044f, 0.016f);
            b.Box(m.Snow, o + new Vector3(0f, 0.054f, 0f), new Vector3(0.036f, 0.003f, 0.022f));

            Figure(b, m.Cream, o + new Vector3(-0.012f, 0.008f, 0.002f));
            Figure(b, m.Leather, o + new Vector3(0.012f, 0.008f, 0.002f));
            b.Box(m.DarkWood, o + new Vector3(0f, 0.012f, -0.008f), new Vector3(0.016f, 0.007f, 0.010f));
            b.Sphere(m.Cream, o + new Vector3(0f, 0.018f, -0.008f), 0.0042f);
            b.Sphere(m.Lantern, o + new Vector3(0f, 0.050f, 0.000f), 0.0045f);
            b.Sphere(m.Lantern, o + new Vector3(-0.018f, 0.018f, -0.012f), 0.0032f);
            b.Sphere(m.Lantern, o + new Vector3(0.018f, 0.018f, -0.012f), 0.0032f);
        }

        static void Figure(VillageMeshBaker b, Material cloth, Vector3 basePos)
        {
            b.Cylinder(cloth, basePos, 0.0042f, 0.018f, 8);
            b.Sphere(cloth, basePos + new Vector3(0f, 0.022f, 0f), 0.005f, 8, 6);
        }

        static void LocalGable(VillageMeshBaker b, Material mat, Vector3 origin, float width, float depth, float rise)
        {
            float hw = width * 0.5f;
            float hd = depth * 0.5f;
            b.OrientedBox(mat, origin + new Vector3(-hw * 0.48f, rise * 0.42f, 0f), new Vector3(width * 0.56f, 0.005f, depth), Quaternion.Euler(0f, 0f, 28f));
            b.OrientedBox(mat, origin + new Vector3(hw * 0.48f, rise * 0.42f, 0f), new Vector3(width * 0.56f, 0.005f, depth), Quaternion.Euler(0f, 0f, -28f));
            b.Box(mat, origin + new Vector3(0f, rise, 0f), new Vector3(0.006f, 0.005f, depth + 0.004f));
        }

        static void InteriorRooms(VillageMeshBaker b, Mats m)
        {
            b.Box(m.Interior, new Vector3(-0.012f, 0.046f, -0.050f), new Vector3(0.070f, 0.028f, 0.004f));
            b.Box(m.Interior, new Vector3(0.044f, 0.046f, -0.050f), new Vector3(0.024f, 0.022f, 0.004f));
        }

        static void InteriorTree(VillageMeshBaker b, Mats m)
        {
            Vector3 o = new Vector3(-0.068f, 0.026f, -0.056f);
            b.Cylinder(m.Bark, o, 0.003f, 0.012f, 7);
            b.Cone(m.Evergreen, o + new Vector3(0f, 0.010f, 0f), 0.016f, 0.022f, 8);
            b.Cone(m.Evergreen, o + new Vector3(0f, 0.024f, 0f), 0.011f, 0.018f, 8);
            b.Star(m.OrnamentGold, o + new Vector3(0f, 0.044f, 0f), 0.0045f, 0.002f, 0.0016f);
            b.Sphere(m.OrnamentRed, o + new Vector3(0.007f, 0.018f, -0.003f), 0.0024f);
            b.Sphere(m.OrnamentGold, o + new Vector3(-0.006f, 0.026f, 0.002f), 0.0022f);
            b.Box(m.Interior, new Vector3(-0.068f, 0.050f, -0.060f), new Vector3(0.026f, 0.024f, 0.003f));
        }

        static void SignBoard(GameObject root, Mats m)
        {
            var post = new GameObject("Live Laugh Love Post");
            post.transform.SetParent(root.transform, false);
            var baker = new VillageMeshBaker();
            baker.Box(m.DarkWood, new Vector3(-0.086f, 0.022f, -0.162f), new Vector3(0.006f, 0.044f, 0.006f));
            baker.Box(m.DarkWood, new Vector3(-0.086f, 0.046f, -0.162f), new Vector3(0.098f, 0.028f, 0.006f));
            baker.Apply(post, "DeniseSignPost");

            Mesh mesh = VillageLook.SignQuad(false);
            var board = new GameObject("Live Laugh Love Sign");
            board.transform.SetParent(root.transform, false);
            board.transform.localPosition = new Vector3(-0.086f, 0.048f, -0.166f);
            board.transform.localRotation = Quaternion.identity;
            board.transform.localScale = new Vector3(0.090f, 0.022f, 1f);
            board.AddComponent<MeshFilter>().sharedMesh = mesh;
            board.AddComponent<MeshRenderer>().sharedMaterial = m.Sign;

            var back = new GameObject("Live Laugh Love Sign Back");
            back.transform.SetParent(root.transform, false);
            back.transform.localPosition = new Vector3(-0.086f, 0.048f, -0.158f);
            back.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            back.transform.localScale = new Vector3(0.090f, 0.022f, 1f);
            back.AddComponent<MeshFilter>().sharedMesh = VillageLook.SignQuad(false);
            back.AddComponent<MeshRenderer>().sharedMaterial = m.Sign;
        }

        static void Window(VillageMeshBaker b, Mats m, Vector3 pos, float w, float h, float yaw, bool treeWindow)
        {
            Quaternion rot = Quaternion.Euler(0f, yaw, 0f);
            Vector3 F(Vector3 local) => pos + rot * local;
            Vector3 S(Vector3 size) => yaw == 0f || Mathf.Abs(yaw) == 180f ? size : new Vector3(size.z, size.y, size.x);
            b.Box(m.Trim, F(Vector3.zero), S(new Vector3(w + 0.010f, h + 0.010f, 0.008f)));
            b.Box(m.StuccoWarm, F(new Vector3(0f, 0f, 0.003f)), S(new Vector3(w + 0.004f, h + 0.004f, 0.010f)));
            b.Box(treeWindow ? m.Interior : m.WarmWindow, F(new Vector3(0f, 0f, -0.004f)), S(new Vector3(w, h, 0.003f)));
            b.Box(m.Glass, F(new Vector3(0f, 0f, -0.006f)), S(new Vector3(w * 0.90f, h * 0.90f, 0.002f)));
            b.Box(m.Trim, F(new Vector3(0f, 0f, -0.007f)), S(new Vector3(0.0024f, h, 0.0024f)));
            b.Box(m.Trim, F(new Vector3(0f, 0f, -0.007f)), S(new Vector3(w, 0.0024f, 0.0024f)));
            b.Box(m.Trim, F(new Vector3(0f, -h * 0.5f - 0.005f, -0.003f)), S(new Vector3(w + 0.014f, 0.005f, 0.012f)));
        }

        static void Door(VillageMeshBaker b, Mats m, Vector3 pos)
        {
            b.Box(m.Trim, pos + new Vector3(0f, 0.026f, 0f), new Vector3(0.034f, 0.052f, 0.008f));
            b.Box(m.Door, pos + new Vector3(0f, 0.024f, -0.003f), new Vector3(0.026f, 0.046f, 0.005f));
            b.Sphere(m.OrnamentGold, pos + new Vector3(0.008f, 0.024f, -0.006f), 0.0022f);
            b.Box(m.WarmWindow, pos + new Vector3(0f, 0.042f, -0.003f), new Vector3(0.016f, 0.010f, 0.002f));
        }

        static void CornerTrim(VillageMeshBaker b, Material trim, float cx, float cz, float w, float d, float y, float h)
        {
            float[] xs = { cx - w * 0.5f, cx + w * 0.5f };
            float[] zs = { cz - d * 0.5f, cz + d * 0.5f };
            foreach (float x in xs)
            {
                foreach (float z in zs)
                    b.Box(trim, new Vector3(x, y + h * 0.5f, z), new Vector3(0.008f, h + 0.002f, 0.008f));
            }
        }

        static void FlowerBed(VillageMeshBaker b, Mats m, Vector3 pos)
        {
            b.Box(m.Stone, pos, new Vector3(0.036f, 0.010f, 0.018f));
            b.Box(m.Lawn, pos + new Vector3(0f, 0.006f, 0f), new Vector3(0.030f, 0.004f, 0.012f));
            PatioShrub(b, m, pos + new Vector3(0f, 0.006f, 0f), 0.007f);
            Bloom(b, m.FlowerPink, pos + new Vector3(-0.009f, 0.008f, 0.002f), 0.0032f);
            Bloom(b, m.FlowerYellow, pos + new Vector3(0.008f, 0.008f, -0.002f), 0.0030f);
            Bloom(b, m.FlowerWhite, pos + new Vector3(0.000f, 0.008f, 0.003f), 0.0028f);
        }

        static void PatioShrub(VillageMeshBaker b, Mats m, Vector3 pos, float radius = 0.010f)
        {
            b.Cylinder(m.Bark, pos, radius * 0.18f, radius * 0.70f, 8);
            b.Sphere(m.Shrub, pos + new Vector3(0f, radius * 0.85f, 0f), radius, 10, 8);
            b.Sphere(m.Snow, pos + new Vector3(0f, radius * 1.35f, 0f), radius * 0.55f, 8, 6);
        }

        static void Bloom(VillageMeshBaker b, Material petal, Vector3 pos, float radius)
        {
            b.Cylinder(petal, pos, radius * 0.18f, radius * 1.4f, 6);
            b.Sphere(petal, pos + new Vector3(0f, radius * 1.5f, 0f), radius, 8, 6);
        }

        static void Chair(VillageMeshBaker b, Mats m, Vector3 pos, float yaw)
        {
            Quaternion rot = Quaternion.Euler(0f, yaw, 0f);
            Vector3 F(Vector3 local) => pos + rot * local;
            b.Box(m.Wood, F(new Vector3(0f, 0.008f, 0f)), new Vector3(0.022f, 0.004f, 0.020f));
            b.Box(m.Leather, F(new Vector3(0f, 0.012f, 0.001f)), new Vector3(0.018f, 0.004f, 0.016f));
            b.Box(m.Wood, F(new Vector3(0f, 0.022f, 0.009f)), new Vector3(0.020f, 0.020f, 0.004f));
        }

        static void Wreath(VillageMeshBaker b, Mats m, Vector3 pos)
        {
            b.Torus(m.Wreath, pos, 0.012f, 0.0032f, Vector3.forward);
            b.Sphere(m.OrnamentRed, pos + new Vector3(0f, -0.009f, -0.002f), 0.0035f);
        }

        static void Garland(VillageMeshBaker b, Mats m, Vector3 pos, float width)
        {
            b.Box(m.Garland, pos, new Vector3(width, 0.006f, 0.006f));
            int n = 6;
            for (int i = 0; i < n; i++)
            {
                float x = -width * 0.5f + width * ((i + 0.5f) / n);
                b.Sphere(m.Lantern, pos + new Vector3(x, -0.005f, -0.002f), 0.0026f, 6, 4);
            }
        }

        static void Lantern(VillageMeshBaker b, Mats m, Vector3 pos)
        {
            b.Box(m.DarkWood, pos, new Vector3(0.007f, 0.012f, 0.007f));
            b.Sphere(m.Lantern, pos + new Vector3(0f, 0.002f, -0.002f), 0.0035f, 6, 4);
        }

        static void Post(VillageMeshBaker b, Material mat, Vector3 basePos, float h)
        {
            b.Cylinder(mat, basePos, 0.0045f, h, 8);
        }

        static void SquarePost(VillageMeshBaker b, Material mat, Vector3 basePos, float h)
        {
            b.Box(mat, basePos + new Vector3(0f, h * 0.5f, 0f), new Vector3(0.010f, h, 0.010f));
            b.Box(mat, basePos + new Vector3(0f, 0.004f, 0f), new Vector3(0.014f, 0.008f, 0.014f));
            b.Box(mat, basePos + new Vector3(0f, h - 0.003f, 0f), new Vector3(0.014f, 0.006f, 0.014f));
        }

        static void AddWarmLights(GameObject root)
        {
            AddPointLight(root, "Porch Warm Light", new Vector3(-0.012f, 0.048f, -0.096f), new Color(1f, 0.80f, 0.50f), 0.42f, 0.070f);
            AddPointLight(root, "Interior Warm Light", new Vector3(-0.020f, 0.046f, 0.000f), new Color(1f, 0.82f, 0.54f), 0.48f, 0.052f);
            AddPointLight(root, "Nativity Glow", new Vector3(-0.086f, 0.034f, -0.128f), new Color(1f, 0.86f, 0.58f), 0.54f, 0.042f);
            AddPointLight(root, "Yard Fill Light", new Vector3(-0.040f, 0.040f, -0.120f), new Color(1f, 0.78f, 0.50f), 0.32f, 0.060f);
        }

        static void AddPointLight(GameObject root, string name, Vector3 localPos, Color color, float intensity, float range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = localPos;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
            light.renderMode = LightRenderMode.ForcePixel;
        }

        static Material Lit(string name, Color color, float metallic, float smoothness, Texture albedo = null, Texture normal = null)
        {
            var mat = SnowGlobeAssetFactory.CreateLit(name, color, metallic, smoothness, albedo);
            if (normal != null)
            {
                mat.EnableKeyword("_NORMALMAP");
                mat.SetTexture("_BumpMap", normal);
                mat.SetFloat("_BumpScale", 1f);
            }

            return SaveMat(mat, name);
        }

        static Material Emissive(string name, Color baseColor, Color emission)
        {
            var mat = SnowGlobeAssetFactory.CreateLit(name, baseColor, 0.05f, 0.55f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emission);
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            return SaveMat(mat, name);
        }

        static Material Transparent(string name, Color color, float smoothness)
        {
            var mat = SnowGlobeAssetFactory.CreateLit(name, color, 0.08f, smoothness);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.renderQueue = 3000;
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            return SaveMat(mat, name);
        }

        static Material UnlitSign(string name, Texture2D tex)
        {
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            var mat = new Material(shader) { name = name };
            mat.SetColor("_BaseColor", Color.white);
            mat.SetTexture("_BaseMap", tex);
            mat.SetFloat("_Cull", 2f);
            mat.doubleSidedGI = false;
            return SaveMat(mat, name);
        }

        static Material SaveMat(Material mat, string name)
        {
            string path = $"Assets/Materials/Village/{name}.mat";
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
            {
                existing.CopyPropertiesFromMaterial(mat);
                existing.shader = mat.shader;
                EditorUtility.SetDirty(existing);
                Object.DestroyImmediate(mat);
                return existing;
            }

            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        static Material Load(string path)
        {
            return AssetDatabase.LoadAssetAtPath<Material>(path);
        }

        static Texture2D SaveTex(Texture2D tex, string name, bool srgb)
        {
            string path = $"Assets/Textures/Village/{name}.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.sRGBTexture = srgb;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = 512;
            importer.textureCompression = TextureImporterCompression.Compressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static Texture2D SaveNormal(Texture2D height, string name, float strength)
        {
            int w = height.width;
            int h = height.height;
            var nrm = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float l = height.GetPixel((x - 1 + w) % w, y).r;
                    float r = height.GetPixel((x + 1) % w, y).r;
                    float d = height.GetPixel(x, (y - 1 + h) % h).r;
                    float u = height.GetPixel(x, (y + 1) % h).r;
                    Vector3 n = new Vector3((l - r) * strength, (d - u) * strength, 1f).normalized;
                    nrm.SetPixel(x, y, new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f));
                }
            }

            nrm.Apply();
            Object.DestroyImmediate(height);
            string path = $"Assets/Textures/Village/{name}.png";
            File.WriteAllBytes(path, nrm.EncodeToPNG());
            Object.DestroyImmediate(nrm);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.sRGBTexture = false;
            importer.textureType = TextureImporterType.NormalMap;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.maxTextureSize = 512;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static Texture2D SignTexture()
        {
            const int w = 512;
            const int h = 128;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color plate = new Color(0.93f, 0.88f, 0.78f);
            Color ink = new Color(0.38f, 0.24f, 0.16f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float edge = Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y));
                    Color c = plate;
                    if (edge < 6) c = ink;
                    tex.SetPixel(x, y, c);
                }
            }

            DrawWords(tex, ink);
            tex.Apply();
            string path = "Assets/Textures/Village/SignLiveLaughLove.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.sRGBTexture = true;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = 512;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static void DrawWords(Texture2D tex, Color ink)
        {
            DrawWord(tex, "LIVE", 28, 40, ink);
            DrawWord(tex, "LAUGH", 168, 40, ink);
            DrawWord(tex, "LOVE", 348, 40, ink);
        }

        static void DrawWord(Texture2D tex, string word, int x, int y, Color ink)
        {
            for (int i = 0; i < word.Length; i++)
                DrawLetter(tex, word[i], x + i * 28, y, ink);
        }

        static void DrawLetter(Texture2D tex, char c, int x, int y, Color ink)
        {
            void P(int px, int py)
            {
                for (int oy = 0; oy < 4; oy++)
                for (int ox = 0; ox < 4; ox++)
                {
                    int sx = x + px * 4 + ox;
                    int sy = y + py * 4 + oy;
                    if (sx >= 0 && sy >= 0 && sx < tex.width && sy < tex.height)
                        tex.SetPixel(sx, sy, ink);
                }
            }

            string[] rows = Letter(c);
            for (int row = 0; row < rows.Length; row++)
            {
                for (int col = 0; col < rows[row].Length; col++)
                {
                    if (rows[row][col] == '1')
                        P(col, 6 - row);
                }
            }
        }

        static string[] Letter(char c)
        {
            switch (c)
            {
                case 'L': return new[] { "10000", "10000", "10000", "10000", "10000", "10000", "11111" };
                case 'I': return new[] { "11111", "00100", "00100", "00100", "00100", "00100", "11111" };
                case 'V': return new[] { "10001", "10001", "10001", "10001", "01010", "01010", "00100" };
                case 'E': return new[] { "11111", "10000", "10000", "11110", "10000", "10000", "11111" };
                case 'A': return new[] { "01110", "10001", "10001", "11111", "10001", "10001", "10001" };
                case 'U': return new[] { "10001", "10001", "10001", "10001", "10001", "10001", "01110" };
                case 'G': return new[] { "01110", "10001", "10000", "10111", "10001", "10001", "01110" };
                case 'H': return new[] { "10001", "10001", "10001", "11111", "10001", "10001", "10001" };
                case 'O': return new[] { "01110", "10001", "10001", "10001", "10001", "10001", "01110" };
                default: return new[] { "00000", "00000", "00000", "00000", "00000", "00000", "00000" };
            }
        }

        static Texture2D StuccoAlbedo(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.07f, y * 0.07f);
                float n2 = Mathf.PerlinNoise(x * 0.23f + 8f, y * 0.23f + 3f);
                float v = 0.78f + n * 0.14f + n2 * 0.06f;
                tex.SetPixel(x, y, new Color(v, v * 0.96f, v * 0.88f));
            }

            tex.Apply();
            return tex;
        }

        static Texture2D StuccoHeight(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.18f, y * 0.18f);
                tex.SetPixel(x, y, new Color(n, n, n));
            }

            tex.Apply();
            return tex;
        }

        static Texture2D TileAlbedo(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                int row = y / 18;
                int col = (x + (row % 2) * 10) / 20;
                float n = Mathf.PerlinNoise(col * 0.7f, row * 0.7f);
                Color c = Color.Lerp(new Color(0.48f, 0.24f, 0.16f), new Color(0.68f, 0.38f, 0.22f), n);
                if (y % 18 < 2 || (x + (row % 2) * 10) % 20 < 2)
                    c *= 0.72f;
                tex.SetPixel(x, y, c);
            }

            tex.Apply();
            return tex;
        }

        static Texture2D TileHeight(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                int row = y / 18;
                float edge = ((y % 18) < 2 || ((x + (row % 2) * 10) % 20) < 2) ? 0.25f : 0.7f;
                tex.SetPixel(x, y, new Color(edge, edge, edge));
            }

            tex.Apply();
            return tex;
        }

        static Texture2D Pavers(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.05f, y * 0.05f);
                Color c = Color.Lerp(new Color(0.62f, 0.54f, 0.42f), new Color(0.78f, 0.70f, 0.56f), n);
                if (x % 32 < 2 || y % 24 < 2)
                    c *= 0.78f;
                tex.SetPixel(x, y, c);
            }

            tex.Apply();
            return tex;
        }

        static Texture2D PaversHeight(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float v = (x % 32 < 2 || y % 24 < 2) ? 0.2f : 0.7f;
                tex.SetPixel(x, y, new Color(v, v, v));
            }

            tex.Apply();
            return tex;
        }

        static Texture2D Grain(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.03f, y * 0.18f);
                Color c = Color.Lerp(new Color(0.40f, 0.24f, 0.12f), new Color(0.62f, 0.42f, 0.22f), n);
                tex.SetPixel(x, y, c);
            }

            tex.Apply();
            return tex;
        }

        static Texture2D GrainHeight(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.04f, y * 0.22f);
                tex.SetPixel(x, y, new Color(n, n, n));
            }

            tex.Apply();
            return tex;
        }

        static Texture2D Concrete(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.09f, y * 0.09f);
                float v = 0.48f + n * 0.12f;
                tex.SetPixel(x, y, new Color(v, v, v * 0.98f));
            }

            tex.Apply();
            return tex;
        }

        static Texture2D LawnAlbedo(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.08f, y * 0.08f);
                Color c = Color.Lerp(new Color(0.72f, 0.76f, 0.70f), new Color(0.86f, 0.88f, 0.82f), n);
                tex.SetPixel(x, y, c);
            }

            tex.Apply();
            return tex;
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;
            string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
            string name = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
                EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}
