using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Play-mode isolation of the white light burst on the snow globe.
    /// Drop Logs/light-orb-run.flag to start automatically after compile.
    /// </summary>
    [InitializeOnLoad]
    public static class LightOrbDiagnose
    {
        const string ScenePath = "Assets/Scenes/SnowGlobe.unity";
        const string FlagPath = "Logs/light-orb-run.flag";
        const string ReportPath = "Logs/light-orb-diagnose.txt";
        const string ShotDir = "Logs/light-orb";
        const string RunningKey = "SnowGlobe.LightOrb.Running";
        const string StepKey = "SnowGlobe.LightOrb.Step";
        const string PlayStartKey = "SnowGlobe.LightOrb.PlayStart";
        const string WorstYawKey = "SnowGlobe.LightOrb.WorstYaw";
        const string WorstScoreKey = "SnowGlobe.LightOrb.WorstScore";

        static readonly float[] SweepYaws = { 0f, 16f, 40f, 70f, 110f, 160f, 210f, 250f, 300f, 340f };

        static LightOrbDiagnose()
        {
            EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged += OnPlayMode;
        }

        [MenuItem("Snow Globe/Diagnose Light Orb")]
        public static void RunFromMenu()
        {
            Begin();
        }

        static bool Running
        {
            get { return SessionState.GetBool(RunningKey, false); }
            set { SessionState.SetBool(RunningKey, value); }
        }

        static void Tick()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
                return;

            if (!Running && File.Exists(FlagPath))
            {
                File.Delete(FlagPath);
                Begin();
                return;
            }

            if (Running && EditorApplication.isPlaying)
                TickPlay();
        }

        static void Begin()
        {
            if (Running)
                return;

            Directory.CreateDirectory("Logs");
            Directory.CreateDirectory(ShotDir);
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            RestoreGlobeShell();
            File.WriteAllText(ReportPath, "Light orb diagnose started\n");
            SessionState.SetInt(StepKey, 0);
            SessionState.SetFloat(WorstYawKey, 16f);
            SessionState.SetInt(WorstScoreKey, 0);
            Running = true;
            if (EditorApplication.isPlaying)
                EditorApplication.isPlaying = false;
            else
                EditorApplication.isPlaying = true;
        }

        static void OnPlayMode(PlayModeStateChange state)
        {
            if (!Running)
                return;

            if (state == PlayModeStateChange.EnteredPlayMode)
            {
                SessionState.SetFloat(PlayStartKey, (float)EditorApplication.timeSinceStartup);
                SessionState.SetInt(StepKey, 0);
            }
            else if (state == PlayModeStateChange.EnteredEditMode && SessionState.GetInt(StepKey, 0) >= 90)
            {
                Running = false;
            }
        }

        static void TickPlay()
        {
            float started = SessionState.GetFloat(PlayStartKey, 0f);
            if (started <= 0f)
            {
                SessionState.SetFloat(PlayStartKey, (float)EditorApplication.timeSinceStartup);
                return;
            }

            float elapsed = (float)EditorApplication.timeSinceStartup - started;
            int step = SessionState.GetInt(StepKey, 0);

            if (step == 0)
            {
                if (elapsed < 1.6f)
                    return;
                PrepareCamera();
                DumpScene(AppendReport);
                SessionState.SetInt(StepKey, 1);
                return;
            }

            if (step >= 1 && step <= SweepYaws.Length)
            {
                float yaw = SweepYaws[step - 1];
                SetYaw(yaw);
                int score = Capture("sweep-" + yaw.ToString("000"), AppendReport);
                if (score > SessionState.GetInt(WorstScoreKey, 0))
                {
                    SessionState.SetInt(WorstScoreKey, score);
                    SessionState.SetFloat(WorstYawKey, yaw);
                }
                SessionState.SetInt(StepKey, step + 1);
                return;
            }

            if (step == SweepYaws.Length + 1)
            {
                float worst = SessionState.GetFloat(WorstYawKey, 16f);
                SetYaw(worst);
                AppendReport("Worst yaw " + worst + " score " + SessionState.GetInt(WorstScoreKey, 0) + "\n");
                SessionState.SetInt(StepKey, 40);
                return;
            }

            if (step >= 40 && step < 40 + Isolations.Length)
            {
                Isolation iso = Isolations[step - 40];
                RestoreAll();
                iso.Apply();
                SetYaw(SessionState.GetFloat(WorstYawKey, 16f));
                Capture("iso-" + iso.Name, AppendReport);
                SessionState.SetInt(StepKey, step + 1);
                return;
            }

            if (step >= 40 + Isolations.Length)
            {
                RestoreAll();
                AppendReport("Diagnose complete\n");
                SessionState.SetInt(StepKey, 90);
                EditorApplication.isPlaying = false;
            }
        }

        struct Isolation
        {
            public string Name;
            public System.Action Apply;
        }

        static readonly Isolation[] Isolations =
        {
            new Isolation { Name = "all-on", Apply = () => { } },
            new Isolation { Name = "no-warm-interior", Apply = () => SetActive("Warm Interior Glow", false) },
            new Isolation { Name = "no-warm-fill", Apply = () => SetActive("Warm Fill", false) },
            new Isolation { Name = "no-cool-rim", Apply = () => SetActive("Cool Rim", false) },
            new Isolation { Name = "no-moon", Apply = () => SetActive("Moon Key", false) },
            new Isolation { Name = "no-sharon-lights", Apply = DisableSharonLights },
            new Isolation { Name = "no-point-lights", Apply = DisablePointLights },
            new Isolation { Name = "no-gold", Apply = DisableGold },
            new Isolation { Name = "no-snow", Apply = () => SetActive("Snowfall", false) },
            new Isolation { Name = "no-glass", Apply = () => { SetActive("Glass Outer", false); SetActive("Glass Inner", false); } },
            new Isolation { Name = "no-haze", Apply = () => SetActive("Interior Haze", false) },
            new Isolation { Name = "no-probe", Apply = () => SetActive("Globe Reflection Probe", false) },
            new Isolation { Name = "no-post", Apply = DisablePost },
            new Isolation { Name = "no-fog", Apply = () => RenderSettings.fog = false }
        };

        static void PrepareCamera()
        {
            var orbit = Object.FindFirstObjectByType<SnowGlobeOrbitCamera>();
            if (orbit != null)
            {
                orbit.ControlsActive = false;
                orbit.RestoreDefaultView();
            }
        }

        static void SetYaw(float yaw)
        {
            Camera cam = Camera.main;
            if (cam == null)
                return;
            Vector3 focus = new Vector3(0f, 2.12f, 0f);
            Quaternion rotation = Quaternion.Euler(7.5f, yaw, 0f);
            cam.transform.position = focus + rotation * (Vector3.back * 8.35f);
            cam.transform.rotation = Quaternion.LookRotation(focus - cam.transform.position, Vector3.up);
        }

        static int Capture(string name, System.Action<string> log)
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                log(name + " skipped: no camera\n");
                return 0;
            }

            const int width = 960;
            const int height = 540;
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

            Color32[] pixels = tex.GetPixels32();
            int hot = 0;
            int maxL = 0;
            for (int i = 0; i < pixels.Length; i++)
            {
                int l = (pixels[i].r * 3 + pixels[i].g * 6 + pixels[i].b) / 10;
                if (l > maxL) maxL = l;
                if (pixels[i].r > 245 && pixels[i].g > 245 && pixels[i].b > 245)
                    hot++;
            }

            File.WriteAllBytes(Path.Combine(ShotDir, name + ".png"), tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            rt.Release();
            Object.DestroyImmediate(rt);
            log(name + " hot=" + hot + " maxL=" + maxL + "\n");
            return hot;
        }

        static void DumpScene(System.Action<string> log)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Lights:");
            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                sb.Append(light.gameObject.name)
                    .Append(" type=").Append(light.type)
                    .Append(" intensity=").Append(light.intensity.ToString("0.###"))
                    .Append(" range=").Append(light.range.ToString("0.###"))
                    .Append(" pos=").Append(light.transform.position.ToString("F2"))
                    .Append(" active=").Append(light.isActiveAndEnabled)
                    .AppendLine();
            }

            sb.AppendLine("Shell:");
            foreach (string name in new[] { "Glass Outer", "Glass Inner", "Interior Haze", "Snowfall", "Gold Ring", "Glass Collar" })
            {
                GameObject go = FindNamed(name);
                sb.Append(name).Append(" found=").Append(go != null)
                    .Append(" active=").Append(go != null && go.activeInHierarchy)
                    .AppendLine();
            }

            log(sb.ToString());
        }

        static void RestoreGlobeShell()
        {
            SetActive("Glass Outer", true);
            SetActive("Glass Inner", true);
            SetActive("Interior Haze", true);
        }

        static void RestoreAll()
        {
            RestoreGlobeShell();
            SetActive("Warm Interior Glow", true);
            SetActive("Warm Fill", true);
            SetActive("Cool Rim", true);
            SetActive("Moon Key", true);
            SetActive("Snowfall", true);
            SetActive("Globe Reflection Probe", true);
            SetActive("Gold Ring", true);
            SetActive("Glass Collar", true);
            RenderSettings.fog = true;
            EnableSharonLights();
            EnableGold();
            EnablePost();
        }

        static void SetActive(string name, bool active)
        {
            GameObject go = FindNamed(name);
            if (go != null)
                go.SetActive(active);
        }

        static GameObject FindNamed(string name)
        {
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (t.name == name)
                    return t.gameObject;
            }
            return null;
        }

        static void DisableSharonLights()
        {
            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (light.type == LightType.Point && light.range < 0.5f)
                    light.enabled = false;
            }
        }

        static void EnableSharonLights()
        {
            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (light.type == LightType.Point && light.range < 0.5f)
                    light.enabled = true;
            }
        }

        static void DisablePointLights()
        {
            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (light.type == LightType.Point)
                    light.enabled = false;
            }
        }

        static void DisableGold()
        {
            foreach (var renderer in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                if (renderer.sharedMaterial != null && renderer.sharedMaterial.name.Contains("AntiqueGold"))
                    renderer.enabled = false;
            }
        }

        static void EnableGold()
        {
            foreach (var renderer in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (renderer.sharedMaterial != null && renderer.sharedMaterial.name.Contains("AntiqueGold"))
                    renderer.enabled = true;
            }
        }

        static void DisablePost()
        {
            Camera cam = Camera.main;
            if (cam == null)
                return;
            var extra = cam.GetUniversalAdditionalCameraData();
            if (extra != null)
                extra.renderPostProcessing = false;
        }

        static void EnablePost()
        {
            Camera cam = Camera.main;
            if (cam == null)
                return;
            var extra = cam.GetUniversalAdditionalCameraData();
            if (extra != null)
                extra.renderPostProcessing = true;
        }

        static void AppendReport(string text)
        {
            File.AppendAllText(ReportPath, text);
        }
    }
}
