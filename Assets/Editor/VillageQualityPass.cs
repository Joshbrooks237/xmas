using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Second-stage material, lighting, and URP polish after the neighborhood layout exists.
    /// </summary>
    public static class VillageQualityPass
    {
        public static void Apply()
        {
            ImproveMaterials();
            ImproveLighting();
            ImproveUrp();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), "Assets/Scenes/SnowGlobe.unity");
        }

        static void ImproveMaterials()
        {
            Tune("Assets/Materials/Village/VillageTimber.mat", 0.03f, 0.28f);
            Tune("Assets/Materials/Village/VillageStone.mat", 0.04f, 0.22f);
            Tune("Assets/Materials/Village/VillageShingle.mat", 0.06f, 0.16f);
            Tune("Assets/Materials/Village/VillagePath.mat", 0.03f, 0.18f);
            Tune("Assets/Materials/Village/VillageStreet.mat", 0.04f, 0.18f);
            Tune("Assets/Materials/Village/VillageSidewalk.mat", 0.03f, 0.22f);
            Tint("Assets/Materials/Village/VillageStreet.mat", new Color(0.58f, 0.44f, 0.36f));
            Tint("Assets/Materials/Village/VillageSidewalk.mat", new Color(0.90f, 0.86f, 0.78f));
            Tune("Assets/Materials/Snow.mat", 0.02f, 0.28f);
            SoftenEmission("Assets/Materials/Village/VillageWarmWindow.mat", new Color(2.15f, 1.22f, 0.42f));
            SoftenEmission("Assets/Materials/Village/VillageHarveyWindow.mat", new Color(2.05f, 1.12f, 0.38f));
            SoftenEmission("Assets/Materials/Village/VillageRanchWindow.mat", new Color(2.00f, 1.08f, 0.36f));
            SoftenEmission("Assets/Materials/Village/VillageLantern.mat", new Color(1.85f, 1.18f, 0.48f));
            SoftenEmission("Assets/Materials/Village/DeniseWarmWindow.mat", new Color(1.85f, 1.12f, 0.38f));
            VillageHomeDress.Apply();
        }

        static void ImproveLighting()
        {
            var presentation = Object.FindFirstObjectByType<SnowGlobePresentation>();
            if (presentation != null)
            {
                var so = new SerializedObject(presentation);
                so.FindProperty("fogColor").colorValue = new Color(0.60f, 0.68f, 0.80f, 1f);
                so.FindProperty("fogDensity").floatValue = 0.010f;
                so.FindProperty("ambientSky").colorValue = new Color(0.62f, 0.70f, 0.84f);
                so.FindProperty("ambientEquator").colorValue = new Color(0.52f, 0.50f, 0.48f);
                so.FindProperty("ambientGround").colorValue = new Color(0.28f, 0.27f, 0.26f);
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.62f, 0.70f, 0.84f);
            RenderSettings.ambientEquatorColor = new Color(0.52f, 0.50f, 0.48f);
            RenderSettings.ambientGroundColor = new Color(0.28f, 0.27f, 0.26f);

            Light[] lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
            foreach (var light in lights)
            {
                if (light.type == LightType.Directional && light.name.Contains("Moon"))
                {
                    light.color = new Color(0.74f, 0.82f, 0.96f);
                    light.intensity = 1.12f;
                    light.shadows = LightShadows.Soft;
                }
            }

            var tree = GameObject.Find("Communal Christmas Tree");
            if (tree != null)
            {
                Transform glow = tree.transform.Find("Tree Glow");
                if (glow == null)
                {
                    var go = new GameObject("Tree Glow");
                    go.transform.SetParent(tree.transform, false);
                    go.transform.localPosition = new Vector3(0f, 0.12f, 0f);
                    glow = go.transform;
                    go.AddComponent<Light>();
                }

                var light = glow.GetComponent<Light>();
                light.type = LightType.Point;
                light.color = new Color(1f, 0.82f, 0.50f);
                light.intensity = 1.15f;
                light.range = 0.28f;
                light.shadows = LightShadows.None;
            }
        }

        static void ImproveUrp()
        {
            TunePipeline("Assets/Settings/PC_RPAsset.asset", 1f, 2048, false, 2);
            TunePipeline("Assets/Settings/Mobile_RPAsset.asset", 0.90f, 1024, false, 1);

            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Settings/SnowGlobeVolumeProfile.asset");
            if (profile != null && profile.TryGet(out Bloom bloom))
            {
                bloom.threshold.Override(1.12f);
                bloom.intensity.Override(0.10f);
                bloom.scatter.Override(0.52f);
                EditorUtility.SetDirty(profile);
            }
        }

        static void TunePipeline(string path, float renderScale, int shadowRes, bool additionalShadows, int cascades)
        {
            var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
            if (asset == null)
                return;
            asset.renderScale = renderScale;
            asset.shadowDistance = path.Contains("PC") ? 16f : 12f;
            var so = new SerializedObject(asset);
            so.FindProperty("m_MainLightShadowmapResolution").intValue = shadowRes;
            so.FindProperty("m_AdditionalLightShadowsSupported").boolValue = false;
            so.FindProperty("m_ShadowCascadeCount").intValue = cascades;
            so.FindProperty("m_SoftShadowsSupported").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
        }

        static void Tint(string path, Color color)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
                return;
            mat.SetColor("_BaseColor", color);
            EditorUtility.SetDirty(mat);
        }

        static void Tune(string path, float metallic, float smoothness)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
                return;
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(mat);
        }

        static void SoftenEmission(string path, Color emission)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
                return;
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emission);
            EditorUtility.SetDirty(mat);
        }
    }
}
