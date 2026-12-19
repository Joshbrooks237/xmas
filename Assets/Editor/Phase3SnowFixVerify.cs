using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Phase 3 Play-mode verification after the snowfall velocity-curve fix.
    /// Drop Logs/phase3-snowfix-run.flag to start automatically after compile.
    /// SessionState keeps the run alive across the Play-mode domain reload.
    /// </summary>
    [InitializeOnLoad]
    public static class Phase3SnowFixVerify
    {
        const string ScenePath = "Assets/Scenes/SnowGlobe.unity";
        const string FlagPath = "Logs/phase3-snowfix-run.flag";
        const string ReportPath = "Logs/phase3-snowfix-verify.txt";
        const string PreviewPath = "Assets/Generated/phase3-preview-after-snowfix.png";
        const string PlayPreviewPath = "Logs/phase3-verify/playmode-after-snowfix.png";
        const string RunningKey = "SnowGlobe.Phase3SnowFix.Running";
        const string StepKey = "SnowGlobe.Phase3SnowFix.Step";
        const string VelKey = "SnowGlobe.Phase3SnowFix.Vel";
        const string OtherKey = "SnowGlobe.Phase3SnowFix.Other";
        const string WarnKey = "SnowGlobe.Phase3SnowFix.Warn";
        const string WarnTextKey = "SnowGlobe.Phase3SnowFix.WarnText";
        const string ErrorTextKey = "SnowGlobe.Phase3SnowFix.ErrorText";
        const string CurveKey = "SnowGlobe.Phase3SnowFix.Curves";
        const string OrbitKey = "SnowGlobe.Phase3SnowFix.Orbit";
        const string ZoomKey = "SnowGlobe.Phase3SnowFix.Zoom";
        const string DistBeforeKey = "SnowGlobe.Phase3SnowFix.DistBefore";
        const string DistAfterKey = "SnowGlobe.Phase3SnowFix.DistAfter";
        const string PlayStartKey = "SnowGlobe.Phase3SnowFix.PlayStart";

        static Vector3 _camBeforeOrbit;
        static Vector3 _camAfterOrbit;
        static float _startYaw;
        static float _startDist;

        static Phase3SnowFixVerify()
        {
            EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged += OnPlayMode;
            Application.logMessageReceived += OnLog;
        }

        [MenuItem("Snow Globe/Verify Phase 3 Snow Fix")]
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
            Directory.CreateDirectory("Logs/phase3-verify");
            Directory.CreateDirectory("Assets/Generated");

            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            SessionState.SetInt(VelKey, 0);
            SessionState.SetInt(OtherKey, 0);
            SessionState.SetInt(WarnKey, 0);
            SessionState.SetString(WarnTextKey, "");
            SessionState.SetString(ErrorTextKey, "");
            SessionState.SetString(CurveKey, "");
            SessionState.SetInt(StepKey, 0);
            SessionState.SetFloat(OrbitKey, 0f);
            SessionState.SetFloat(ZoomKey, 0f);
            SessionState.SetFloat(DistBeforeKey, 0f);
            SessionState.SetFloat(DistAfterKey, 0f);
            Running = true;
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
            else if (state == PlayModeStateChange.EnteredEditMode)
            {
                Finish();
            }
        }

        static void TickPlay()
        {
            float started = SessionState.GetFloat(PlayStartKey, 0f);
            if (started <= 0f)
            {
                SessionState.SetFloat(PlayStartKey, (float)EditorApplication.timeSinceStartup);
                started = SessionState.GetFloat(PlayStartKey, 0f);
            }

            double elapsed = EditorApplication.timeSinceStartup - started;
            int step = SessionState.GetInt(StepKey, 0);
            Camera cam = Camera.main;
            var orbit = Object.FindFirstObjectByType<SnowGlobeOrbitCamera>();

            if (step == 0 && elapsed >= 1.25)
            {
                InspectCurves();
                CapturePlayPreview();
                if (cam != null)
                    _camBeforeOrbit = cam.transform.position;
                if (orbit != null)
                {
                    var flags = BindingFlags.Instance | BindingFlags.NonPublic;
                    var type = typeof(SnowGlobeOrbitCamera);
                    FieldInfo yaw = type.GetField("_targetYaw", flags);
                    FieldInfo dist = type.GetField("_targetDistance", flags);
                    if (yaw != null && dist != null)
                    {
                        _startYaw = (float)yaw.GetValue(orbit);
                        _startDist = (float)dist.GetValue(orbit);
                        yaw.SetValue(orbit, _startYaw + 28f);
                    }
                }
                SessionState.SetInt(StepKey, 1);
                return;
            }

            if (step == 1 && elapsed >= 2.1)
            {
                if (cam != null)
                    _camAfterOrbit = cam.transform.position;
                SessionState.SetFloat(OrbitKey, Vector3.Distance(_camBeforeOrbit, _camAfterOrbit));
                if (orbit != null)
                {
                    var flags = BindingFlags.Instance | BindingFlags.NonPublic;
                    FieldInfo dist = typeof(SnowGlobeOrbitCamera).GetField("_targetDistance", flags);
                    FieldInfo distNow = typeof(SnowGlobeOrbitCamera).GetField("_distance", flags);
                    if (dist != null)
                    {
                        float before = distNow != null ? (float)distNow.GetValue(orbit) : _startDist;
                        SessionState.SetFloat(DistBeforeKey, before);
                        dist.SetValue(orbit, Mathf.Max(6.1f, (_startDist > 0f ? _startDist : before) - 1.4f));
                    }
                }
                SessionState.SetInt(StepKey, 2);
                return;
            }

            if (step == 2 && elapsed >= 3.0)
            {
                if (cam != null)
                    SessionState.SetFloat(ZoomKey, Vector3.Distance(_camAfterOrbit, cam.transform.position));
                if (orbit != null)
                {
                    var flags = BindingFlags.Instance | BindingFlags.NonPublic;
                    var type = typeof(SnowGlobeOrbitCamera);
                    FieldInfo yaw = type.GetField("_targetYaw", flags);
                    FieldInfo dist = type.GetField("_targetDistance", flags);
                    FieldInfo distNow = type.GetField("_distance", flags);
                    if (yaw != null && _startYaw != 0f)
                        yaw.SetValue(orbit, _startYaw);
                    if (dist != null && _startDist > 0f)
                        dist.SetValue(orbit, _startDist);
                    SessionState.SetFloat(DistAfterKey, distNow != null ? (float)distNow.GetValue(orbit) : 0f);
                }
                SessionState.SetInt(StepKey, 3);
                return;
            }

            if (step < 3 || elapsed < 4.5)
                return;

            InspectCurves();
            EditorApplication.isPlaying = false;
        }

        static void InspectCurves()
        {
            var snowfall = GameObject.Find("Snowfall");
            if (snowfall == null)
            {
                SessionState.SetString(CurveKey, "Snowfall object missing.");
                return;
            }

            var ps = snowfall.GetComponent<ParticleSystem>();
            var vel = ps.velocityOverLifetime;
            SessionState.SetString(CurveKey,
                "enabled=" + vel.enabled +
                " x=" + vel.x.mode +
                " y=" + vel.y.mode +
                " z=" + vel.z.mode +
                " orbitalX=" + vel.orbitalX.mode +
                " orbitalY=" + vel.orbitalY.mode +
                " orbitalZ=" + vel.orbitalZ.mode +
                " radial=" + vel.radial.mode +
                " xRange=" + vel.x.constantMin.ToString("F3") + ".." + vel.x.constantMax.ToString("F3") +
                " yRange=" + vel.y.constantMin.ToString("F3") + ".." + vel.y.constantMax.ToString("F3") +
                " zRange=" + vel.z.constantMin.ToString("F3") + ".." + vel.z.constantMax.ToString("F3"));
        }

        static void CapturePlayPreview()
        {
            Camera cam = Camera.main;
            if (cam == null)
                return;

            const int width = 1280;
            const int height = 720;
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

            byte[] png = tex.EncodeToPNG();
            File.WriteAllBytes(PlayPreviewPath, png);
            File.WriteAllBytes(PreviewPath, png);
            Object.DestroyImmediate(tex);
            rt.Release();
            Object.DestroyImmediate(rt);
        }

        static void OnLog(string condition, string stackTrace, LogType type)
        {
            if (!Running || !EditorApplication.isPlaying)
                return;

            if (condition != null && condition.Contains("Particle Velocity curves must all be in the same mode"))
            {
                SessionState.SetInt(VelKey, SessionState.GetInt(VelKey, 0) + 1);
                return;
            }

            if (type == LogType.Warning)
            {
                SessionState.SetInt(WarnKey, SessionState.GetInt(WarnKey, 0) + 1);
                string text = SessionState.GetString(WarnTextKey, "");
                if (text.Length < 4000)
                    SessionState.SetString(WarnTextKey, text + condition + "\n");
            }
            else if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
            {
                SessionState.SetInt(OtherKey, SessionState.GetInt(OtherKey, 0) + 1);
                string text = SessionState.GetString(ErrorTextKey, "");
                if (text.Length < 4000)
                    SessionState.SetString(ErrorTextKey, text + condition + "\n");
            }
        }

        static void Finish()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Phase 3 snow-fix Play verification");
            sb.AppendLine("velocityCurveErrors=" + SessionState.GetInt(VelKey, 0));
            sb.AppendLine("otherErrors=" + SessionState.GetInt(OtherKey, 0));
            sb.AppendLine("warnings=" + SessionState.GetInt(WarnKey, 0));
            sb.AppendLine("curves=" + SessionState.GetString(CurveKey, ""));
            sb.AppendLine("orbitCameraDelta=" + SessionState.GetFloat(OrbitKey, 0f).ToString("F4"));
            sb.AppendLine("zoomCameraDelta=" + SessionState.GetFloat(ZoomKey, 0f).ToString("F4"));
            sb.AppendLine("distanceBefore=" + SessionState.GetFloat(DistBeforeKey, 0f).ToString("F3"));
            sb.AppendLine("distanceAfterZoom=" + SessionState.GetFloat(DistAfterKey, 0f).ToString("F3"));
            sb.AppendLine("preview=" + PreviewPath);
            sb.AppendLine("residences=");
            Check(sb, "David and Dori Retreat");
            Check(sb, "Robert Residence");
            Check(sb, "Sharon Hawaiian Residence");
            Check(sb, "Alan Harvey Residence");
            Check(sb, "John Harvey Residence");
            Check(sb, "Karen and Mike Ranch");
            Check(sb, "Communal Christmas Tree");
            Check(sb, "OrnamentBase");
            Check(sb, "Glass Outer");
            Check(sb, "Glass Inner");
            Check(sb, "Moon Key");
            Check(sb, "Warm Interior Glow");
            string errors = SessionState.GetString(ErrorTextKey, "");
            if (!string.IsNullOrEmpty(errors))
            {
                sb.AppendLine("errorDetails:");
                sb.Append(errors);
            }
            string warnings = SessionState.GetString(WarnTextKey, "");
            if (!string.IsNullOrEmpty(warnings))
            {
                sb.AppendLine("warningDetails:");
                sb.Append(warnings);
            }

            File.WriteAllText(ReportPath, sb.ToString());
            if (File.Exists(PreviewPath))
                AssetDatabase.ImportAsset(PreviewPath);
            Debug.Log(sb.ToString());
            Running = false;
        }

        static void Check(StringBuilder sb, string name)
        {
            sb.AppendLine((GameObject.Find(name) != null ? "OK  " : "MISSING  ") + name);
        }
    }
}
