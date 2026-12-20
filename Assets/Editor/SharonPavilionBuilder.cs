using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Architectural benchmark rebuild for Sharon Brooks's Hawaiian pavilion only.
    /// </summary>
    public static class SharonPavilionBuilder
    {
        public class Mats
        {
            public Material Koa;
            public Material KoaPost;
            public Material KoaDark;
            public Material Deck;
            public Material Soffit;
            public Material Roof;
            public Material Fascia;
            public Material Lava;
            public Material Plaster;
            public Material Glass;
            public Material WarmGlass;
            public Material InteriorGlow;
            public Material Snow;
            public Material PalmBark;
            public Material PalmLeaf;
            public Material Books;
            public Material Leather;
            public Material Gold;
            public Material FlowerPink;
            public Material FlowerYellow;
            public Material FlowerWhite;
            public Material Garland;
            public Material Lantern;
            public Material WhiteTrim;
            public Material Rug;
        }

        public static Mats CreateMaterials()
        {
            EnsureFolder("Assets/Materials/Village");
            EnsureFolder("Assets/Textures/Village");

            var koaTex = SaveTex(Grain(512, new Color(0.34f, 0.18f, 0.08f), new Color(0.58f, 0.34f, 0.16f), false), "SharonKoaAlbedo");
            var koaN = SaveNormal(GrainHeight(512, false), "SharonKoaNormal", 1.45f);
            var postTex = SaveTex(Grain(512, new Color(0.32f, 0.17f, 0.08f), new Color(0.56f, 0.33f, 0.15f), true), "SharonKoaPostAlbedo");
            var postN = SaveNormal(GrainHeight(512, true), "SharonKoaPostNormal", 1.35f);
            var deckTex = SaveTex(Plank(512, new Color(0.40f, 0.24f, 0.11f), new Color(0.62f, 0.40f, 0.20f)), "SharonDeckAlbedo");
            var deckN = SaveNormal(PlankHeight(512), "SharonDeckNormal", 1.7f);
            var roofTex = SaveTex(Shake(512, true), "SharonRoofAlbedo");
            var roofN = SaveNormal(ShakeHeight(512), "SharonRoofNormal", 1.9f);
            var lavaTex = SaveTex(Lava(512), "SharonLavaAlbedo");
            var lavaN = SaveNormal(LavaHeight(512), "SharonLavaNormal", 1.55f);
            var leafTex = SaveTex(Leaf(512), "SharonPalmLeafAlbedo");
            var leafN = SaveNormal(LeafHeight(512), "SharonPalmLeafNormal", 1.8f);
            var barkTex = SaveTex(Grain(512, new Color(0.28f, 0.18f, 0.10f), new Color(0.50f, 0.34f, 0.18f), true), "SharonPalmBarkAlbedo");
            var barkN = SaveNormal(GrainHeight(512, true), "SharonPalmBarkNormal", 2.2f);
            var snowTex = SaveTex(SnowSurface(512), "SharonSnowAlbedo");
            var snowN = SaveNormal(SnowHeight(512), "SharonSnowNormal", 1.6f);

            return new Mats
            {
                Koa = Lit("SharonKoa", new Color(0.94f, 0.78f, 0.56f), 0.03f, 0.32f, koaTex, koaN),
                KoaPost = Lit("SharonKoaPost", new Color(0.92f, 0.76f, 0.54f), 0.03f, 0.30f, postTex, postN),
                KoaDark = Lit("SharonKoaDark", new Color(0.42f, 0.24f, 0.13f), 0.04f, 0.24f, koaTex, koaN),
                Deck = Lit("SharonDeck", new Color(0.96f, 0.82f, 0.60f), 0.02f, 0.26f, deckTex, deckN),
                Soffit = Lit("SharonSoffit", new Color(0.70f, 0.48f, 0.28f), 0.02f, 0.22f, koaTex, koaN),
                Roof = Lit("SharonRoof", new Color(0.78f, 0.62f, 0.46f), 0.02f, 0.12f, roofTex, roofN),
                Fascia = Lit("SharonFascia", new Color(0.46f, 0.28f, 0.15f), 0.03f, 0.26f, koaTex, koaN),
                Lava = Lit("SharonLava", new Color(0.62f, 0.58f, 0.54f), 0.04f, 0.16f, lavaTex, lavaN),
                Plaster = Lit("SharonPlaster", new Color(0.88f, 0.82f, 0.72f), 0.01f, 0.20f, lavaTex, lavaN),
                Glass = Transparent("SharonGlass", new Color(0.62f, 0.78f, 0.82f, 0.28f), 0.92f),
                WarmGlass = Emissive("SharonWarmGlass", new Color(1f, 0.84f, 0.52f), new Color(1.28f, 0.80f, 0.30f)),
                InteriorGlow = Emissive("SharonInteriorGlow", new Color(1f, 0.82f, 0.50f), new Color(1.65f, 1.00f, 0.34f)),
                Snow = Lit("SharonSnow", new Color(0.96f, 0.97f, 0.99f), 0.01f, 0.28f, snowTex, snowN),
                PalmBark = Lit("SharonPalmBark", new Color(0.72f, 0.54f, 0.34f), 0.02f, 0.20f, barkTex, barkN),
                PalmLeaf = Lit("SharonPalmLeaf", new Color(0.42f, 0.70f, 0.32f), 0.01f, 0.26f, leafTex, leafN),
                Books = Emissive("SharonBooks", new Color(0.74f, 0.40f, 0.26f), new Color(0.42f, 0.22f, 0.10f)),
                Leather = Emissive("SharonLeatherWarm", new Color(0.40f, 0.22f, 0.12f), new Color(0.18f, 0.09f, 0.04f)),
                Gold = LoadExisting("Assets/Materials/AntiqueGold.mat") ?? Lit("SharonGold", new Color(0.83f, 0.66f, 0.28f), 1f, 0.86f),
                FlowerPink = LoadExisting("Assets/Materials/Village/VillageFlowerPink.mat") ?? Lit("SharonFlowerPink", new Color(0.86f, 0.32f, 0.48f), 0.02f, 0.40f),
                FlowerYellow = LoadExisting("Assets/Materials/Village/VillageFlowerYellow.mat") ?? Lit("SharonFlowerYellow", new Color(0.92f, 0.74f, 0.18f), 0.02f, 0.40f),
                FlowerWhite = LoadExisting("Assets/Materials/Village/VillageFlowerWhite.mat") ?? Lit("SharonFlowerWhite", new Color(0.94f, 0.92f, 0.86f), 0.02f, 0.42f),
                Garland = LoadExisting("Assets/Materials/Village/VillageGarland.mat") ?? Lit("SharonGarland", new Color(0.08f, 0.28f, 0.12f), 0.02f, 0.28f),
                Lantern = LoadExisting("Assets/Materials/Village/VillageLantern.mat") ?? Emissive("SharonLantern", new Color(1f, 0.82f, 0.46f), new Color(3.6f, 2.1f, 0.7f)),
                WhiteTrim = LoadExisting("Assets/Materials/Village/VillageWhiteTrim.mat") ?? Lit("SharonWhiteTrim", new Color(0.94f, 0.93f, 0.90f), 0.04f, 0.42f),
                Rug = Lit("SharonRug", new Color(0.42f, 0.16f, 0.14f), 0.04f, 0.24f)
            };
        }

        public static GameObject BuildResidence(Mats m)
        {
            var root = new GameObject("BrooksSharon");
            var b = new VillageMeshBaker();

            const float deckW = 0.252f;
            const float deckD = 0.188f;
            const float deckTop = 0.030f;
            const float plateY = 0.086f;
            const float postH = plateY - deckTop;
            const float wallH = 0.050f;

            BuildFoundation(b, m, deckW, deckD);
            BuildDeck(b, m, deckW, deckD, deckTop);
            BuildPostsAndPlates(b, m, deckW, deckD, deckTop, postH, plateY);
            BuildWallsAndInterior(b, m, deckTop, wallH, plateY);
            BuildRoof(b, m, plateY);
            BuildLanaiDetails(b, m, deckW, deckD, deckTop, plateY);
            BuildSteps(b, m, deckTop);

            b.Apply(root, "Sharon");
            AddWarmLights(root);
            return root;
        }

        public static GameObject BuildPalm(Mats m)
        {
            var root = new GameObject("PalmTree");
            var b = new VillageMeshBaker();
            Vector3 prev = Vector3.zero;
            float prevR = 0.0115f;
            for (int i = 1; i <= 8; i++)
            {
                float t = i / 8f;
                Vector3 next = new Vector3(Mathf.Sin(t * 1.4f) * 0.010f, t * 0.132f, t * 0.004f);
                float r = Mathf.Lerp(0.0115f, 0.0054f, t);
                b.CylinderBetween(m.PalmBark, prev, next, prevR, r, 9);
                if (i % 2 == 0)
                    b.Cylinder(m.PalmBark, next + Vector3.down * 0.004f, r + 0.0012f, 0.0035f, 8);
                prev = next;
                prevR = r;
            }

            Vector3 crown = prev;
            b.Sphere(m.PalmBark, crown + new Vector3(0f, -0.006f, 0f), 0.008f, 8, 6);
            for (int i = 0; i < 11; i++)
            {
                float a = i / 11f * 360f + 6f + (i % 2) * 4f;
                float droop = 0.030f + (i % 4) * 0.005f;
                float len = 0.074f + (i % 3) * 0.007f;
                Quaternion rot = Quaternion.Euler(14f + (i % 3) * 6f, a, (i % 2 == 0) ? 6f : -5f);
                b.LeafletFrond(m.PalmLeaf, crown, len, droop, rot, 11);
            }

            b.Sphere(m.PalmBark, crown + new Vector3(0.006f, -0.010f, 0.004f), 0.005f);
            b.Sphere(m.PalmBark, crown + new Vector3(-0.005f, -0.012f, -0.003f), 0.0045f);
            b.Apply(root, "Palm");
            return root;
        }

        public static GameObject BuildTropicalTree(Mats m)
        {
            var root = new GameObject("TropicalChristmasTree");
            var b = new VillageMeshBaker();
            b.Cylinder(m.PalmBark, Vector3.zero, 0.0065f, 0.058f, 8);
            for (int layer = 0; layer < 3; layer++)
            {
                float y = 0.040f + layer * 0.022f;
                float len = 0.052f - layer * 0.010f;
                for (int i = 0; i < 6; i++)
                {
                    float a = i / 6f * 360f + layer * 14f;
                    b.LeafletFrond(m.PalmLeaf, new Vector3(0f, y, 0f), len, 0.018f, Quaternion.Euler(24f, a, 0f), 6);
                }
            }

            b.Sphere(m.FlowerPink, new Vector3(0.016f, 0.078f, 0.008f), 0.005f);
            b.Sphere(m.FlowerYellow, new Vector3(-0.014f, 0.068f, -0.010f), 0.0045f);
            b.Sphere(m.FlowerWhite, new Vector3(0.008f, 0.062f, -0.014f), 0.004f);
            b.Sphere(m.Gold, new Vector3(-0.010f, 0.086f, 0.012f), 0.0045f);
            b.Sphere(m.Lantern, new Vector3(0.012f, 0.056f, 0.014f), 0.0032f);
            b.Star(m.Gold, new Vector3(0f, 0.118f, 0f), 0.011f, 0.005f, 0.0035f);
            b.Apply(root, "TropicalTree");
            return root;
        }

        static void BuildFoundation(VillageMeshBaker b, Mats m, float deckW, float deckD)
        {
            float[] xs = { -deckW * 0.42f, 0f, deckW * 0.42f };
            float[] zs = { -deckD * 0.40f, deckD * 0.40f };
            int pier = 0;
            foreach (float x in xs)
            {
                foreach (float z in zs)
                {
                    float yaw = (pier % 2 == 0) ? 7f : -6f;
                    float ox = ((pier % 3) - 1) * 0.0012f;
                    Quaternion rot = Quaternion.Euler(0f, yaw, 0f);
                    b.OrientedBox(m.Lava, new Vector3(x + ox, 0.0055f, z), new Vector3(0.024f, 0.011f, 0.023f), rot);
                    b.OrientedBox(m.Lava, new Vector3(x - ox * 0.6f, 0.0135f, z + ox), new Vector3(0.020f, 0.007f, 0.019f), Quaternion.Euler(0f, -yaw, 0f));
                    b.Box(m.Lava, new Vector3(x, 0.0185f, z), new Vector3(0.017f, 0.004f, 0.017f));
                    pier++;
                }
            }

            b.Box(m.Lava, new Vector3(0f, 0.006f, 0f), new Vector3(deckW * 0.92f, 0.008f, deckD * 0.88f));
        }

        static void BuildDeck(VillageMeshBaker b, Mats m, float deckW, float deckD, float deckTop)
        {
            int planks = 18;
            float plankD = deckD / planks;
            for (int i = 0; i < planks; i++)
            {
                float z = -deckD * 0.5f + plankD * (i + 0.5f);
                Material mat = (i % 3 == 0) ? m.Koa : m.Deck;
                float lift = (i % 4 == 0) ? 0.0004f : 0f;
                b.Box(mat, new Vector3(0f, deckTop - 0.0036f + lift, z), new Vector3(deckW - 0.002f, 0.0072f, plankD * 0.86f));
            }

            for (int i = -2; i <= 2; i++)
            {
                float x = i * deckW * 0.20f;
                b.Box(m.KoaDark, new Vector3(x, deckTop - 0.010f, 0f), new Vector3(0.006f, 0.006f, deckD * 0.96f));
            }

            b.Box(m.Fascia, new Vector3(0f, deckTop - 0.010f, -deckD * 0.5f - 0.001f), new Vector3(deckW + 0.010f, 0.014f, 0.007f));
            b.Box(m.Fascia, new Vector3(0f, deckTop - 0.010f, deckD * 0.5f + 0.001f), new Vector3(deckW + 0.010f, 0.014f, 0.007f));
            b.Box(m.Fascia, new Vector3(-deckW * 0.5f - 0.001f, deckTop - 0.010f, 0f), new Vector3(0.007f, 0.014f, deckD + 0.004f));
            b.Box(m.Fascia, new Vector3(deckW * 0.5f + 0.001f, deckTop - 0.010f, 0f), new Vector3(0.007f, 0.014f, deckD + 0.004f));
            b.Box(m.Koa, new Vector3(0f, deckTop - 0.0012f, -deckD * 0.5f - 0.003f), new Vector3(deckW + 0.008f, 0.0032f, 0.006f));
        }

        static void BuildPostsAndPlates(VillageMeshBaker b, Mats m, float deckW, float deckD, float deckTop, float postH, float plateY)
        {
            float x = deckW * 0.46f;
            float zF = -deckD * 0.46f;
            float zB = deckD * 0.46f;
            float[] xs = { -x, -x * 0.34f, x * 0.34f, x };
            float[] zs = { zF, 0f, zB };

            foreach (float px in xs)
            {
                Post(b, m, new Vector3(px, deckTop, zF), postH);
                Post(b, m, new Vector3(px, deckTop, zB), postH);
            }

            Post(b, m, new Vector3(-x, deckTop, 0f), postH);
            Post(b, m, new Vector3(x, deckTop, 0f), postH);

            b.Box(m.KoaDark, new Vector3(0f, plateY + 0.005f, zF), new Vector3(deckW * 0.98f, 0.010f, 0.012f));
            b.Box(m.KoaDark, new Vector3(0f, plateY + 0.005f, zB), new Vector3(deckW * 0.98f, 0.010f, 0.012f));
            b.Box(m.KoaDark, new Vector3(-x, plateY + 0.005f, 0f), new Vector3(0.012f, 0.010f, deckD * 0.98f));
            b.Box(m.KoaDark, new Vector3(x, plateY + 0.005f, 0f), new Vector3(0.012f, 0.010f, deckD * 0.98f));
            b.Box(m.Koa, new Vector3(0f, plateY - 0.001f, zF), new Vector3(deckW * 0.94f, 0.004f, 0.008f));
            b.Box(m.Koa, new Vector3(0f, plateY - 0.001f, zB), new Vector3(deckW * 0.94f, 0.004f, 0.008f));
            b.Box(m.Koa, new Vector3(0f, plateY + 0.004f, 0f), new Vector3(deckW * 0.90f, 0.007f, 0.009f));

            foreach (float px in xs)
            {
                b.Box(m.KoaDark, new Vector3(px, plateY - 0.012f, zF + 0.012f), new Vector3(0.018f, 0.008f, 0.018f));
                b.Box(m.KoaDark, new Vector3(px, plateY - 0.012f, zB - 0.012f), new Vector3(0.018f, 0.008f, 0.018f));
                b.Box(m.Koa, new Vector3(px, plateY - 0.006f, zF + 0.008f), new Vector3(0.010f, 0.010f, 0.010f));
                b.Box(m.Koa, new Vector3(px, plateY - 0.006f, zB - 0.008f), new Vector3(0.010f, 0.010f, 0.010f));
            }
        }

        static void BuildWallsAndInterior(VillageMeshBaker b, Mats m, float deckTop, float wallH, float plateY)
        {
            float wallY = deckTop + wallH * 0.5f;
            b.Box(m.Koa, new Vector3(0f, wallY, 0.078f), new Vector3(0.196f, wallH, 0.012f));
            Siding(b, m.KoaDark, 0.196f, deckTop, wallH, 0.085f);

            b.Box(m.Koa, new Vector3(-0.098f, wallY, 0.028f), new Vector3(0.012f, wallH, 0.100f));
            b.Box(m.Koa, new Vector3(0.098f, wallY, 0.028f), new Vector3(0.012f, wallH, 0.100f));
            BuildEntrance(b, m, deckTop, wallH, plateY);
            b.Box(m.Deck, new Vector3(0f, deckTop + 0.0015f, 0.028f), new Vector3(0.186f, 0.003f, 0.100f));
            b.Box(m.Rug, new Vector3(0.010f, deckTop + 0.0035f, 0.022f), new Vector3(0.070f, 0.002f, 0.048f));

            WindowBay(b, m, new Vector3(-0.104f, deckTop + 0.028f, 0.028f), 0.034f, 0.028f, 90f);
            WindowBay(b, m, new Vector3(0.104f, deckTop + 0.028f, 0.028f), 0.034f, 0.028f, -90f);
            WindowBay(b, m, new Vector3(0.046f, deckTop + 0.028f, 0.084f), 0.032f, 0.026f, 180f);

            b.Box(m.KoaDark, new Vector3(-0.048f, deckTop + 0.028f, 0.070f), new Vector3(0.062f, 0.052f, 0.012f));
            b.Box(m.Koa, new Vector3(-0.048f, deckTop + 0.028f, 0.064f), new Vector3(0.058f, 0.048f, 0.004f));
            for (int row = 0; row < 2; row++)
            {
                float y = deckTop + 0.014f + row * 0.022f;
                for (int i = 0; i < 7; i++)
                {
                    float x = -0.072f + i * 0.008f;
                    Material book = (i + row) % 3 == 0 ? m.Leather : m.Books;
                    float h = 0.020f + ((i + row) % 3) * 0.003f;
                    b.Box(book, new Vector3(x, y + h * 0.5f, 0.058f), new Vector3(0.0072f, h, 0.010f));
                }
            }

            b.Box(m.Koa, new Vector3(0.028f, deckTop + 0.012f, 0.018f), new Vector3(0.046f, 0.006f, 0.024f));
            b.Box(m.KoaDark, new Vector3(0.010f, deckTop + 0.006f, 0.018f), new Vector3(0.006f, 0.012f, 0.006f));
            b.Box(m.KoaDark, new Vector3(0.046f, deckTop + 0.006f, 0.018f), new Vector3(0.006f, 0.012f, 0.006f));
            b.Box(m.Leather, new Vector3(0.028f, deckTop + 0.016f, 0.018f), new Vector3(0.016f, 0.002f, 0.012f));
            b.Box(m.KoaDark, new Vector3(0.028f, deckTop + 0.010f, -0.002f), new Vector3(0.016f, 0.016f, 0.012f));
            b.Cylinder(m.KoaDark, new Vector3(0.028f, deckTop + 0.016f, 0.034f), 0.003f, 0.018f, 6);
            b.Sphere(m.InteriorGlow, new Vector3(0.028f, deckTop + 0.036f, 0.034f), 0.0065f, 7, 5);
            b.Sphere(m.InteriorGlow, new Vector3(-0.048f, deckTop + 0.040f, 0.052f), 0.0055f, 7, 5);

            b.Box(m.Soffit, new Vector3(0f, plateY - 0.002f, 0.010f), new Vector3(0.206f, 0.004f, 0.148f));
            b.Box(m.InteriorGlow, new Vector3(-0.020f, plateY - 0.008f, 0.018f), new Vector3(0.022f, 0.006f, 0.022f));
            b.Box(m.InteriorGlow, new Vector3(0.028f, plateY - 0.008f, 0.022f), new Vector3(0.016f, 0.005f, 0.016f));
        }

        static void BuildRoof(VillageMeshBaker b, Mats m, float plateY)
        {
            const float width = 0.252f;
            const float depth = 0.188f;
            const float rise = 0.048f;
            const float overhang = 0.030f;
            const float thickness = 0.012f;
            const float fascia = 0.010f;

            b.ThickHipOuter(m.Roof, width, depth, plateY + 0.008f, rise, overhang, thickness, fascia);
            b.ThickHipSoffit(m.Soffit, width, depth, plateY + 0.008f, rise, overhang, thickness, fascia);
            BuildRoofShakes(b, m, plateY, width, depth, rise, overhang);
            BuildEaveShakes(b, m, plateY, width, depth, overhang);
            BuildSoffitBoards(b, m, plateY, width, depth, overhang);
            b.Box(m.Fascia, new Vector3(0f, plateY + 0.008f + rise + 0.004f, 0f), new Vector3(0.098f, 0.008f, 0.016f));
            b.Box(m.KoaDark, new Vector3(0f, plateY + 0.008f + rise + 0.001f, 0f), new Vector3(0.090f, 0.004f, 0.010f));
            float eaveZ = depth * 0.5f + overhang;
            b.Box(m.Fascia, new Vector3(0f, plateY + 0.003f, -eaveZ + 0.003f), new Vector3(width + overhang * 2f + 0.006f, 0.012f, 0.010f));
            b.Box(m.Fascia, new Vector3(0f, plateY + 0.003f, eaveZ - 0.003f), new Vector3(width + overhang * 2f + 0.006f, 0.012f, 0.010f));
            b.Box(m.Fascia, new Vector3(-width * 0.5f - overhang + 0.003f, plateY + 0.003f, 0f), new Vector3(0.010f, 0.012f, depth + overhang * 2f));
            b.Box(m.Fascia, new Vector3(width * 0.5f + overhang - 0.003f, plateY + 0.003f, 0f), new Vector3(0.010f, 0.012f, depth + overhang * 2f));
            b.Box(m.KoaDark, new Vector3(0f, plateY - 0.004f, -eaveZ + 0.002f), new Vector3(width + overhang * 2f + 0.004f, 0.003f, 0.006f));
            b.Box(m.KoaDark, new Vector3(0f, plateY - 0.004f, eaveZ - 0.002f), new Vector3(width + overhang * 2f + 0.004f, 0.003f, 0.006f));
            BuildRoofSnow(b, m, plateY, rise);

            float hw = width * 0.5f + overhang - 0.004f;
            float hd = depth * 0.5f + overhang - 0.004f;
            for (int i = -3; i <= 3; i++)
            {
                float x = i * 0.032f;
                b.Box(m.KoaDark, new Vector3(x, plateY + 0.002f, -hd + 0.010f), new Vector3(0.006f, 0.006f, 0.022f));
                b.Box(m.KoaDark, new Vector3(x, plateY + 0.002f, hd - 0.010f), new Vector3(0.006f, 0.006f, 0.022f));
            }

            for (int i = -2; i <= 2; i++)
            {
                float z = i * 0.030f;
                b.Box(m.KoaDark, new Vector3(-hw + 0.010f, plateY + 0.002f, z), new Vector3(0.022f, 0.006f, 0.006f));
                b.Box(m.KoaDark, new Vector3(hw - 0.010f, plateY + 0.002f, z), new Vector3(0.022f, 0.006f, 0.006f));
            }
        }

        static void BuildLanaiDetails(VillageMeshBaker b, Mats m, float deckW, float deckD, float deckTop, float plateY)
        {
            float zF = -deckD * 0.50f + 0.004f;
            HawaiianRailing(b, m, new Vector3(-deckW * 0.46f, deckTop, zF), new Vector3(-0.028f, deckTop, zF));
            HawaiianRailing(b, m, new Vector3(0.028f, deckTop, zF), new Vector3(deckW * 0.46f, deckTop, zF));
            HawaiianRailing(b, m, new Vector3(-deckW * 0.50f + 0.004f, deckTop, zF), new Vector3(-deckW * 0.50f + 0.004f, deckTop, deckD * 0.18f));
            HawaiianRailing(b, m, new Vector3(deckW * 0.50f - 0.004f, deckTop, zF), new Vector3(deckW * 0.50f - 0.004f, deckTop, deckD * 0.18f));

            Lantern(b, m, new Vector3(-0.086f, plateY - 0.016f, zF + 0.006f));
            Lantern(b, m, new Vector3(0.086f, plateY - 0.016f, zF + 0.006f));
            Lantern(b, m, new Vector3(-0.086f, plateY - 0.016f, 0.070f));
            Lantern(b, m, new Vector3(0.086f, plateY - 0.016f, 0.070f));

            b.Box(m.Garland, new Vector3(0f, plateY - 0.006f, zF + 0.002f), new Vector3(0.168f, 0.005f, 0.005f));
            for (int i = 0; i < 7; i++)
            {
                float x = -0.072f + i * 0.024f;
                Material flower = i % 3 == 0 ? m.FlowerPink : (i % 3 == 1 ? m.FlowerYellow : m.FlowerWhite);
                b.Sphere(flower, new Vector3(x, plateY - 0.012f, zF), 0.004f, 6, 4);
            }

            b.Torus(m.Garland, new Vector3(0.086f, deckTop + 0.034f, zF + 0.008f), 0.010f, 0.0028f, Vector3.forward);
            b.Sphere(m.FlowerPink, new Vector3(0.086f, deckTop + 0.026f, zF + 0.006f), 0.0035f);

            // Keep tropical beds at the rear corners, clear of the lanai stairs and inspection sightline.
            FlowerBed(b, m, new Vector3(-0.142f, 0.010f, 0.086f));
            FlowerBed(b, m, new Vector3(0.142f, 0.010f, 0.082f));
            DressHawaiianLanai(b, m, deckTop, plateY, zF);
        }

        static void DressHawaiianLanai(VillageMeshBaker b, Mats m, float deckTop, float plateY, float zF)
        {
            // Lei over the open lanai, extra plumeria, and a pair of lounge chairs so the house reads as Hawaii, not a generic cabin.
            b.Torus(m.FlowerPink, new Vector3(0f, plateY - 0.018f, zF + 0.004f), 0.018f, 0.0032f, Vector3.forward);
            b.Sphere(m.FlowerYellow, new Vector3(-0.012f, plateY - 0.028f, zF + 0.002f), 0.004f, 6, 4);
            b.Sphere(m.FlowerWhite, new Vector3(0.012f, plateY - 0.028f, zF + 0.002f), 0.004f, 6, 4);
            LoungeChair(b, m, new Vector3(-0.062f, deckTop, -0.018f), 18f);
            LoungeChair(b, m, new Vector3(0.064f, deckTop, -0.012f), -16f);
            b.Cylinder(m.Koa, new Vector3(0.002f, deckTop, -0.028f), 0.010f, 0.012f, 10);
            b.Sphere(m.FlowerPink, new Vector3(0.002f, deckTop + 0.016f, -0.028f), 0.005f, 6, 4);
            FlowerBed(b, m, new Vector3(-0.128f, 0.010f, -0.070f));
            FlowerBed(b, m, new Vector3(0.130f, 0.010f, -0.066f));
        }

        static void LoungeChair(VillageMeshBaker b, Mats m, Vector3 pos, float yaw)
        {
            Quaternion rot = Quaternion.Euler(0f, yaw, 0f);
            Vector3 F(Vector3 local) => pos + rot * local;
            b.Box(m.KoaDark, F(new Vector3(0f, 0.008f, 0f)), new Vector3(0.028f, 0.006f, 0.046f));
            b.Box(m.Rug, F(new Vector3(0f, 0.012f, 0.002f)), new Vector3(0.024f, 0.003f, 0.040f));
            b.Box(m.Koa, F(new Vector3(0f, 0.022f, 0.018f)), new Vector3(0.026f, 0.022f, 0.006f));
            b.Box(m.KoaDark, F(new Vector3(-0.012f, 0.004f, -0.016f)), new Vector3(0.004f, 0.008f, 0.004f));
            b.Box(m.KoaDark, F(new Vector3(0.012f, 0.004f, -0.016f)), new Vector3(0.004f, 0.008f, 0.004f));
            b.Box(m.KoaDark, F(new Vector3(-0.012f, 0.004f, 0.016f)), new Vector3(0.004f, 0.008f, 0.004f));
            b.Box(m.KoaDark, F(new Vector3(0.012f, 0.004f, 0.016f)), new Vector3(0.004f, 0.008f, 0.004f));
        }

        static void BuildSteps(VillageMeshBaker b, Mats m, float deckTop)
        {
            b.Box(m.Lava, new Vector3(-0.034f, 0.008f, -0.118f), new Vector3(0.010f, 0.016f, 0.036f));
            b.Box(m.Lava, new Vector3(0.034f, 0.008f, -0.118f), new Vector3(0.010f, 0.016f, 0.036f));
            b.Box(m.Lava, new Vector3(0f, 0.005f, -0.130f), new Vector3(0.064f, 0.010f, 0.026f));
            b.Box(m.Deck, new Vector3(0f, 0.012f, -0.118f), new Vector3(0.056f, 0.007f, 0.022f));
            b.Box(m.Koa, new Vector3(0f, 0.016f, -0.128f), new Vector3(0.056f, 0.003f, 0.005f));
            b.Box(m.Deck, new Vector3(0f, 0.021f, -0.104f), new Vector3(0.056f, 0.007f, 0.020f));
            b.Box(m.Koa, new Vector3(0f, 0.025f, -0.113f), new Vector3(0.056f, 0.003f, 0.005f));
            b.Box(m.Koa, new Vector3(0f, deckTop - 0.001f, -0.090f), new Vector3(0.058f, 0.006f, 0.016f));
        }

        static void Post(VillageMeshBaker b, Mats m, Vector3 basePos, float h)
        {
            b.Box(m.Lava, basePos + new Vector3(0f, 0.004f, 0f), new Vector3(0.018f, 0.008f, 0.018f));
            b.Cylinder(m.KoaPost, basePos + new Vector3(0f, 0.007f, 0f), 0.0064f, h - 0.012f, 10);
            b.Box(m.KoaDark, basePos + new Vector3(0f, 0.009f, 0f), new Vector3(0.016f, 0.005f, 0.016f));
            b.Box(m.KoaDark, basePos + new Vector3(0f, h - 0.004f, 0f), new Vector3(0.017f, 0.008f, 0.017f));
            b.Box(m.Koa, basePos + new Vector3(0f, h - 0.009f, 0f), new Vector3(0.014f, 0.003f, 0.014f));
        }

        static void HawaiianRailing(VillageMeshBaker b, Mats m, Vector3 a, Vector3 bEnd)
        {
            Vector3 delta = bEnd - a;
            float len = delta.magnitude;
            if (len < 0.001f)
                return;

            Vector3 dir = delta / len;
            int posts = Mathf.Max(2, Mathf.RoundToInt(len / 0.026f) + 1);
            for (int i = 0; i < posts; i++)
            {
                Vector3 p = Vector3.Lerp(a, bEnd, i / (float)(posts - 1));
                b.Box(m.KoaDark, p + new Vector3(0f, 0.013f, 0f), new Vector3(0.0065f, 0.026f, 0.0065f));
                b.Box(m.Koa, p + new Vector3(0f, 0.027f, 0f), new Vector3(0.008f, 0.003f, 0.008f));
            }

            Vector3 mid = (a + bEnd) * 0.5f;
            Vector3 railSize = Mathf.Abs(dir.x) > Mathf.Abs(dir.z)
                ? new Vector3(len, 0.0045f, 0.0055f)
                : new Vector3(0.0055f, 0.0045f, len);
            b.Box(m.Koa, mid + new Vector3(0f, 0.0255f, 0f), railSize);
            Vector3 midSize = Mathf.Abs(dir.x) > Mathf.Abs(dir.z)
                ? new Vector3(len, 0.0032f, 0.004f)
                : new Vector3(0.004f, 0.0032f, len);
            b.Box(m.KoaDark, mid + new Vector3(0f, 0.0135f, 0f), midSize);

            int bals = Mathf.Max(1, Mathf.RoundToInt(len / 0.012f));
            for (int i = 1; i < bals; i++)
            {
                Vector3 p = Vector3.Lerp(a, bEnd, i / (float)bals);
                b.Cylinder(m.KoaPost, p, 0.0018f, 0.023f, 6);
            }
        }

        static void BuildEntrance(VillageMeshBaker b, Mats m, float deckTop, float wallH, float plateY)
        {
            float z = -0.020f;
            b.Box(m.KoaDark, new Vector3(-0.028f, deckTop + wallH * 0.5f, z), new Vector3(0.008f, wallH, 0.010f));
            b.Box(m.KoaDark, new Vector3(0.028f, deckTop + wallH * 0.5f, z), new Vector3(0.008f, wallH, 0.010f));
            b.Box(m.Koa, new Vector3(0f, deckTop + wallH + 0.002f, z), new Vector3(0.068f, 0.008f, 0.012f));
            b.Box(m.KoaDark, new Vector3(0f, deckTop + 0.002f, z), new Vector3(0.064f, 0.004f, 0.014f));
            b.Box(m.Koa, new Vector3(-0.024f, deckTop + wallH * 0.5f, z - 0.004f), new Vector3(0.003f, wallH * 0.92f, 0.004f));
            b.Box(m.Koa, new Vector3(0.024f, deckTop + wallH * 0.5f, z - 0.004f), new Vector3(0.003f, wallH * 0.92f, 0.004f));
            b.Box(m.Fascia, new Vector3(0f, plateY - 0.010f, z), new Vector3(0.072f, 0.004f, 0.008f));
        }

        static void WindowBay(VillageMeshBaker b, Mats m, Vector3 pos, float w, float h, float yaw)
        {
            Quaternion rot = Quaternion.Euler(0f, yaw, 0f);
            Vector3 F(Vector3 local) => pos + rot * local;
            Vector3 S(Vector3 size) => Mathf.Abs(yaw) == 90f ? new Vector3(size.z, size.y, size.x) : size;
            b.Box(m.KoaDark, F(new Vector3(0f, 0f, -0.001f)), S(new Vector3(w + 0.016f, h + 0.016f, 0.010f)));
            b.Box(m.Koa, F(new Vector3(0f, 0f, -0.005f)), S(new Vector3(w + 0.012f, h + 0.012f, 0.005f)));
            b.Box(m.KoaDark, F(new Vector3(0f, 0f, 0.004f)), S(new Vector3(w + 0.002f, h + 0.002f, 0.012f)));
            b.Box(m.Glass, F(new Vector3(0f, 0f, -0.008f)), S(new Vector3(w * 0.90f, h * 0.90f, 0.0022f)));
            b.Box(m.WarmGlass, F(new Vector3(0f, 0f, 0.007f)), S(new Vector3(w * 0.84f, h * 0.84f, 0.0018f)));
            b.Box(m.KoaDark, F(new Vector3(0f, 0f, -0.009f)), S(new Vector3(0.0024f, h * 0.88f, 0.0024f)));
            b.Box(m.KoaDark, F(new Vector3(0f, 0f, -0.009f)), S(new Vector3(w * 0.88f, 0.0024f, 0.0024f)));
            b.Box(m.Koa, F(new Vector3(0f, h * 0.5f + 0.007f, -0.005f)), S(new Vector3(w + 0.018f, 0.005f, 0.012f)));
            b.Box(m.Koa, F(new Vector3(0f, -h * 0.5f - 0.008f, -0.007f)), S(new Vector3(w + 0.020f, 0.007f, 0.016f)));
            b.Box(m.Fascia, F(new Vector3(0f, -h * 0.5f - 0.013f, -0.010f)), S(new Vector3(w + 0.022f, 0.0035f, 0.012f)));
        }

        static void Siding(VillageMeshBaker b, Material mat, float w, float y, float h, float z)
        {
            int n = 8;
            for (int i = 1; i < n; i++)
            {
                float yy = y + h * (i / (float)n);
                b.Box(mat, new Vector3(0f, yy, z), new Vector3(w * 0.98f, 0.0022f, 0.0025f));
            }
        }

        static void Lantern(VillageMeshBaker b, Mats m, Vector3 pos)
        {
            b.Box(m.KoaDark, pos, new Vector3(0.008f, 0.012f, 0.008f));
            b.Sphere(m.Lantern, pos + new Vector3(0f, 0.001f, -0.002f), 0.0042f, 6, 4);
        }

        static void FlowerBed(VillageMeshBaker b, Mats m, Vector3 pos)
        {
            b.Box(m.Lava, pos, new Vector3(0.028f, 0.010f, 0.018f));
            b.Sphere(m.PalmLeaf, pos + new Vector3(0f, 0.010f, 0f), 0.008f, 7, 5);
            b.Sphere(m.FlowerPink, pos + new Vector3(0.006f, 0.016f, 0.002f), 0.004f);
            b.Sphere(m.FlowerWhite, pos + new Vector3(-0.006f, 0.015f, -0.002f), 0.0035f);
        }

        static void AddWarmLights(GameObject root)
        {
            // Downward spots sit under the soffit so the lanai stays warm without painting the outer roof.
            AddSpotLight(root, "Lanai Warm Light", new Vector3(0f, 0.068f, -0.020f), new Vector3(100f, 0f, 0f), new Color(1f, 0.76f, 0.46f), 3.15f, 0.070f, 112f, LightShadows.Soft);
            AddSpotLight(root, "Library Warm Light", new Vector3(-0.046f, 0.068f, 0.044f), new Vector3(88f, 0f, 0f), new Color(1f, 0.74f, 0.42f), 2.85f, 0.060f, 86f, LightShadows.Soft);
            AddSpotLight(root, "Desk Warm Light", new Vector3(0.028f, 0.068f, 0.016f), new Vector3(88f, 0f, 0f), new Color(1f, 0.76f, 0.44f), 2.75f, 0.058f, 84f, LightShadows.Soft);
            AddPointLight(root, "Interior Fill Light", new Vector3(0.000f, 0.046f, 0.010f), new Color(1f, 0.80f, 0.52f), 1.15f, 0.050f, LightShadows.None);
        }

        static void AddPointLight(GameObject root, string name, Vector3 localPos, Color color, float intensity, float range, LightShadows shadows)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = localPos;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = shadows;
            light.shadowStrength = 0.45f;
            light.renderMode = LightRenderMode.ForcePixel;
        }

        static void AddSpotLight(GameObject root, string name, Vector3 localPos, Vector3 localEuler, Color color, float intensity, float range, float angle, LightShadows shadows)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(localEuler);
            var light = go.AddComponent<Light>();
            light.type = LightType.Spot;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.spotAngle = angle;
            light.innerSpotAngle = angle * 0.62f;
            light.shadows = shadows;
            light.shadowStrength = 0.38f;
            light.renderMode = LightRenderMode.ForcePixel;
        }

        static Material LoadExisting(string path)
        {
            return AssetDatabase.LoadAssetAtPath<Material>(path);
        }

        static Material Lit(string name, Color color, float metallic, float smoothness, Texture albedo = null, Texture normal = null)
        {
            var mat = SnowGlobeAssetFactory.CreateLit(name, color, metallic, smoothness, albedo, normal);
            if (normal != null)
                mat.SetFloat("_BumpScale", 0.48f);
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
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.renderQueue = 3000;
            mat.SetOverrideTag("RenderType", "Transparent");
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
                existing.renderQueue = mat.renderQueue;
                EditorUtility.SetDirty(existing);
                Object.DestroyImmediate(mat);
                return existing;
            }

            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        static Texture2D SaveTex(Texture2D tex, string name)
        {
            string path = $"Assets/Textures/Village/{name}.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.sRGBTexture = true;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.filterMode = FilterMode.Trilinear;
            importer.anisoLevel = 4;
            importer.maxTextureSize = 512;
            importer.textureCompression = TextureImporterCompression.Compressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static Texture2D SaveNormal(float[,] height, string name, float strength)
        {
            int size = height.GetLength(0);
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false, true);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float hL = height[(x - 1 + size) % size, y];
                    float hR = height[(x + 1) % size, y];
                    float hD = height[x, (y - 1 + size) % size];
                    float hU = height[x, (y + 1) % size];
                    Vector3 n = new Vector3((hL - hR) * strength, (hD - hU) * strength, 1f).normalized;
                    tex.SetPixel(x, y, new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f));
                }
            }

            tex.Apply();
            string path = $"Assets/Textures/Village/{name}.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.NormalMap;
            importer.sRGBTexture = false;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.filterMode = FilterMode.Trilinear;
            importer.maxTextureSize = 512;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static Texture2D Grain(int size, Color dark, Color light, bool vertical)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float g = vertical
                        ? Mathf.PerlinNoise(x * 0.28f, y * 0.045f)
                        : Mathf.PerlinNoise(x * 0.045f, y * 0.28f);
                    float f = Mathf.PerlinNoise(x * 0.55f, y * 0.55f);
                    tex.SetPixel(x, y, Color.Lerp(dark, light, g * 0.75f + f * 0.25f));
                }
            }

            tex.Apply();
            return tex;
        }

        static Texture2D Plank(int size, Color dark, Color light)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int plank = y / 16;
                    float g = Mathf.PerlinNoise(x * 0.04f, plank * 1.7f);
                    Color c = Color.Lerp(dark, light, g);
                    if (y % 16 < 1)
                        c *= 0.55f;
                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply();
            return tex;
        }

        static Texture2D Shake(int size, bool lift = false)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            int rowH = Mathf.Max(8, size / 24);
            int colW = Mathf.Max(10, size / 18);
            Color dark = lift ? new Color(0.28f, 0.20f, 0.14f) : new Color(0.12f, 0.09f, 0.07f);
            Color light = lift ? new Color(0.52f, 0.38f, 0.24f) : new Color(0.26f, 0.18f, 0.12f);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int row = y / rowH;
                    int col = (x + (row % 2) * (colW / 2)) / colW;
                    float n = Mathf.PerlinNoise(col * 0.37f, row * 0.41f);
                    Color c = Color.Lerp(dark, light, n);
                    if (y % rowH < 2 || (x + (row % 2) * (colW / 2)) % colW < 2)
                        c *= 0.70f;
                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply();
            return tex;
        }

        static Texture2D Lava(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.09f, y * 0.09f);
                    float n2 = Mathf.PerlinNoise(x * 0.23f + 4f, y * 0.23f);
                    Color c = Color.Lerp(new Color(0.18f, 0.17f, 0.16f), new Color(0.38f, 0.36f, 0.34f), n * 0.65f + n2 * 0.35f);
                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply();
            return tex;
        }

        static Texture2D Leaf(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.12f, y * 0.05f);
                    Color c = Color.Lerp(new Color(0.10f, 0.28f, 0.10f), new Color(0.28f, 0.52f, 0.18f), n);
                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply();
            return tex;
        }

        static void BuildRoofShakes(VillageMeshBaker b, Mats m, float plateY, float width, float depth, float rise, float overhang)
        {
            float wallTop = plateY + 0.008f;
            float hw = width * 0.5f + overhang;
            float hd = depth * 0.5f + overhang;
            float pitch = Mathf.Atan2(rise, hd) * Mathf.Rad2Deg;
            int rows = 5;
            int cols = 12;
            float shakeW = (hw * 2f - 0.016f) / cols;
            for (int row = 0; row < rows; row++)
            {
                float t = (row + 0.55f) / (rows + 0.2f);
                float zF = Mathf.Lerp(-hd + 0.010f, -0.014f, t);
                float zB = Mathf.Lerp(hd - 0.010f, 0.014f, t);
                float y = Mathf.Lerp(wallTop, wallTop + rise, t) + 0.0032f;
                float stagger = (row % 2) * shakeW * 0.5f;
                for (int col = 0; col < cols; col++)
                {
                    float x = -hw + 0.008f + shakeW * (col + 0.5f) + stagger;
                    if (x > hw - 0.008f)
                        x -= shakeW;
                    float lift = ((col + row) % 3) * 0.00035f;
                    b.OrientedBox(m.Roof, new Vector3(x, y + lift, zF), new Vector3(shakeW * 0.90f, 0.0026f, 0.015f), Quaternion.Euler(-pitch, 0f, 0f));
                    b.OrientedBox(m.Roof, new Vector3(x, y + lift, zB), new Vector3(shakeW * 0.90f, 0.0026f, 0.015f), Quaternion.Euler(pitch, 0f, 0f));
                }
            }
        }

        static void BuildSoffitBoards(VillageMeshBaker b, Mats m, float plateY, float width, float depth, float overhang)
        {
            float hd = depth * 0.5f + overhang - 0.010f;
            float hw = width * 0.5f + overhang - 0.010f;
            for (int i = -4; i <= 4; i++)
            {
                float x = i * 0.026f;
                b.Box(m.Soffit, new Vector3(x, plateY - 0.001f, -hd + 0.012f), new Vector3(0.022f, 0.0024f, 0.020f));
                b.Box(m.Soffit, new Vector3(x, plateY - 0.001f, hd - 0.012f), new Vector3(0.022f, 0.0024f, 0.020f));
            }

            for (int i = -3; i <= 3; i++)
            {
                float z = i * 0.024f;
                b.Box(m.Soffit, new Vector3(-hw + 0.012f, plateY - 0.001f, z), new Vector3(0.020f, 0.0024f, 0.020f));
                b.Box(m.Soffit, new Vector3(hw - 0.012f, plateY - 0.001f, z), new Vector3(0.020f, 0.0024f, 0.020f));
            }
        }

        static void BuildEaveShakes(VillageMeshBaker b, Mats m, float plateY, float width, float depth, float overhang)
        {
            float hw = width * 0.5f + overhang;
            float hd = depth * 0.5f + overhang;
            float y = plateY + 0.010f;
            int cols = 14;
            float shakeW = (hw * 2f - 0.008f) / cols;
            for (int col = 0; col < cols; col++)
            {
                float x = -hw + 0.004f + shakeW * (col + 0.5f);
                float lift = (col % 3) * 0.0004f;
                b.Box(m.Roof, new Vector3(x, y + lift, -hd + 0.006f), new Vector3(shakeW * 0.88f, 0.0034f, 0.014f));
                b.Box(m.Roof, new Vector3(x + shakeW * 0.45f, y + 0.0024f + lift, -hd + 0.016f), new Vector3(shakeW * 0.88f, 0.0030f, 0.013f));
                b.Box(m.Roof, new Vector3(x, y + lift, hd - 0.006f), new Vector3(shakeW * 0.88f, 0.0034f, 0.014f));
            }
        }

        static void BuildRoofSnow(VillageMeshBaker b, Mats m, float plateY, float rise)
        {
            float ridgeY = plateY + 0.008f + rise + 0.005f;
            b.Sphere(m.Snow, new Vector3(-0.016f, ridgeY, 0.000f), 0.011f, 8, 5);
            b.Sphere(m.Snow, new Vector3(0.014f, ridgeY - 0.001f, 0.002f), 0.010f, 8, 5);
            b.Sphere(m.Snow, new Vector3(0.000f, ridgeY + 0.001f, -0.002f), 0.008f, 7, 5);
            b.Sphere(m.Snow, new Vector3(-0.046f, plateY + 0.028f, -0.028f), 0.009f, 7, 5);
            b.Sphere(m.Snow, new Vector3(-0.032f, plateY + 0.026f, -0.022f), 0.007f, 7, 5);
            b.Sphere(m.Snow, new Vector3(0.044f, plateY + 0.025f, 0.026f), 0.0085f, 7, 5);
            b.Sphere(m.Snow, new Vector3(0.056f, plateY + 0.022f, 0.016f), 0.0065f, 6, 4);
            b.Sphere(m.Snow, new Vector3(-0.008f, plateY + 0.021f, 0.032f), 0.0075f, 7, 5);
            b.Box(m.Snow, new Vector3(0.000f, ridgeY - 0.002f, 0.000f), new Vector3(0.070f, 0.004f, 0.012f));
        }

        static float[,] GrainHeight(int size, bool vertical)
        {
            var h = new float[size, size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float g = vertical
                        ? Mathf.PerlinNoise(x * 0.28f, y * 0.045f)
                        : Mathf.PerlinNoise(x * 0.045f, y * 0.28f);
                    float f = Mathf.PerlinNoise(x * 0.55f, y * 0.55f);
                    h[x, y] = g * 0.75f + f * 0.25f;
                }
            }

            return h;
        }

        static float[,] PlankHeight(int size)
        {
            var h = new float[size, size];
            int plankH = Mathf.Max(8, size / 16);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int plank = y / plankH;
                    float g = Mathf.PerlinNoise(x * 0.04f, plank * 1.7f);
                    h[x, y] = (y % plankH < 2) ? 0.12f : 0.45f + g * 0.4f;
                }
            }

            return h;
        }

        static float[,] ShakeHeight(int size)
        {
            var h = new float[size, size];
            int rowH = Mathf.Max(6, size / 24);
            int colW = Mathf.Max(8, size / 20);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int row = y / rowH;
                    int sx = x + (row % 2) * (colW / 2);
                    float n = Mathf.PerlinNoise((sx / colW) * 0.37f, row * 0.41f);
                    bool seam = (y % rowH < 2) || (sx % colW < 2);
                    h[x, y] = seam ? 0.18f : 0.52f + n * 0.35f;
                }
            }

            return h;
        }

        static float[,] LavaHeight(int size)
        {
            var h = new float[size, size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.09f, y * 0.09f);
                    float n2 = Mathf.PerlinNoise(x * 0.23f + 4f, y * 0.23f);
                    h[x, y] = n * 0.65f + n2 * 0.35f;
                }
            }

            return h;
        }

        static float[,] LeafHeight(int size)
        {
            var h = new float[size, size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                    h[x, y] = Mathf.PerlinNoise(x * 0.12f, y * 0.05f);
            }

            return h;
        }

        static Texture2D SnowSurface(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.07f, y * 0.07f);
                    float sparkle = Mathf.PerlinNoise(x * 0.41f + 9f, y * 0.41f);
                    Color c = Color.Lerp(new Color(0.86f, 0.89f, 0.93f), Color.white, n);
                    if (sparkle > 0.78f)
                        c = Color.Lerp(c, new Color(0.92f, 0.96f, 1f), 0.35f);
                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply();
            return tex;
        }

        static float[,] SnowHeight(int size)
        {
            var h = new float[size, size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                    h[x, y] = Mathf.PerlinNoise(x * 0.08f, y * 0.08f) * 0.7f + Mathf.PerlinNoise(x * 0.22f, y * 0.22f) * 0.3f;
            }

            return h;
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
