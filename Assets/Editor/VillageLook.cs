using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Materials, procedural textures, and signage for the Phase 3 village.
    /// </summary>
    public static class VillageLook
    {
        public class Palette
        {
            public Material Snow;
            public Material Stone;
            public Material Timber;
            public Material DarkTimber;
            public Material Cedar;
            public Material TropicalWood;
            public Material Shingle;
            public Material Slate;
            public Material Steel;
            public Material GlassPane;
            public Material WarmWindow;
            public Material CoolWindow;
            public Material TropicWindow;
            public Material HarveyWindow;
            public Material RanchWindow;
            public Material WhiteTrim;
            public Material BurntOrange;
            public Material UtGold;
            public Material Maroon;
            public Material Cream;
            public Material PalmBark;
            public Material PalmLeaf;
            public Material FlowerPink;
            public Material FlowerYellow;
            public Material Ocean;
            public Material Path;
            public Material Courtyard;
            public Material Bronze;
            public Material Chrome;
            public Material CarBody;
            public Material TruckBody;
            public Material Tire;
            public Material Beaver;
            public Material BeaverCap;
            public Material CrossGlow;
            public Material Evergreen;
            public Material Bark;
            public Material OrnamentRed;
            public Material OrnamentGold;
            public Material Garland;
            public Material TexasBlue;
            public Material TexasRed;
            public Material Leather;
            public Material Books;
            public Material Coin;
            public Material Wreath;
            public Material SignBrooks;
            public Material SignHarvey;
            public Material SignMaguire;
            public Material SignUncle;
            public Material FlagTexas;
            public Material Shrub;
            public Material Lantern;
            public Material Driveway;
            public Material RoofMetal;
            public Material Mortar;
            public Material FlowerWhite;
        }

        public static Palette CreatePalette()
        {
            SnowGlobeAssetFactory.EnsureFolders();
            CreateFolder("Assets/Prefabs/Village");
            CreateFolder("Assets/Meshes/Village");
            CreateFolder("Assets/Materials/Village");
            CreateFolder("Assets/Textures/Village");

            var snow = LoadOrLit("Snow", Color.white, 0.02f, 0.38f);
            var bark = LoadOrLit("Bark", new Color(0.22f, 0.13f, 0.07f), 0.02f, 0.22f);
            var evergreen = LoadOrLit("Evergreen", new Color(0.06f, 0.16f, 0.08f), 0f, 0.22f);
            var gold = LoadOrLit("AntiqueGold", new Color(0.83f, 0.66f, 0.28f), 1f, 0.86f);

            var stoneTex = SaveTex(StoneAlbedo(256), "StoneAlbedo");
            var timberTex = SaveTex(GrainAlbedo(256, new Color(0.28f, 0.16f, 0.08f), new Color(0.46f, 0.30f, 0.16f), false), "TimberAlbedo");
            var cedarTex = SaveTex(GrainAlbedo(256, new Color(0.34f, 0.20f, 0.10f), new Color(0.52f, 0.32f, 0.16f), true), "CedarAlbedo");
            var tropicTex = SaveTex(GrainAlbedo(256, new Color(0.42f, 0.26f, 0.12f), new Color(0.62f, 0.42f, 0.22f), false), "TropicalAlbedo");
            var pathTex = SaveTex(PathAlbedo(256), "PathAlbedo");
            var courtTex = SaveTex(CourtyardAlbedo(256), "CourtyardAlbedo");

            var p = new Palette
            {
                Snow = snow,
                Bark = bark,
                Evergreen = evergreen,
                Stone = Lit("VillageStone", new Color(0.92f, 0.88f, 0.80f), 0.04f, 0.28f, stoneTex),
                Timber = Lit("VillageTimber", new Color(0.95f, 0.82f, 0.68f), 0.03f, 0.32f, timberTex),
                DarkTimber = Lit("VillageDarkTimber", new Color(0.28f, 0.16f, 0.09f), 0.04f, 0.28f),
                Cedar = Lit("VillageCedar", new Color(0.96f, 0.78f, 0.58f), 0.03f, 0.30f, cedarTex),
                TropicalWood = Lit("VillageTropicalWood", new Color(0.98f, 0.86f, 0.68f), 0.04f, 0.36f, tropicTex),
                Shingle = Lit("VillageShingle", new Color(0.28f, 0.22f, 0.18f), 0.08f, 0.22f),
                Slate = Lit("VillageSlate", new Color(0.22f, 0.24f, 0.26f), 0.12f, 0.34f),
                Steel = Lit("VillageSteel", new Color(0.62f, 0.66f, 0.70f), 0.85f, 0.78f),
                GlassPane = Lit("VillageGlassPane", new Color(0.42f, 0.58f, 0.70f), 0.15f, 0.92f),
                WarmWindow = Emissive("VillageWarmWindow", new Color(1f, 0.78f, 0.42f), new Color(2.05f, 1.18f, 0.42f)),
                CoolWindow = Emissive("VillageCoolWindow", new Color(0.72f, 0.88f, 1f), new Color(0.55f, 0.95f, 1.55f)),
                TropicWindow = Emissive("VillageTropicWindow", new Color(1f, 0.86f, 0.52f), new Color(1.85f, 1.15f, 0.42f)),
                HarveyWindow = Emissive("VillageHarveyWindow", new Color(1f, 0.74f, 0.38f), new Color(1.95f, 1.08f, 0.36f)),
                RanchWindow = Emissive("VillageRanchWindow", new Color(1f, 0.72f, 0.36f), new Color(1.90f, 1.04f, 0.34f)),
                WhiteTrim = Lit("VillageWhiteTrim", new Color(0.94f, 0.93f, 0.90f), 0.04f, 0.42f),
                BurntOrange = Lit("VillageBurntOrange", new Color(0.86f, 0.36f, 0.08f), 0.05f, 0.42f),
                UtGold = Lit("VillageUtGold", new Color(0.86f, 0.68f, 0.22f), 0.55f, 0.70f),
                Maroon = Lit("VillageMaroon", new Color(0.38f, 0.08f, 0.12f), 0.06f, 0.38f),
                Cream = Lit("VillageCream", new Color(0.90f, 0.86f, 0.76f), 0.03f, 0.36f),
                PalmBark = Lit("VillagePalmBark", new Color(0.40f, 0.28f, 0.14f), 0.03f, 0.24f),
                PalmLeaf = Lit("VillagePalmLeaf", new Color(0.16f, 0.52f, 0.20f), 0.02f, 0.30f),
                FlowerPink = Lit("VillageFlowerPink", new Color(0.86f, 0.32f, 0.48f), 0.02f, 0.40f),
                FlowerYellow = Lit("VillageFlowerYellow", new Color(0.92f, 0.74f, 0.18f), 0.02f, 0.40f),
                Ocean = Lit("VillageOcean", new Color(0.10f, 0.50f, 0.58f), 0.08f, 0.55f),
                Path = Lit("VillagePath", Color.white, 0.04f, 0.22f, pathTex),
                Courtyard = Lit("VillageCourtyard", Color.white, 0.05f, 0.30f, courtTex),
                Bronze = Lit("VillageBronze", new Color(0.55f, 0.36f, 0.16f), 0.82f, 0.62f),
                Chrome = Lit("VillageChrome", new Color(0.78f, 0.80f, 0.84f), 0.95f, 0.90f),
                CarBody = Lit("VillageCarBody", new Color(0.78f, 0.82f, 0.86f), 0.55f, 0.82f),
                TruckBody = Lit("VillageTruckBody", new Color(0.28f, 0.18f, 0.10f), 0.25f, 0.42f),
                Tire = Lit("VillageTire", new Color(0.06f, 0.06f, 0.06f), 0.05f, 0.18f),
                Beaver = Lit("VillageBeaver", new Color(0.42f, 0.26f, 0.12f), 0.04f, 0.32f),
                BeaverCap = Lit("VillageBeaverCap", new Color(0.18f, 0.38f, 0.22f), 0.04f, 0.36f),
                CrossGlow = Emissive("VillageCrossGlow", new Color(0.95f, 0.90f, 0.72f), new Color(1.4f, 1.25f, 0.85f)),
                OrnamentRed = Lit("VillageOrnamentRed", new Color(0.72f, 0.10f, 0.10f), 0.25f, 0.70f),
                OrnamentGold = gold,
                Garland = Lit("VillageGarland", new Color(0.08f, 0.28f, 0.12f), 0.02f, 0.28f),
                TexasBlue = Lit("VillageTexasBlue", new Color(0.05f, 0.16f, 0.42f), 0.04f, 0.40f),
                TexasRed = Lit("VillageTexasRed", new Color(0.70f, 0.10f, 0.12f), 0.04f, 0.40f),
                Leather = Lit("VillageLeather", new Color(0.28f, 0.14f, 0.08f), 0.08f, 0.34f),
                Books = Lit("VillageBooks", new Color(0.22f, 0.16f, 0.28f), 0.04f, 0.30f),
                Coin = Lit("VillageCoin", new Color(0.78f, 0.62f, 0.22f), 0.9f, 0.78f),
                Wreath = Lit("VillageWreath", new Color(0.10f, 0.32f, 0.14f), 0.02f, 0.30f),
                SignBrooks = UnlitSign("SignBrooks", SignTexture("BROOKS", new Color(0.18f, 0.14f, 0.10f), new Color(0.86f, 0.72f, 0.36f))),
                SignHarvey = UnlitSign("SignHarvey", SignTexture("HARVEY", new Color(0.42f, 0.16f, 0.05f), new Color(0.96f, 0.90f, 0.78f))),
                SignMaguire = UnlitSign("SignMaguire", SignTexture("MAGUIRE", new Color(0.22f, 0.12f, 0.06f), new Color(0.90f, 0.78f, 0.42f))),
                SignUncle = UnlitSign("SignUncle", SignTexture("DAVE & DORI", new Color(0.16f, 0.12f, 0.08f), new Color(0.90f, 0.76f, 0.40f))),
                FlagTexas = UnlitSign("FlagTexas", TexasFlagTexture()),
                Shrub = Lit("VillageShrub", new Color(0.08f, 0.22f, 0.10f), 0.02f, 0.24f),
                Lantern = Emissive("VillageLantern", new Color(1f, 0.82f, 0.46f), new Color(1.7f, 1.05f, 0.38f)),
                Driveway = Lit("VillageDriveway", new Color(0.28f, 0.29f, 0.31f), 0.08f, 0.28f),
                RoofMetal = Lit("VillageRoofMetal", new Color(0.38f, 0.22f, 0.14f), 0.55f, 0.48f),
                Mortar = Lit("VillageMortar", new Color(0.42f, 0.40f, 0.36f), 0.04f, 0.22f),
                FlowerWhite = Lit("VillageFlowerWhite", new Color(0.94f, 0.92f, 0.86f), 0.02f, 0.42f)
            };

            AssetDatabase.SaveAssets();
            return p;
        }

        public static Material CreateHomeSign(string text, Color plate, Color ink)
        {
            string safe = text.Replace(" ", "").Replace("&", "And");
            return UnlitSign("SignHome" + safe, SignTexture(text, plate, ink));
        }

        public static Texture2D CreateSignTexture(string text, Color plate, Color ink)
        {
            return SignTexture(text, plate, ink);
        }

        public static Mesh SignQuad(bool mirrored)
        {
            string asset = mirrored ? "VillageQuadBack" : "VillageQuad";
            Mesh quad = AssetDatabase.LoadAssetAtPath<Mesh>($"Assets/Meshes/Village/{asset}.asset");
            if (quad != null)
                return quad;

            quad = mirrored
                ? SnowGlobeAssetFactory.CreateQuadMirrored(asset)
                : SnowGlobeAssetFactory.CreateQuad(asset);
            return SaveVillageMesh(quad, asset);
        }

        public static Mesh SaveVillageMesh(Mesh mesh, string name)
        {
            mesh.name = name;
            string path = $"Assets/Meshes/Village/{name}.asset";
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null)
            {
                existing.Clear();
                EditorUtility.CopySerialized(mesh, existing);
                existing.name = name;
                EditorUtility.SetDirty(existing);
                Object.DestroyImmediate(mesh);
                return existing;
            }

            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        static Material LoadOrLit(string name, Color color, float metallic, float smoothness)
        {
            var existing = AssetDatabase.LoadAssetAtPath<Material>($"Assets/Materials/{name}.mat");
            if (existing != null)
                return existing;
            return Lit(name, color, metallic, smoothness);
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

        static Material UnlitSign(string name, Texture2D tex)
        {
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            var mat = new Material(shader) { name = name };
            mat.SetColor("_BaseColor", Color.white);
            mat.SetTexture("_BaseMap", tex);
            bool doubleSided = name == "FlagTexas";
            mat.SetFloat("_Cull", doubleSided ? 0f : 2f);
            mat.doubleSidedGI = doubleSided;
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

        static Texture2D SignTexture(string text, Color plate, Color ink)
        {
            const int w = 1024;
            const int h = 256;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color border = Color.Lerp(ink, new Color(0.78f, 0.62f, 0.28f), 0.55f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float edge = Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y));
                    Color c = plate;
                    if (edge < 10) c = border;
                    else if (edge < 18) c = Color.Lerp(border, plate, 0.35f);
                    else if (edge < 22) c = Color.Lerp(ink, plate, 0.72f);
                    tex.SetPixel(x, y, c);
                }
            }

            if (!DrawOsText(tex, text, ink))
                DrawText(tex, text, ink, Color.Lerp(ink, Color.white, 0.25f));
            tex.Apply();
            string safe = text.Replace(" ", "").Replace("&", "And");
            string path = $"Assets/Textures/Village/Sign{safe}.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.sRGBTexture = true;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = 1024;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static bool DrawOsText(Texture2D dest, string text, Color ink)
        {
            Font font = Font.CreateDynamicFontFromOSFont(new[] { "Georgia", "Times New Roman", "Palatino", "Times" }, 92);
            if (font == null)
                return false;

            font.RequestCharactersInTexture(text, 92, FontStyle.Bold);
            Texture atlas = font.material != null ? font.material.mainTexture : null;
            if (atlas == null)
                return false;

            Texture2D readable = CopyReadable(atlas);
            float width = 0f;
            for (int i = 0; i < text.Length; i++)
            {
                if (font.GetCharacterInfo(text[i], out CharacterInfo info, 92, FontStyle.Bold))
                    width += info.advance;
            }

            if (width < 8f)
            {
                Object.DestroyImmediate(readable);
                return false;
            }

            float scale = Mathf.Min(1f, (dest.width - 96f) / width);
            float cursor = (dest.width - width * scale) * 0.5f;
            float baseline = dest.height * 0.34f;
            Color shadow = new Color(0f, 0f, 0f, 0.28f);
            BlitOsString(dest, readable, font, text, cursor + 2f, baseline - 2f, scale, shadow);
            BlitOsString(dest, readable, font, text, cursor, baseline, scale, ink);
            Object.DestroyImmediate(readable);
            return true;
        }

        static void BlitOsString(Texture2D dest, Texture2D atlas, Font font, string text, float cursor, float baseline, float scale, Color ink)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if (!font.GetCharacterInfo(text[i], out CharacterInfo info, 92, FontStyle.Bold))
                    continue;
                BlitGlyph(dest, atlas, info, cursor, baseline, scale, ink);
                cursor += info.advance * scale;
            }
        }

        static void BlitGlyph(Texture2D dest, Texture2D atlas, CharacterInfo info, float cursor, float baseline, float scale, Color ink)
        {
            int x0 = Mathf.FloorToInt(cursor + info.minX * scale);
            int x1 = Mathf.CeilToInt(cursor + info.maxX * scale);
            int y0 = Mathf.FloorToInt(baseline + info.minY * scale);
            int y1 = Mathf.CeilToInt(baseline + info.maxY * scale);
            if (x1 <= x0 || y1 <= y0)
                return;

            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    if (x < 0 || y < 0 || x >= dest.width || y >= dest.height)
                        continue;

                    float u = Mathf.InverseLerp(x0, x1, x);
                    float v = Mathf.InverseLerp(y0, y1, y);
                    Vector2 uv = Vector2.Lerp(
                        Vector2.Lerp(info.uvBottomLeft, info.uvBottomRight, u),
                        Vector2.Lerp(info.uvTopLeft, info.uvTopRight, u),
                        v);
                    float alpha = atlas.GetPixelBilinear(uv.x, uv.y).a;
                    if (alpha < 0.04f)
                    {
                        Color sample = atlas.GetPixelBilinear(uv.x, uv.y);
                        alpha = Mathf.Max(sample.a, sample.r);
                    }

                    if (alpha <= 0.04f)
                        continue;

                    Color dst = dest.GetPixel(x, y);
                    Color src = ink;
                    src.a = ink.a * alpha;
                    dest.SetPixel(x, y, Color.Lerp(dst, src, src.a));
                }
            }
        }

        static Texture2D CopyReadable(Texture source)
        {
            var rt = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(source, rt);
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0f, 0f, source.width, source.height), 0, 0);
            tex.Apply();
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(rt);
            return tex;
        }

        public static Texture2D BrickPathTexture()
        {
            const int size = 1024;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int row = y / 36;
                    int col = (x + (row % 2) * 28) / 56;
                    int lx = (x + (row % 2) * 28) % 56;
                    int ly = y % 36;
                    float n = Mathf.PerlinNoise(x * 0.045f, y * 0.045f);
                    float n2 = Mathf.PerlinNoise(x * 0.13f + 3.1f, y * 0.11f);
                    Color brick = Color.Lerp(new Color(0.38f, 0.24f, 0.18f), new Color(0.52f, 0.34f, 0.24f), n);
                    brick = Color.Lerp(brick, new Color(0.44f, 0.28f, 0.20f), ((row + col) & 1) * 0.35f);
                    brick *= 0.90f + n2 * 0.16f;
                    Color mortar = new Color(0.62f, 0.58f, 0.52f);
                    Color c = (lx < 3 || ly < 3) ? mortar : brick;
                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply();
            string path = "Assets/Textures/Village/BrickPath.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.sRGBTexture = true;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = 1024;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        public static Mesh CreateWavedFlagMesh(string name, float width, float height, int cols, int rows)
        {
            var verts = new System.Collections.Generic.List<Vector3>();
            var norms = new System.Collections.Generic.List<Vector3>();
            var uvs = new System.Collections.Generic.List<Vector2>();
            var tris = new System.Collections.Generic.List<int>();

            for (int y = 0; y <= rows; y++)
            {
                float v = y / (float)rows;
                for (int x = 0; x <= cols; x++)
                {
                    float u = x / (float)cols;
                    float wave = Mathf.Sin(u * 7.4f + v * 1.6f) * 0.010f * u;
                    float sag = -0.006f * u * u;
                    verts.Add(new Vector3(u * width, (v - 0.5f) * height + sag, wave));
                    uvs.Add(new Vector2(u, v));
                    norms.Add(Vector3.back);
                }
            }

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < cols; x++)
                {
                    int i = y * (cols + 1) + x;
                    tris.Add(i);
                    tris.Add(i + cols + 1);
                    tris.Add(i + 1);
                    tris.Add(i + 1);
                    tris.Add(i + cols + 1);
                    tris.Add(i + cols + 2);
                    tris.Add(i);
                    tris.Add(i + 1);
                    tris.Add(i + cols + 1);
                    tris.Add(i + 1);
                    tris.Add(i + cols + 2);
                    tris.Add(i + cols + 1);
                }
            }

            var mesh = new Mesh { name = name };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            return SaveVillageMesh(mesh, name);
        }

        static Texture2D TexasFlagTexture()
        {
            const int w = 768;
            const int h = 512;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color blue = new Color(0.00f, 0.16f, 0.41f);
            Color white = new Color(0.96f, 0.96f, 0.94f);
            Color red = new Color(0.75f, 0.04f, 0.19f);
            int hoist = w / 3;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Color c;
                    if (x < hoist)
                        c = blue;
                    else
                        c = y >= h / 2 ? white : red;
                    float shade = 0.94f + 0.06f * Mathf.Sin(x * 0.045f + y * 0.02f);
                    tex.SetPixel(x, y, c * shade);
                }
            }

            DrawLoneStar(tex, hoist / 2, h / 2, 78, white);
            tex.Apply();
            string path = "Assets/Textures/Village/TexasFlag.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.sRGBTexture = true;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = 1024;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static void DrawLoneStar(Texture2D tex, int cx, int cy, int outer, Color c)
        {
            float inner = outer * 0.382f;
            var pts = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float ang = -Mathf.PI * 0.5f + i * Mathf.PI / 5f;
                float r = (i % 2 == 0) ? outer : inner;
                pts[i] = new Vector2(cx + Mathf.Cos(ang) * r, cy + Mathf.Sin(ang) * r);
            }

            int minX = Mathf.Max(0, cx - outer - 1);
            int maxX = Mathf.Min(tex.width - 1, cx + outer + 1);
            int minY = Mathf.Max(0, cy - outer - 1);
            int maxY = Mathf.Min(tex.height - 1, cy + outer + 1);
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    if (PointInStar(pts, x + 0.5f, y + 0.5f))
                        tex.SetPixel(x, y, c);
                }
            }
        }

        static bool PointInStar(Vector2[] pts, float x, float y)
        {
            bool inside = false;
            for (int i = 0, j = pts.Length - 1; i < pts.Length; j = i++)
            {
                if (((pts[i].y > y) != (pts[j].y > y)) &&
                    (x < (pts[j].x - pts[i].x) * (y - pts[i].y) / (pts[j].y - pts[i].y + 0.00001f) + pts[i].x))
                    inside = !inside;
            }

            return inside;
        }

        static Texture2D StoneAlbedo(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.07f, y * 0.07f);
                    float n2 = Mathf.PerlinNoise(x * 0.21f + 8f, y * 0.21f);
                    int bx = x / 18;
                    int by = y / 12;
                    float mortar = ((x % 18) < 1 || (y % 12) < 1) ? 0.55f : 1f;
                    Color c = Color.Lerp(new Color(0.38f, 0.36f, 0.33f), new Color(0.58f, 0.54f, 0.48f), n * 0.7f + n2 * 0.3f);
                    if (((bx + by) & 1) == 0)
                        c *= 0.92f;
                    tex.SetPixel(x, y, c * mortar);
                }
            }

            tex.Apply();
            return tex;
        }

        static Texture2D GrainAlbedo(int size, Color dark, Color light, bool vertical)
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

        static Texture2D PathAlbedo(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.08f, y * 0.08f);
                    Color dirt = Color.Lerp(new Color(0.28f, 0.26f, 0.24f), new Color(0.42f, 0.40f, 0.38f), n);
                    float snow = Mathf.PerlinNoise(x * 0.05f + 3f, y * 0.05f);
                    if (snow > 0.62f)
                        dirt = Color.Lerp(dirt, Color.white, (snow - 0.62f) * 1.8f);
                    tex.SetPixel(x, y, dirt);
                }
            }

            tex.Apply();
            return tex;
        }

        static Texture2D CourtyardAlbedo(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int cx = x / 16;
                    int cy = y / 16;
                    float n = Mathf.PerlinNoise(x * 0.1f, y * 0.1f);
                    Color c = ((cx + cy) & 1) == 0
                        ? new Color(0.46f, 0.44f, 0.40f)
                        : new Color(0.38f, 0.36f, 0.33f);
                    c = Color.Lerp(c, Color.white, n * 0.12f);
                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply();
            return tex;
        }

        static void DrawText(Texture2D tex, string text, Color fill, Color hi)
        {
            const int gw = 5;
            const int gh = 7;
            int scale = Mathf.Max(3, tex.height / 16);
            int totalW = text.Length * (gw + 1) * scale;
            while (scale > 2 && totalW > tex.width - 16)
            {
                scale--;
                totalW = text.Length * (gw + 1) * scale;
            }
            int ox = (tex.width - totalW) / 2;
            int oy = (tex.height - gh * scale) / 2;
            for (int i = 0; i < text.Length; i++)
            {
                byte[] glyph = Glyph(text[i]);
                int gx = ox + i * (gw + 1) * scale;
                for (int row = 0; row < gh; row++)
                {
                    for (int col = 0; col < gw; col++)
                    {
                        if (((glyph[row] >> (gw - 1 - col)) & 1) == 0)
                            continue;
                        Fill(tex, gx + col * scale + 1, oy + (gh - 1 - row) * scale - 1, scale, scale, fill * 0.55f);
                        Fill(tex, gx + col * scale, oy + (gh - 1 - row) * scale, scale, scale, hi);
                    }
                }
            }
        }

        static void Fill(Texture2D tex, int x, int y, int w, int h, Color c)
        {
            for (int yy = 0; yy < h; yy++)
            {
                for (int xx = 0; xx < w; xx++)
                {
                    int px = x + xx;
                    int py = y + yy;
                    if (px < 0 || py < 0 || px >= tex.width || py >= tex.height)
                        continue;
                    tex.SetPixel(px, py, c);
                }
            }
        }

        static byte[] Glyph(char c)
        {
            switch (char.ToUpperInvariant(c))
            {
                case 'A': return new byte[] { 0x0E, 0x11, 0x11, 0x1F, 0x11, 0x11, 0x11 };
                case 'B': return new byte[] { 0x1E, 0x11, 0x11, 0x1E, 0x11, 0x11, 0x1E };
                case 'C': return new byte[] { 0x0E, 0x11, 0x10, 0x10, 0x10, 0x11, 0x0E };
                case 'D': return new byte[] { 0x1E, 0x11, 0x11, 0x11, 0x11, 0x11, 0x1E };
                case 'E': return new byte[] { 0x1F, 0x10, 0x10, 0x1E, 0x10, 0x10, 0x1F };
                case 'G': return new byte[] { 0x0E, 0x11, 0x10, 0x17, 0x11, 0x11, 0x0E };
                case 'F': return new byte[] { 0x1F, 0x10, 0x10, 0x1E, 0x10, 0x10, 0x10 };
                case 'H': return new byte[] { 0x11, 0x11, 0x11, 0x1F, 0x11, 0x11, 0x11 };
                case 'I': return new byte[] { 0x0E, 0x04, 0x04, 0x04, 0x04, 0x04, 0x0E };
                case 'J': return new byte[] { 0x01, 0x01, 0x01, 0x01, 0x11, 0x11, 0x0E };
                case 'K': return new byte[] { 0x11, 0x12, 0x14, 0x18, 0x14, 0x12, 0x11 };
                case 'L': return new byte[] { 0x10, 0x10, 0x10, 0x10, 0x10, 0x10, 0x1F };
                case 'M': return new byte[] { 0x11, 0x1B, 0x15, 0x15, 0x11, 0x11, 0x11 };
                case 'N': return new byte[] { 0x11, 0x19, 0x15, 0x13, 0x11, 0x11, 0x11 };
                case 'O': return new byte[] { 0x0E, 0x11, 0x11, 0x11, 0x11, 0x11, 0x0E };
                case 'P': return new byte[] { 0x1E, 0x11, 0x11, 0x1E, 0x10, 0x10, 0x10 };
                case 'Q': return new byte[] { 0x0E, 0x11, 0x11, 0x11, 0x15, 0x12, 0x0D };
                case 'R': return new byte[] { 0x1E, 0x11, 0x11, 0x1E, 0x14, 0x12, 0x11 };
                case 'S': return new byte[] { 0x0F, 0x10, 0x10, 0x0E, 0x01, 0x01, 0x1E };
                case 'T': return new byte[] { 0x1F, 0x04, 0x04, 0x04, 0x04, 0x04, 0x04 };
                case 'U': return new byte[] { 0x11, 0x11, 0x11, 0x11, 0x11, 0x11, 0x0E };
                case 'V': return new byte[] { 0x11, 0x11, 0x11, 0x11, 0x11, 0x0A, 0x04 };
                case 'W': return new byte[] { 0x11, 0x11, 0x11, 0x15, 0x15, 0x1B, 0x11 };
                case 'Y': return new byte[] { 0x11, 0x11, 0x0A, 0x04, 0x04, 0x04, 0x04 };
                case '&': return new byte[] { 0x0C, 0x12, 0x14, 0x08, 0x15, 0x12, 0x0D };
                case ' ': return new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
                default: return new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
            }
        }

        static void CreateFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;
            string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
            string name = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
                CreateFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}
