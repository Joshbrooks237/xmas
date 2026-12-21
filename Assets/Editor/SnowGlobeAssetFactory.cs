using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Procedural meshes, textures, and materials for the Phase 2 snow globe foundation.
    /// </summary>
    public static class SnowGlobeAssetFactory
    {
        public const string Root = "Assets";
        public const float GlobeRadius = 2.0f;

        public static void EnsureFolders()
        {
            CreateFolder("Assets/Materials");
            CreateFolder("Assets/Meshes");
            CreateFolder("Assets/Textures");
            CreateFolder("Assets/Prefabs");
            CreateFolder("Assets/Scenes");
            CreateFolder("Assets/Shaders");
            CreateFolder("Assets/Settings");
            CreateFolder("Assets/Generated");
        }

        public static Mesh SaveMesh(Mesh mesh, string name)
        {
            string path = $"Assets/Meshes/{name}.asset";
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null)
            {
                existing.Clear();
                EditorUtility.CopySerialized(mesh, existing);
                EditorUtility.SetDirty(existing);
                Object.DestroyImmediate(mesh);
                return existing;
            }

            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        public static Texture2D SaveTexture(Texture2D tex, string name, bool normalMap = false)
        {
            string path = $"Assets/Textures/{name}.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.sRGBTexture = !normalMap;
            importer.mipmapEnabled = true;
            importer.wrapMode = name == "Inscription" ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
            importer.filterMode = FilterMode.Trilinear;
            importer.anisoLevel = 4;
            importer.maxTextureSize = 512;
            importer.textureCompression = TextureImporterCompression.Compressed;
            if (normalMap)
                importer.textureType = TextureImporterType.NormalMap;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        public static Material SaveMaterial(Material mat, string name)
        {
            string path = $"Assets/Materials/{name}.mat";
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

        public static Mesh CreateSphere(float radius, int lon, int lat)
        {
            var mesh = new Mesh { name = "Sphere" };
            int vertsX = lon + 1;
            int vertsY = lat + 1;
            var vertices = new Vector3[vertsX * vertsY];
            var normals = new Vector3[vertices.Length];
            var uv = new Vector2[vertices.Length];

            for (int y = 0; y < vertsY; y++)
            {
                float v = y / (float)lat;
                float polar = v * Mathf.PI;
                for (int x = 0; x < vertsX; x++)
                {
                    float u = x / (float)lon;
                    float az = u * Mathf.PI * 2f;
                    var n = new Vector3(Mathf.Sin(polar) * Mathf.Cos(az), Mathf.Cos(polar), Mathf.Sin(polar) * Mathf.Sin(az));
                    int i = y * vertsX + x;
                    vertices[i] = n * radius;
                    normals[i] = n;
                    uv[i] = new Vector2(u, 1f - v);
                }
            }

            var tris = new int[lon * lat * 6];
            int t = 0;
            for (int y = 0; y < lat; y++)
            {
                for (int x = 0; x < lon; x++)
                {
                    int i = y * vertsX + x;
                    tris[t++] = i;
                    tris[t++] = i + 1;
                    tris[t++] = i + vertsX;
                    tris[t++] = i + 1;
                    tris[t++] = i + vertsX + 1;
                    tris[t++] = i + vertsX;
                }
            }

            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uv;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            return mesh;
        }

        public static Mesh CreateSnowTerrain(float radius, int resolution)
        {
            var mesh = new Mesh { name = "SnowTerrain" };
            int dim = resolution + 1;
            var vertices = new Vector3[dim * dim];
            var uv = new Vector2[vertices.Length];
            var colors = new Color[vertices.Length];

            for (int z = 0; z < dim; z++)
            {
                for (int x = 0; x < dim; x++)
                {
                    float u = x / (float)resolution;
                    float v = z / (float)resolution;
                    float px = (u * 2f - 1f) * radius;
                    float pz = (v * 2f - 1f) * radius;
                    float r = Mathf.Sqrt(px * px + pz * pz);
                    float edge = Mathf.Clamp01(1f - r / radius);
                    float h = 0f;
                    if (r <= radius)
                    {
                        h = VillageMeshKit.SnowRelief(px, pz);
                    }
                    else
                    {
                        px *= radius / r;
                        pz *= radius / r;
                        h = 0f;
                    }

                    int i = z * dim + x;
                    vertices[i] = new Vector3(px, h, pz);
                    uv[i] = new Vector2(u * 3.2f, v * 3.2f);
                    colors[i] = Color.Lerp(new Color(0.78f, 0.84f, 0.90f), Color.white, edge);
                }
            }

            var tris = new System.Collections.Generic.List<int>(resolution * resolution * 6);
            for (int z = 0; z < resolution; z++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    int i = z * dim + x;
                    Vector3 c = (vertices[i] + vertices[i + 1] + vertices[i + dim] + vertices[i + dim + 1]) * 0.25f;
                    if (c.x * c.x + c.z * c.z > radius * radius * 1.02f)
                        continue;
                    tris.Add(i);
                    tris.Add(i + dim);
                    tris.Add(i + 1);
                    tris.Add(i + 1);
                    tris.Add(i + dim);
                    tris.Add(i + dim + 1);
                }
            }

            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.colors = colors;
            mesh.triangles = tris.ToArray();
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            return mesh;
        }

        public static Mesh CreateLathe(Vector2[] profile, int segments, string name)
        {
            var mesh = new Mesh { name = name };
            int rings = profile.Length;
            var vertices = new Vector3[rings * (segments + 1)];
            var uv = new Vector2[vertices.Length];
            var normals = new Vector3[vertices.Length];

            for (int y = 0; y < rings; y++)
            {
                Vector2 prev = profile[Mathf.Max(0, y - 1)];
                Vector2 next = profile[Mathf.Min(rings - 1, y + 1)];
                Vector2 tangent = (next - prev).normalized;
                Vector2 n2 = new Vector2(tangent.y, -tangent.x).normalized;
                for (int x = 0; x <= segments; x++)
                {
                    float u = x / (float)segments;
                    float az = u * Mathf.PI * 2f;
                    float c = Mathf.Cos(az);
                    float s = Mathf.Sin(az);
                    int i = y * (segments + 1) + x;
                    vertices[i] = new Vector3(profile[y].x * c, profile[y].y, profile[y].x * s);
                    normals[i] = new Vector3(n2.x * c, n2.y, n2.x * s).normalized;
                    uv[i] = new Vector2(u, y / (float)(rings - 1));
                }
            }

            var tris = new int[segments * (rings - 1) * 6];
            int t = 0;
            for (int y = 0; y < rings - 1; y++)
            {
                for (int x = 0; x < segments; x++)
                {
                    int i = y * (segments + 1) + x;
                    tris[t++] = i;
                    tris[t++] = i + segments + 1;
                    tris[t++] = i + 1;
                    tris[t++] = i + 1;
                    tris[t++] = i + segments + 1;
                    tris[t++] = i + segments + 2;
                }
            }

            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uv;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            return mesh;
        }

        public static Mesh CreateQuad(string name)
        {
            var mesh = new Mesh { name = name };
            mesh.vertices = new[]
            {
                new Vector3(-0.5f, -0.5f, 0f),
                new Vector3(0.5f, -0.5f, 0f),
                new Vector3(-0.5f, 0.5f, 0f),
                new Vector3(0.5f, 0.5f, 0f)
            };
            mesh.uv = new[]
            {
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0f, 1f),
                new Vector2(1f, 1f)
            };
            mesh.normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back };
            mesh.triangles = new[] { 0, 2, 1, 1, 2, 3 };
            mesh.RecalculateBounds();
            return mesh;
        }

        public static Mesh CreateQuadMirrored(string name)
        {
            Mesh mesh = CreateQuad(name);
            mesh.uv = new[]
            {
                new Vector2(1f, 0f),
                new Vector2(0f, 0f),
                new Vector2(1f, 1f),
                new Vector2(0f, 1f)
            };
            return mesh;
        }

        public static Mesh CreateCone(float radius, float height, int segments)
        {
            var mesh = new Mesh { name = "Cone" };
            var vertices = new Vector3[segments + 2];
            var normals = new Vector3[vertices.Length];
            vertices[0] = new Vector3(0f, height, 0f);
            normals[0] = Vector3.up;
            vertices[1] = Vector3.zero;
            normals[1] = Vector3.down;
            for (int i = 0; i < segments; i++)
            {
                float az = i / (float)segments * Mathf.PI * 2f;
                vertices[i + 2] = new Vector3(Mathf.Cos(az) * radius, 0f, Mathf.Sin(az) * radius);
                normals[i + 2] = new Vector3(Mathf.Cos(az), radius / height, Mathf.Sin(az)).normalized;
            }

            var tris = new int[segments * 6];
            int t = 0;
            for (int i = 0; i < segments; i++)
            {
                int a = 2 + i;
                int b = 2 + (i + 1) % segments;
                tris[t++] = 0;
                tris[t++] = b;
                tris[t++] = a;
                tris[t++] = 1;
                tris[t++] = a;
                tris[t++] = b;
            }

            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
            return mesh;
        }

        public static Texture2D CreateSnowAlbedo(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.045f, y * 0.045f);
                    float n2 = Mathf.PerlinNoise(x * 0.18f + 20f, y * 0.18f);
                    float sparkle = Mathf.PerlinNoise(x * 0.9f, y * 0.9f);
                    float v = 0.86f + n * 0.10f + n2 * 0.04f;
                    Color c = new Color(v * 0.96f, v * 0.98f, v, 1f);
                    if (sparkle > 0.82f)
                        c = Color.Lerp(c, Color.white, (sparkle - 0.82f) * 3.5f);
                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply();
            return tex;
        }

        public static Texture2D CreateSnowNormal(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float Sample(int x, int y)
            {
                x = (x + size) % size;
                y = (y + size) % size;
                return Mathf.PerlinNoise(x * 0.12f, y * 0.12f) * 0.6f + Mathf.PerlinNoise(x * 0.4f, y * 0.4f) * 0.4f;
            }

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Sample(x + 1, y) - Sample(x - 1, y);
                    float dy = Sample(x, y + 1) - Sample(x, y - 1);
                    Vector3 n = new Vector3(-dx * 2.4f, -dy * 2.4f, 1f).normalized;
                    tex.SetPixel(x, y, new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f));
                }
            }

            tex.Apply();
            return tex;
        }

        public static Texture2D CreateWoodAlbedo(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float grain = Mathf.PerlinNoise(x * 0.02f, y * 0.18f);
                    float fine = Mathf.PerlinNoise(x * 0.08f, y * 0.7f);
                    float ring = Mathf.Sin((y + grain * 18f) * 0.22f) * 0.5f + 0.5f;
                    Color dark = new Color(0.16f, 0.08f, 0.04f);
                    Color light = new Color(0.38f, 0.22f, 0.11f);
                    Color c = Color.Lerp(dark, light, grain * 0.65f + ring * 0.25f + fine * 0.1f);
                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply();
            return tex;
        }

        public static Texture2D CreateMarbleAlbedo(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.03f, y * 0.03f);
                    float vein = Mathf.Abs(Mathf.PerlinNoise(x * 0.05f + n * 2f, y * 0.05f) - 0.5f);
                    Color baseCol = new Color(0.08f, 0.08f, 0.09f);
                    Color veinCol = new Color(0.42f, 0.38f, 0.30f);
                    tex.SetPixel(x, y, Color.Lerp(veinCol, baseCol, Mathf.SmoothStep(0.02f, 0.18f, vein)));
                }
            }

            tex.Apply();
            return tex;
        }

        public static Texture2D CreateSnowflake(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Vector2 center = new Vector2(size - 1, size - 1) * 0.5f;
            float r = size * 0.48f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), center) / r;
                    float a = Mathf.Clamp01(1f - d);
                    a = Mathf.Pow(a, 1.65f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }

            tex.Apply();
            return tex;
        }

        public static Texture2D CreateInscription(int width, int height)
        {
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            Color plate = new Color(0.10f, 0.08f, 0.06f, 1f);
            Color gold = new Color(0.86f, 0.70f, 0.32f, 1f);
            Color goldHi = new Color(0.98f, 0.88f, 0.52f, 1f);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float edge = Mathf.Min(Mathf.Min(x, width - 1 - x), Mathf.Min(y, height - 1 - y));
                    Color c = plate;
                    if (edge < 6) c = gold;
                    else if (edge < 9) c = Color.Lerp(gold, plate, 0.45f);
                    tex.SetPixel(x, y, c);
                }
            }

            DrawBitmapText(tex, "CHRISTMAS 2026", goldHi, gold);
            tex.Apply();
            return tex;
        }

        public static Material CreateLit(string name, Color color, float metallic, float smoothness, Texture albedo = null, Texture normal = null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            var mat = new Material(shader) { name = name };
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            if (albedo != null)
                mat.SetTexture("_BaseMap", albedo);
            if (normal != null)
            {
                mat.SetTexture("_BumpMap", normal);
                mat.EnableKeyword("_NORMALMAP");
                mat.SetFloat("_BumpScale", 0.65f);
            }
            return mat;
        }

        public static Material CreateGlass(string name, bool inner)
        {
            var shader = Shader.Find("SnowGlobe/Glass");
            var mat = new Material(shader) { name = name };
            mat.SetFloat("_Smoothness", inner ? 0.55f : 0.62f);
            if (inner)
            {
                mat.SetColor("_Tint", new Color(0.55f, 0.70f, 0.82f, 1f));
                mat.SetFloat("_BaseAlpha", 0.012f);
                mat.SetFloat("_RimAlpha", 0.16f);
                mat.SetFloat("_FresnelIntensity", 0.42f);
                mat.SetFloat("_ReflectionStrength", 0.12f);
                mat.SetFloat("_SpecularIntensity", 0.02f);
                mat.SetFloat("_Cull", (float)CullMode.Front);
            }
            else
            {
                mat.SetFloat("_FresnelIntensity", 0.72f);
                mat.SetFloat("_RimAlpha", 0.62f);
                mat.SetFloat("_SpecularIntensity", 0.04f);
                mat.SetFloat("_ReflectionStrength", 0.22f);
                mat.SetFloat("_Cull", (float)CullMode.Back);
            }
            return mat;
        }

        public static Material CreateParticleMaterial(Texture2D flake)
        {
            var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null)
                shader = Shader.Find("Universal Render Pipeline/Unlit");
            var mat = new Material(shader) { name = "SnowParticle" };
            mat.SetTexture("_BaseMap", flake);
            mat.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.9f));
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = 3000;
            mat.SetOverrideTag("RenderType", "Transparent");
            return mat;
        }

        static void DrawBitmapText(Texture2D tex, string text, Color fill, Color shadow)
        {
            const int gw = 5;
            const int gh = 7;
            int scale = Mathf.Max(3, tex.height / 18);
            int totalW = text.Length * (gw + 1) * scale;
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
                        FillRect(tex, gx + col * scale + 1, oy + (gh - 1 - row) * scale - 1, scale, scale, shadow);
                        FillRect(tex, gx + col * scale, oy + (gh - 1 - row) * scale, scale, scale, fill);
                    }
                }
            }
        }

        static void FillRect(Texture2D tex, int x, int y, int w, int h, Color c)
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
            switch (c)
            {
                case 'A': return new byte[] { 0x0E, 0x11, 0x11, 0x1F, 0x11, 0x11, 0x11 };
                case 'C': return new byte[] { 0x0E, 0x11, 0x10, 0x10, 0x10, 0x11, 0x0E };
                case 'H': return new byte[] { 0x11, 0x11, 0x11, 0x1F, 0x11, 0x11, 0x11 };
                case 'I': return new byte[] { 0x0E, 0x04, 0x04, 0x04, 0x04, 0x04, 0x0E };
                case 'M': return new byte[] { 0x11, 0x1B, 0x15, 0x15, 0x11, 0x11, 0x11 };
                case 'R': return new byte[] { 0x1E, 0x11, 0x11, 0x1E, 0x14, 0x12, 0x11 };
                case 'S': return new byte[] { 0x0F, 0x10, 0x10, 0x0E, 0x01, 0x01, 0x1E };
                case 'T': return new byte[] { 0x1F, 0x04, 0x04, 0x04, 0x04, 0x04, 0x04 };
                case '0': return new byte[] { 0x0E, 0x11, 0x13, 0x15, 0x19, 0x11, 0x0E };
                case '2': return new byte[] { 0x0E, 0x11, 0x01, 0x06, 0x08, 0x10, 0x1F };
                case '6': return new byte[] { 0x0E, 0x10, 0x10, 0x1E, 0x11, 0x11, 0x0E };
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
