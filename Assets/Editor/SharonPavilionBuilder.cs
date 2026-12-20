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

            var koaTex = SaveTex(Grain(256, new Color(0.34f, 0.18f, 0.08f), new Color(0.58f, 0.34f, 0.16f), false), "SharonKoaAlbedo");
            var deckTex = SaveTex(Plank(256, new Color(0.40f, 0.24f, 0.11f), new Color(0.62f, 0.40f, 0.20f)), "SharonDeckAlbedo");
            var roofTex = SaveTex(Shake(256), "SharonRoofAlbedo");
            var lavaTex = SaveTex(Lava(256), "SharonLavaAlbedo");
            var leafTex = SaveTex(Leaf(256), "SharonPalmLeafAlbedo");

            return new Mats
            {
                Koa = Lit("SharonKoa", new Color(0.92f, 0.74f, 0.52f), 0.04f, 0.38f, koaTex),
                KoaDark = Lit("SharonKoaDark", new Color(0.28f, 0.15f, 0.08f), 0.05f, 0.30f),
                Deck = Lit("SharonDeck", new Color(0.96f, 0.80f, 0.58f), 0.03f, 0.34f, deckTex),
                Soffit = Lit("SharonSoffit", new Color(0.62f, 0.42f, 0.24f), 0.03f, 0.28f, koaTex),
                Roof = Lit("SharonRoof", new Color(0.18f, 0.14f, 0.11f), 0.02f, 0.08f, roofTex),
                Fascia = Lit("SharonFascia", new Color(0.36f, 0.22f, 0.12f), 0.04f, 0.32f),
                Lava = Lit("SharonLava", new Color(0.46f, 0.44f, 0.42f), 0.06f, 0.22f, lavaTex),
                Plaster = Lit("SharonPlaster", new Color(0.86f, 0.80f, 0.70f), 0.02f, 0.28f),
                Glass = Transparent("SharonGlass", new Color(0.62f, 0.78f, 0.82f, 0.28f), 0.92f),
                WarmGlass = Emissive("SharonWarmGlass", new Color(1f, 0.84f, 0.52f), new Color(1.35f, 0.85f, 0.32f)),
                InteriorGlow = Emissive("SharonInteriorGlow", new Color(1f, 0.82f, 0.50f), new Color(3.15f, 1.92f, 0.64f)),
                Snow = LoadExisting("Assets/Materials/Snow.mat") ?? Lit("SharonSnow", Color.white, 0.02f, 0.38f),
                PalmBark = Lit("SharonPalmBark", new Color(0.46f, 0.32f, 0.18f), 0.03f, 0.22f),
                PalmLeaf = Lit("SharonPalmLeaf", new Color(0.18f, 0.46f, 0.16f), 0.02f, 0.28f, leafTex),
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
            for (int i = 0; i < 9; i++)
            {
                float a = i / 9f * 360f + 8f;
                float droop = 0.034f + (i % 3) * 0.006f;
                float len = 0.078f + (i % 2) * 0.008f;
                Quaternion rot = Quaternion.Euler(16f + (i % 3) * 7f, a, (i % 2 == 0) ? 5f : -4f);
                b.LeafletFrond(m.PalmLeaf, crown, len, droop, rot, 8);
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
            foreach (float x in xs)
            {
                foreach (float z in zs)
                {
                    b.Box(m.Lava, new Vector3(x, 0.008f, z), new Vector3(0.022f, 0.016f, 0.022f));
                    b.Box(m.Lava, new Vector3(x, 0.017f, z), new Vector3(0.018f, 0.004f, 0.018f));
                }
            }

            b.Box(m.Lava, new Vector3(0f, 0.006f, 0f), new Vector3(deckW * 0.92f, 0.008f, deckD * 0.88f));
        }

        static void BuildDeck(VillageMeshBaker b, Mats m, float deckW, float deckD, float deckTop)
        {
            int planks = 16;
            float plankD = deckD / planks;
            for (int i = 0; i < planks; i++)
            {
                float z = -deckD * 0.5f + plankD * (i + 0.5f);
                Material mat = (i % 2 == 0) ? m.Deck : m.Koa;
                b.Box(mat, new Vector3(0f, deckTop - 0.004f, z), new Vector3(deckW, 0.008f, plankD * 0.90f));
            }

            b.Box(m.Fascia, new Vector3(0f, deckTop - 0.010f, -deckD * 0.5f), new Vector3(deckW + 0.006f, 0.012f, 0.006f));
            b.Box(m.Fascia, new Vector3(0f, deckTop - 0.010f, deckD * 0.5f), new Vector3(deckW + 0.006f, 0.012f, 0.006f));
            b.Box(m.Fascia, new Vector3(-deckW * 0.5f, deckTop - 0.010f, 0f), new Vector3(0.006f, 0.012f, deckD));
            b.Box(m.Fascia, new Vector3(deckW * 0.5f, deckTop - 0.010f, 0f), new Vector3(0.006f, 0.012f, deckD));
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

            b.Box(m.KoaDark, new Vector3(0f, plateY + 0.004f, zF), new Vector3(deckW * 0.96f, 0.008f, 0.010f));
            b.Box(m.KoaDark, new Vector3(0f, plateY + 0.004f, zB), new Vector3(deckW * 0.96f, 0.008f, 0.010f));
            b.Box(m.KoaDark, new Vector3(-x, plateY + 0.004f, 0f), new Vector3(0.010f, 0.008f, deckD * 0.96f));
            b.Box(m.KoaDark, new Vector3(x, plateY + 0.004f, 0f), new Vector3(0.010f, 0.008f, deckD * 0.96f));
            b.Box(m.Koa, new Vector3(0f, plateY + 0.004f, 0f), new Vector3(deckW * 0.90f, 0.006f, 0.008f));

            foreach (float px in xs)
            {
                b.Box(m.KoaDark, new Vector3(px, plateY - 0.010f, zF + 0.010f), new Vector3(0.016f, 0.006f, 0.016f));
                b.Box(m.KoaDark, new Vector3(px, plateY - 0.010f, zB - 0.010f), new Vector3(0.016f, 0.006f, 0.016f));
            }
        }

        static void BuildWallsAndInterior(VillageMeshBaker b, Mats m, float deckTop, float wallH, float plateY)
        {
            float wallY = deckTop + wallH * 0.5f;
            b.Box(m.Koa, new Vector3(0f, wallY, 0.078f), new Vector3(0.196f, wallH, 0.010f));
            Siding(b, m.KoaDark, 0.196f, deckTop, wallH, 0.084f);

            b.Box(m.Koa, new Vector3(-0.098f, wallY, 0.028f), new Vector3(0.010f, wallH, 0.100f));
            b.Box(m.Koa, new Vector3(0.098f, wallY, 0.028f), new Vector3(0.010f, wallH, 0.100f));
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
            b.Box(m.Fascia, new Vector3(0f, plateY + 0.008f + rise + 0.003f, 0f), new Vector3(0.092f, 0.006f, 0.012f));
            b.Box(m.Snow, new Vector3(0f, plateY + 0.008f + rise + 0.007f, 0f), new Vector3(0.070f, 0.004f, 0.016f));
            b.Box(m.Snow, new Vector3(-0.046f, plateY + 0.030f, -0.028f), new Vector3(0.034f, 0.003f, 0.018f));
            b.Box(m.Snow, new Vector3(0.050f, plateY + 0.028f, 0.030f), new Vector3(0.028f, 0.003f, 0.016f));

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
            b.Railing(m.KoaDark, new Vector3(-deckW * 0.46f, deckTop, zF), new Vector3(-0.028f, deckTop, zF), 0.024f, 0.028f);
            b.Railing(m.KoaDark, new Vector3(0.028f, deckTop, zF), new Vector3(deckW * 0.46f, deckTop, zF), 0.024f, 0.028f);
            b.Railing(m.KoaDark, new Vector3(-deckW * 0.50f + 0.004f, deckTop, zF), new Vector3(-deckW * 0.50f + 0.004f, deckTop, deckD * 0.18f), 0.024f, 0.028f);
            b.Railing(m.KoaDark, new Vector3(deckW * 0.50f - 0.004f, deckTop, zF), new Vector3(deckW * 0.50f - 0.004f, deckTop, deckD * 0.18f), 0.024f, 0.028f);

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
            b.Box(m.Lava, new Vector3(0f, 0.005f, -0.128f), new Vector3(0.062f, 0.010f, 0.028f));
            b.Box(m.Deck, new Vector3(0f, 0.012f, -0.116f), new Vector3(0.056f, 0.008f, 0.022f));
            b.Box(m.Deck, new Vector3(0f, 0.021f, -0.102f), new Vector3(0.056f, 0.008f, 0.020f));
            b.Box(m.Koa, new Vector3(0f, deckTop - 0.002f, -0.090f), new Vector3(0.056f, 0.006f, 0.016f));
        }

        static void Post(VillageMeshBaker b, Mats m, Vector3 basePos, float h)
        {
            b.Box(m.Koa, basePos + new Vector3(0f, h * 0.5f, 0f), new Vector3(0.012f, h, 0.012f));
            b.Box(m.KoaDark, basePos + new Vector3(0f, 0.006f, 0f), new Vector3(0.016f, 0.008f, 0.016f));
            b.Box(m.KoaDark, basePos + new Vector3(0f, h - 0.004f, 0f), new Vector3(0.016f, 0.008f, 0.016f));
        }

        static void WindowBay(VillageMeshBaker b, Mats m, Vector3 pos, float w, float h, float yaw)
        {
            Quaternion rot = Quaternion.Euler(0f, yaw, 0f);
            Vector3 F(Vector3 local) => pos + rot * local;
            Vector3 S(Vector3 size) => Mathf.Abs(yaw) == 90f ? new Vector3(size.z, size.y, size.x) : size;
            b.Box(m.KoaDark, F(Vector3.zero), S(new Vector3(w + 0.008f, h + 0.008f, 0.006f)));
            b.Box(m.Glass, F(new Vector3(0f, 0f, -0.002f)), S(new Vector3(w, h, 0.003f)));
            b.Box(m.WarmGlass, F(new Vector3(0f, 0f, 0.004f)), S(new Vector3(w * 0.92f, h * 0.92f, 0.002f)));
            b.Box(m.KoaDark, F(new Vector3(0f, 0f, -0.004f)), S(new Vector3(0.0025f, h, 0.0025f)));
            b.Box(m.KoaDark, F(new Vector3(0f, 0f, -0.004f)), S(new Vector3(w, 0.0025f, 0.0025f)));
            b.Box(m.Koa, F(new Vector3(0f, -h * 0.5f - 0.005f, -0.002f)), S(new Vector3(w + 0.012f, 0.005f, 0.010f)));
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
            AddPointLight(root, "Lanai Warm Light", new Vector3(0f, 0.050f, -0.036f), new Color(1f, 0.74f, 0.42f), 0.46f, 0.16f, LightShadows.Soft);
            AddPointLight(root, "Library Warm Light", new Vector3(-0.046f, 0.046f, 0.048f), new Color(1f, 0.74f, 0.40f), 2.15f, 0.20f, LightShadows.Soft);
            AddPointLight(root, "Desk Warm Light", new Vector3(0.028f, 0.044f, 0.018f), new Color(1f, 0.76f, 0.42f), 1.85f, 0.18f, LightShadows.Soft);
            AddPointLight(root, "Interior Fill Light", new Vector3(0.000f, 0.052f, 0.016f), new Color(1f, 0.78f, 0.48f), 1.20f, 0.18f, LightShadows.Soft);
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

        static Material LoadExisting(string path)
        {
            return AssetDatabase.LoadAssetAtPath<Material>(path);
        }

        static Material Lit(string name, Color color, float metallic, float smoothness, Texture albedo = null)
        {
            var mat = SnowGlobeAssetFactory.CreateLit(name, color, metallic, smoothness, albedo);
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
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = 256;
            importer.textureCompression = TextureImporterCompression.Compressed;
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
                        ? Mathf.PerlinNoise(x * 0.18f, y * 0.03f)
                        : Mathf.PerlinNoise(x * 0.03f, y * 0.18f);
                    float f = Mathf.PerlinNoise(x * 0.4f, y * 0.4f);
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

        static Texture2D Shake(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int row = y / 10;
                    int col = (x + (row % 2) * 8) / 16;
                    float n = Mathf.PerlinNoise(col * 0.37f, row * 0.41f);
                    Color c = Color.Lerp(new Color(0.12f, 0.09f, 0.07f), new Color(0.26f, 0.18f, 0.12f), n);
                    if (y % 10 < 1 || (x + (row % 2) * 8) % 16 < 1)
                        c *= 0.62f;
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
