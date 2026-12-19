using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Controlled Phase 3 composition experiment. Does not start Phase 4.
    /// Drive with Logs/phase3-compose-cmd.txt containing one command:
    /// capture-before | apply-scale | capture-scale | apply-terrain | capture-terrain |
    /// restore-terrain | play-verify | report-bounds
    /// Optional second line: village scale (default 1.32).
    /// </summary>
    [InitializeOnLoad]
    public static class Phase3CompositionExperiment
    {
        const string ScenePath = "Assets/Scenes/SnowGlobe.unity";
        const string CmdPath = "Logs/phase3-compose-cmd.txt";
        const string DonePath = "Logs/phase3-compose-done.txt";
        const string ReportPath = "Logs/phase3-compose-report.txt";
        const string RunningKey = "SnowGlobe.Phase3Compose.Running";
        const string StepKey = "SnowGlobe.Phase3Compose.Step";
        const string VelKey = "SnowGlobe.Phase3Compose.Vel";
        const string OtherKey = "SnowGlobe.Phase3Compose.Other";
        const string WarnKey = "SnowGlobe.Phase3Compose.Warn";
        const string ErrorTextKey = "SnowGlobe.Phase3Compose.ErrorText";
        const string CurveKey = "SnowGlobe.Phase3Compose.Curves";
        const string OrbitKey = "SnowGlobe.Phase3Compose.Orbit";
        const string ZoomKey = "SnowGlobe.Phase3Compose.Zoom";
        const string DistBeforeKey = "SnowGlobe.Phase3Compose.DistBefore";
        const string DistAfterKey = "SnowGlobe.Phase3Compose.DistAfter";
        const string PlayStartKey = "SnowGlobe.Phase3Compose.PlayStart";
        const string PlayPrefixKey = "SnowGlobe.Phase3Compose.PlayPrefix";

        static readonly Vector3 DefaultCamPos = new Vector3(1.15f, 2.55f, -8.25f);
        static readonly Vector3 DefaultLook = new Vector3(0f, 2.12f, 0f);
        static readonly Vector3 AngleCamPos = new Vector3(-1.6f, 3.05f, -6.6f);
        static readonly Vector3 AngleLook = new Vector3(0f, 1.35f, 0f);

        static Vector3 _camBeforeOrbit;
        static Vector3 _camAfterOrbit;
        static float _startYaw;
        static float _startDist;

        static Phase3CompositionExperiment()
        {
            EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged += OnPlayMode;
            Application.logMessageReceived += OnLog;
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

            if (!Running && File.Exists(CmdPath) && !EditorApplication.isPlaying)
            {
                string raw = File.ReadAllText(CmdPath).Trim();
                File.Delete(CmdPath);
                if (File.Exists(DonePath))
                    File.Delete(DonePath);
                RunCommand(raw);
                return;
            }

            if (Running && EditorApplication.isPlaying)
                TickPlay();
        }

        static void RunCommand(string raw)
        {
            Directory.CreateDirectory("Logs");
            Directory.CreateDirectory("Logs/phase3-compose");
            Directory.CreateDirectory("Assets/Generated");

            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            string[] lines = raw.Split(new[] { '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries);
            string cmd = lines[0].Trim();
            float scale = 1.32f;
            if (lines.Length > 1)
                float.TryParse(lines[1].Trim(), out scale);

            try
            {
                switch (cmd)
                {
                    case "capture-before":
                        CapturePair("before");
                        WriteDone("capture-before\n" + SnapshotValues() + BoundsReport());
                        break;
                    case "apply-scale":
                        ApplyVillageScale(scale, 0f);
                        SaveScene();
                        WriteDone("apply-scale " + scale.ToString("F2") + "\n" + SnapshotValues() + BoundsReport());
                        break;
                    case "apply-scale-seated":
                        ApplyVillageScale(scale, SeatedLift(scale));
                        SaveScene();
                        WriteDone("apply-scale-seated " + scale.ToString("F2") + " lift=" + SeatedLift(scale).ToString("F4") + "\n" + SnapshotValues() + BoundsReport());
                        break;
                    case "capture-scale":
                        CapturePair(lines.Length > 1 ? "scale-" + scale.ToString("0.00").Replace(".", "") : "scale-132");
                        WriteDone("capture-scale\n" + SnapshotValues() + BoundsReport());
                        break;
                    case "apply-terrain":
                        ApplyTerrainY(-1.14f);
                        SaveScene();
                        WriteDone("apply-terrain -1.14\n" + SnapshotValues() + BoundsReport());
                        break;
                    case "restore-terrain":
                        ApplyTerrainY(-1.28f);
                        SaveScene();
                        WriteDone("restore-terrain -1.28\n" + SnapshotValues() + BoundsReport());
                        break;
                    case "capture-terrain":
                        CapturePair("terrain-114");
                        WriteDone("capture-terrain\n" + SnapshotValues() + BoundsReport());
                        break;
                    case "capture-named":
                        CapturePair(lines.Length > 1 ? lines[1].Trim() : "named");
                        WriteDone("capture-named\n" + SnapshotValues() + BoundsReport());
                        break;
                    case "set-final":
                        // line2 = scale, line3 = villageY, line4 = terrainY
                        float villageY = lines.Length > 2 ? float.Parse(lines[2].Trim()) : 0f;
                        float terrainY = lines.Length > 3 ? float.Parse(lines[3].Trim()) : -1.28f;
                        ApplyVillageScale(scale, villageY);
                        ApplyTerrainY(terrainY);
                        SaveScene();
                        CapturePair("final");
                        WriteDone("set-final\n" + SnapshotValues() + BoundsReport());
                        break;
                    case "report-bounds":
                        WriteDone("report-bounds\n" + SnapshotValues() + BoundsReport());
                        break;
                    case "play-verify":
                        BeginPlay(lines.Length > 1 ? lines[1].Trim() : "final");
                        break;
                    default:
                        WriteDone("UNKNOWN COMMAND: " + cmd);
                        break;
                }
            }
            catch (System.Exception ex)
            {
                WriteDone("FAILED " + cmd + "\n" + ex);
                Debug.LogError(ex);
            }
        }

        static float SeatedLift(float scale)
        {
            // Keep the snow plane at Interior-local Y -1.28 after uniform Village scale.
            return -1.28f * (1f - scale);
        }

        static void ApplyVillageScale(float scale, float villageY)
        {
            var village = GameObject.Find("Village");
            if (village == null)
                throw new System.Exception("Village root missing.");
            village.transform.localScale = Vector3.one * scale;
            Vector3 p = village.transform.localPosition;
            village.transform.localPosition = new Vector3(p.x, villageY, p.z);
            EditorUtility.SetDirty(village);
        }

        static void ApplyTerrainY(float y)
        {
            var terrain = GameObject.Find("Snow Terrain");
            if (terrain == null)
                throw new System.Exception("Snow Terrain missing.");
            Vector3 p = terrain.transform.localPosition;
            terrain.transform.localPosition = new Vector3(p.x, y, p.z);
            EditorUtility.SetDirty(terrain);
        }

        static void SaveScene()
        {
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
        }

        static void CapturePair(string prefix)
        {
            Camera cam = Camera.main;
            if (cam == null)
                throw new System.Exception("Main Camera missing.");

            Vector3 savedPos = cam.transform.position;
            Quaternion savedRot = cam.transform.rotation;
            float savedFov = cam.fieldOfView;

            foreach (var particles in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
                particles.Simulate(3.5f, true, true);

            string defPath = "Assets/Generated/phase3-compose-" + prefix + "-default.png";
            string angPath = "Assets/Generated/phase3-compose-" + prefix + "-angle2.png";
            Capture(cam, defPath, DefaultCamPos, DefaultLook, 30f);
            Capture(cam, defPath, DefaultCamPos, DefaultLook, 30f);
            Capture(cam, angPath, AngleCamPos, AngleLook, 34f);

            cam.fieldOfView = savedFov;
            cam.transform.position = savedPos;
            cam.transform.rotation = savedRot;
            cam.fieldOfView = 30f;
            cam.transform.position = DefaultCamPos;
            cam.transform.LookAt(DefaultLook);
        }

        static void Capture(Camera cam, string path, Vector3 pos, Vector3 look, float fov)
        {
            cam.fieldOfView = fov;
            cam.transform.position = pos;
            cam.transform.LookAt(look);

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

            Directory.CreateDirectory("Assets/Generated");
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            rt.Release();
            Object.DestroyImmediate(rt);
            AssetDatabase.ImportAsset(path);
        }

        static string SnapshotValues()
        {
            var sb = new StringBuilder();
            var village = GameObject.Find("Village");
            var terrain = GameObject.Find("Snow Terrain");
            var orbit = Object.FindFirstObjectByType<SnowGlobeOrbitCamera>();
            Camera cam = Camera.main;
            sb.AppendLine("villageScale=" + (village != null ? village.transform.localScale.x.ToString("F3") : "missing"));
            sb.AppendLine("villageY=" + (village != null ? village.transform.localPosition.y.ToString("F4") : "missing"));
            sb.AppendLine("terrainY=" + (terrain != null ? terrain.transform.localPosition.y.ToString("F4") : "missing"));
            if (orbit != null)
            {
                var t = typeof(SnowGlobeOrbitCamera);
                var flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
                sb.AppendLine("distance=" + t.GetField("distance", flags).GetValue(orbit));
                sb.AppendLine("minDistance=" + t.GetField("minDistance", flags).GetValue(orbit));
            }
            sb.AppendLine("fov=" + (cam != null ? cam.fieldOfView.ToString("F1") : "missing"));
            return sb.ToString();
        }

        static string BoundsReport()
        {
            var sb = new StringBuilder();
            var interior = GameObject.Find("Interior");
            Vector3 glassCenter = interior != null ? interior.transform.position : new Vector3(0f, 2.18f, 0f);
            const float innerRadius = 2.0f * 0.975f;
            const float hazeRadius = 2.0f * 0.94f;

            string[] names =
            {
                "David and Dori Retreat",
                "Robert Residence",
                "Sharon Hawaiian Residence",
                "Alan Harvey Residence",
                "John Harvey Residence",
                "Karen and Mike Ranch",
                "Communal Christmas Tree",
                "BROOKS Entrance",
                "HARVEY Sign",
                "MAGUIRE Sign",
                "Roadside Travel Stop",
                "Robert Electric Sedan",
                "Maguire Pickup",
                "Village Edge Trees",
                "Snow Roads",
                "Village Square",
                "Brooks Estate",
                "Harvey Territory",
                "Maguire Territory"
            };

            float villageMaxR = 0f;
            float villageMaxY = float.MinValue;
            float villageMinY = float.MaxValue;
            int glassHits = 0;
            int hazeHits = 0;

            foreach (string name in names)
            {
                var go = GameObject.Find(name);
                if (go == null)
                {
                    sb.AppendLine("MISSING  " + name);
                    continue;
                }

                Bounds b = Encapsulate(go);
                float maxR = 0f;
                float maxY = float.MinValue;
                Vector3[] corners = Corners(b);
                bool hitGlass = false;
                bool hitHaze = false;
                foreach (var c in corners)
                {
                    float r = Vector3.Distance(c, glassCenter);
                    if (r > maxR) maxR = r;
                    if (c.y > maxY) maxY = c.y;
                    if (r > innerRadius) hitGlass = true;
                    if (r > hazeRadius) hitHaze = true;
                }

                if (b.max.y > villageMaxY) villageMaxY = b.max.y;
                if (b.min.y < villageMinY) villageMinY = b.min.y;
                float xz = Mathf.Sqrt(b.center.x * b.center.x + b.center.z * b.center.z);
                float extent = xz + Mathf.Max(b.extents.x, b.extents.z);
                if (extent > villageMaxR) villageMaxR = extent;
                if (hitGlass) glassHits++;
                if (hitHaze) hazeHits++;

                sb.AppendLine(
                    (hitGlass ? "GLASS  " : "OK     ") + name +
                    " xzR=" + extent.ToString("F3") +
                    " maxSphereR=" + maxR.ToString("F3") +
                    " y=" + b.min.y.ToString("F3") + ".." + b.max.y.ToString("F3") +
                    " haze=" + hitHaze);
            }

            var terrain = GameObject.Find("Snow Terrain");
            if (terrain != null)
            {
                Bounds tb = Encapsulate(terrain);
                sb.AppendLine("terrainBounds y=" + tb.min.y.ToString("F3") + ".." + tb.max.y.ToString("F3") +
                              " xz=" + tb.extents.x.ToString("F3"));
            }

            var ornament = GameObject.Find("OrnamentBase");
            if (ornament != null)
            {
                Bounds ob = Encapsulate(ornament);
                sb.AppendLine("baseBounds y=" + ob.min.y.ToString("F3") + ".." + ob.max.y.ToString("F3"));
                bool villageHitsBase = villageMinY < ob.max.y - 0.02f && villageMaxY > ob.min.y;
                sb.AppendLine("villageMinY=" + villageMinY.ToString("F3") + " villageMaxY=" + villageMaxY.ToString("F3"));
                sb.AppendLine("villageHitsBaseApprox=" + villageHitsBase);
            }

            // Pairwise residence spacing in XZ.
            string[] homes =
            {
                "David and Dori Retreat",
                "Robert Residence",
                "Sharon Hawaiian Residence",
                "Alan Harvey Residence",
                "John Harvey Residence",
                "Karen and Mike Ranch"
            };
            float minGap = float.MaxValue;
            string minPair = "";
            for (int i = 0; i < homes.Length; i++)
            {
                var a = GameObject.Find(homes[i]);
                if (a == null) continue;
                Bounds ba = Encapsulate(a);
                for (int j = i + 1; j < homes.Length; j++)
                {
                    var bgo = GameObject.Find(homes[j]);
                    if (bgo == null) continue;
                    Bounds bb = Encapsulate(bgo);
                    float dx = Mathf.Abs(ba.center.x - bb.center.x) - (ba.extents.x + bb.extents.x);
                    float dz = Mathf.Abs(ba.center.z - bb.center.z) - (ba.extents.z + bb.extents.z);
                    float gap = Mathf.Max(dx, dz);
                    sb.AppendLine("gap " + homes[i] + " | " + homes[j] + " = " + gap.ToString("F3"));
                    if (gap < minGap)
                    {
                        minGap = gap;
                        minPair = homes[i] + " / " + homes[j];
                    }
                }
            }

            sb.AppendLine("minResidenceGap=" + minGap.ToString("F3") + " pair=" + minPair);
            sb.AppendLine("villageMaxXz=" + villageMaxR.ToString("F3"));
            sb.AppendLine("glassHits=" + glassHits);
            sb.AppendLine("hazeHits=" + hazeHits);
            sb.AppendLine("innerGlassRadius=" + innerRadius.ToString("F3"));
            File.WriteAllText(ReportPath, sb.ToString());
            return sb.ToString();
        }

        static Bounds Encapsulate(GameObject go)
        {
            var renderers = go.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
                return new Bounds(go.transform.position, Vector3.zero);
            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                b.Encapsulate(renderers[i].bounds);
            return b;
        }

        static Vector3[] Corners(Bounds b)
        {
            Vector3 c = b.center;
            Vector3 e = b.extents;
            return new[]
            {
                c + new Vector3( e.x,  e.y,  e.z),
                c + new Vector3( e.x,  e.y, -e.z),
                c + new Vector3( e.x, -e.y,  e.z),
                c + new Vector3( e.x, -e.y, -e.z),
                c + new Vector3(-e.x,  e.y,  e.z),
                c + new Vector3(-e.x,  e.y, -e.z),
                c + new Vector3(-e.x, -e.y,  e.z),
                c + new Vector3(-e.x, -e.y, -e.z)
            };
        }

        static void BeginPlay(string prefix)
        {
            SessionState.SetInt(VelKey, 0);
            SessionState.SetInt(OtherKey, 0);
            SessionState.SetInt(WarnKey, 0);
            SessionState.SetString(ErrorTextKey, "");
            SessionState.SetString(CurveKey, "");
            SessionState.SetInt(StepKey, 0);
            SessionState.SetFloat(OrbitKey, 0f);
            SessionState.SetFloat(ZoomKey, 0f);
            SessionState.SetFloat(DistBeforeKey, 0f);
            SessionState.SetFloat(DistAfterKey, 0f);
            SessionState.SetString(PlayPrefixKey, prefix);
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
                FinishPlay();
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
            string prefix = SessionState.GetString(PlayPrefixKey, "final");

            if (step == 0 && elapsed >= 1.25)
            {
                InspectCurves();
                CapturePlay("Logs/phase3-compose/play-" + prefix + "-default.png");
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
                CapturePlay("Logs/phase3-compose/play-" + prefix + "-orbit.png");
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
                CapturePlay("Logs/phase3-compose/play-" + prefix + "-zoom.png");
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
                " xRange=" + vel.x.constantMin.ToString("F3") + ".." + vel.x.constantMax.ToString("F3") +
                " yRange=" + vel.y.constantMin.ToString("F3") + ".." + vel.y.constantMax.ToString("F3") +
                " zRange=" + vel.z.constantMin.ToString("F3") + ".." + vel.z.constantMax.ToString("F3"));
        }

        static void CapturePlay(string path)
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
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllBytes(path, tex.EncodeToPNG());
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

            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
            {
                SessionState.SetInt(OtherKey, SessionState.GetInt(OtherKey, 0) + 1);
                string text = SessionState.GetString(ErrorTextKey, "");
                if (text.Length < 4000)
                    SessionState.SetString(ErrorTextKey, text + condition + "\n");
            }
            else if (type == LogType.Warning)
            {
                SessionState.SetInt(WarnKey, SessionState.GetInt(WarnKey, 0) + 1);
            }
        }

        static void FinishPlay()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Phase 3 composition Play verification");
            sb.AppendLine("velocityCurveErrors=" + SessionState.GetInt(VelKey, 0));
            sb.AppendLine("otherErrors=" + SessionState.GetInt(OtherKey, 0));
            sb.AppendLine("warnings=" + SessionState.GetInt(WarnKey, 0));
            sb.AppendLine("curves=" + SessionState.GetString(CurveKey, ""));
            sb.AppendLine("orbitCameraDelta=" + SessionState.GetFloat(OrbitKey, 0f).ToString("F4"));
            sb.AppendLine("zoomCameraDelta=" + SessionState.GetFloat(ZoomKey, 0f).ToString("F4"));
            sb.AppendLine("distanceBefore=" + SessionState.GetFloat(DistBeforeKey, 0f).ToString("F3"));
            sb.AppendLine("distanceAfterZoom=" + SessionState.GetFloat(DistAfterKey, 0f).ToString("F3"));
            string errors = SessionState.GetString(ErrorTextKey, "");
            if (!string.IsNullOrEmpty(errors))
            {
                sb.AppendLine("errorDetails:");
                sb.Append(errors);
            }
            File.WriteAllText("Logs/phase3-compose-play.txt", sb.ToString());
            WriteDone(sb.ToString() + SnapshotValues() + BoundsReport());
            Running = false;
        }

        static void WriteDone(string text)
        {
            File.WriteAllText(DonePath, text);
            Debug.Log("Phase3CompositionExperiment done:\n" + text);
        }
    }
}
