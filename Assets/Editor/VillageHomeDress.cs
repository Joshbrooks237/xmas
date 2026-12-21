using UnityEditor;
using UnityEngine;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Adds fascia, soffits, sills, and porch thickness to the existing family homes
    /// without rebuilding prefabs or touching Sharon's pavilion.
    /// </summary>
    public static class VillageHomeDress
    {
        public static void Apply()
        {
            var palette = VillageLook.CreatePalette();
            DressDavid(palette);
            DressRobert(palette);
            DressHarvey("Alan Harvey Residence", palette, 0.168f, 0.128f, 0.100f, 0.068f);
            DressHarvey("John Harvey Residence", palette, 0.192f, 0.140f, 0.092f, 0.050f);
            DressMaguire(palette);
        }

        static void DressDavid(VillageLook.Palette p)
        {
            var home = ResetDress("David and Dori Retreat");
            if (home == null)
                return;

            var b = new VillageMeshBaker();
            FasciaLoop(b, p.DarkTimber, 0.206f, 0.156f, 0.132f, 0.016f, 0.010f);
            SoffitLoop(b, p.Timber, 0.206f, 0.156f, 0.128f, 0.016f);
            b.Box(p.DarkTimber, new Vector3(0f, 0.214f, 0f), new Vector3(0.016f, 0.012f, 0.162f));
            WindowSill(b, p.Timber, new Vector3(-0.054f, 0.036f, -0.074f), 0.030f);
            WindowSill(b, p.Timber, new Vector3(0.054f, 0.036f, -0.074f), 0.030f);
            WindowSill(b, p.DarkTimber, new Vector3(-0.048f, 0.100f, -0.070f), 0.026f);
            WindowSill(b, p.DarkTimber, new Vector3(0.048f, 0.100f, -0.070f), 0.026f);
            b.Box(p.Stone, new Vector3(0f, 0.006f, 0f), new Vector3(0.216f, 0.010f, 0.166f));
            PorchLip(b, p.Timber, p.Stone, 0.132f, 0.050f, -0.096f);
            b.Apply(home, "DavidDress");
            AddHomeLight(home, new Vector3(0f, 0.070f, -0.090f), 1.05f, 0.080f);
        }

        static void DressRobert(VillageLook.Palette p)
        {
            var home = ResetDress("Robert Residence");
            if (home == null)
                return;

            var b = new VillageMeshBaker();
            b.Box(p.Steel, new Vector3(0f, 0.098f, 0f), new Vector3(0.234f, 0.012f, 0.156f));
            b.Box(p.WhiteTrim, new Vector3(0f, 0.136f, 0.010f), new Vector3(0.176f, 0.008f, 0.118f));
            b.Box(p.Steel, new Vector3(0.012f, 0.142f, 0.010f), new Vector3(0.172f, 0.006f, 0.114f));
            b.Box(p.Chrome, new Vector3(0.004f, 0.050f, -0.062f), new Vector3(0.176f, 0.004f, 0.004f));
            b.Box(p.Steel, new Vector3(0f, 0.006f, 0f), new Vector3(0.234f, 0.010f, 0.156f));
            b.Box(p.WhiteTrim, new Vector3(-0.062f, 0.014f, -0.078f), new Vector3(0.070f, 0.008f, 0.036f));
            b.Apply(home, "RobertDress");
            AddHomeLight(home, new Vector3(-0.020f, 0.060f, -0.080f), 0.95f, 0.078f);
        }

        static void DressHarvey(string name, VillageLook.Palette p, float w, float d, float wallTop, float rise)
        {
            var home = ResetDress(name);
            if (home == null)
                return;

            var b = new VillageMeshBaker();
            FasciaLoop(b, p.DarkTimber, w + 0.024f, d + 0.024f, wallTop - 0.006f, 0.014f, 0.009f);
            SoffitLoop(b, p.DarkTimber, w + 0.024f, d + 0.024f, wallTop - 0.010f, 0.014f);
            b.Box(p.DarkTimber, new Vector3(0f, wallTop + rise, 0f), new Vector3(0.012f, 0.010f, d + 0.030f));
            WindowSill(b, p.WhiteTrim, new Vector3(0.000f, 0.040f, -d * 0.5f - 0.006f), 0.028f);
            b.Box(p.Stone, new Vector3(0f, 0.005f, 0f), new Vector3(w + 0.030f, 0.008f, d + 0.030f));
            PorchLip(b, p.Cedar, p.Stone, w * 0.74f, 0.042f, -d * 0.5f - 0.028f);
            b.Apply(home, name.Replace(" ", "") + "Dress");
            AddHomeLight(home, new Vector3(0f, 0.058f, -d * 0.5f - 0.030f), 1.00f, 0.076f);
        }

        static void DressMaguire(VillageLook.Palette p)
        {
            var home = ResetDress("Karen and Mike Ranch");
            if (home == null)
                return;

            var b = new VillageMeshBaker();
            b.Box(p.DarkTimber, new Vector3(0f, 0.090f, -0.086f), new Vector3(0.300f, 0.010f, 0.010f));
            b.Box(p.DarkTimber, new Vector3(0f, 0.120f, 0.086f), new Vector3(0.300f, 0.010f, 0.010f));
            b.Box(p.Timber, new Vector3(0f, 0.086f, -0.080f), new Vector3(0.286f, 0.006f, 0.018f));
            b.Box(p.Timber, new Vector3(0f, 0.116f, 0.080f), new Vector3(0.286f, 0.006f, 0.018f));
            WindowSill(b, p.Bronze, new Vector3(0.042f, 0.040f, -0.068f), 0.032f);
            WindowSill(b, p.Bronze, new Vector3(0.092f, 0.040f, -0.068f), 0.028f);
            WindowSill(b, p.Bronze, new Vector3(-0.092f, 0.040f, -0.068f), 0.028f);
            b.Box(p.Stone, new Vector3(0f, 0.005f, 0f), new Vector3(0.296f, 0.008f, 0.156f));
            PorchLip(b, p.Timber, p.Stone, 0.250f, 0.048f, -0.092f);
            b.Apply(home, "MaguireDress");
            AddHomeLight(home, new Vector3(-0.020f, 0.056f, -0.090f), 1.05f, 0.090f);
        }

        static GameObject ResetDress(string homeName)
        {
            var homeGo = GameObject.Find(homeName);
            if (homeGo == null)
                return null;

            var existing = homeGo.transform.Find("Architecture Dress");
            if (existing != null)
                Object.DestroyImmediate(existing.gameObject);

            var dress = new GameObject("Architecture Dress");
            dress.transform.SetParent(homeGo.transform, false);
            return dress;
        }

        static void FasciaLoop(VillageMeshBaker b, Material mat, float width, float depth, float y, float overhang, float thick)
        {
            float hw = width * 0.5f + overhang;
            float hd = depth * 0.5f + overhang;
            b.Box(mat, new Vector3(0f, y, -hd), new Vector3(hw * 2f, thick, 0.008f));
            b.Box(mat, new Vector3(0f, y, hd), new Vector3(hw * 2f, thick, 0.008f));
            b.Box(mat, new Vector3(-hw, y, 0f), new Vector3(0.008f, thick, hd * 2f));
            b.Box(mat, new Vector3(hw, y, 0f), new Vector3(0.008f, thick, hd * 2f));
        }

        static void SoffitLoop(VillageMeshBaker b, Material mat, float width, float depth, float y, float overhang)
        {
            float hw = width * 0.5f + overhang * 0.7f;
            float hd = depth * 0.5f + overhang * 0.7f;
            b.Box(mat, new Vector3(0f, y, -hd), new Vector3(hw * 2f, 0.004f, 0.016f));
            b.Box(mat, new Vector3(0f, y, hd), new Vector3(hw * 2f, 0.004f, 0.016f));
        }

        static void WindowSill(VillageMeshBaker b, Material mat, Vector3 pos, float width)
        {
            b.Box(mat, pos, new Vector3(width, 0.005f, 0.012f));
        }

        static void PorchLip(VillageMeshBaker b, Material wood, Material stone, float width, float depth, float z)
        {
            b.Box(stone, new Vector3(0f, 0.010f, z), new Vector3(width + 0.012f, 0.008f, depth));
            b.Box(wood, new Vector3(0f, 0.016f, z), new Vector3(width, 0.006f, depth - 0.006f));
        }

        static void AddHomeLight(GameObject dress, Vector3 localPos, float intensity, float range)
        {
            var go = new GameObject("Porch Fill");
            go.transform.SetParent(dress.transform, false);
            go.transform.localPosition = localPos;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.80f, 0.50f);
            light.intensity = Mathf.Clamp(intensity * 0.52f, 0.42f, 0.62f);
            light.range = Mathf.Clamp(range, 0.10f, 0.16f);
            light.shadows = LightShadows.None;
        }
    }
}
