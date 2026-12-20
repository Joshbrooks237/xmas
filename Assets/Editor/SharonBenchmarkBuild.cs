using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Rebuilds only Sharon Brooks's residence as the village architectural benchmark.
    /// Drop Logs/sharon-cmd.txt with: rebuild | capture | play-verify | report
    /// </summary>
    [InitializeOnLoad]
    public static class SharonBenchmarkBuild
    {
        const string ScenePath = "Assets/Scenes/SnowGlobe.unity";
        const string CmdPath = "Logs/sharon-cmd.txt";
        const string DonePath = "Logs/sharon-done.txt";
        const string ReportPath = "Logs/sharon-report.txt";
        const string RunningKey = "SnowGlobe.Sharon.Running";
        const string StepKey = "SnowGlobe.Sharon.Step";
        const string VelKey = "SnowGlobe.Sharon.Vel";
        const string OtherKey = "SnowGlobe.Sharon.Other";
        const string WarnKey = "SnowGlobe.Sharon.Warn";
        const string ErrorTextKey = "SnowGlobe.Sharon.ErrorText";
        const string CurveKey = "SnowGlobe.Sharon.Curves";
        const string OrbitKey = "SnowGlobe.Sharon.Orbit";
        const string ZoomKey = "SnowGlobe.Sharon.Zoom";
        const string DistBeforeKey = "SnowGlobe.Sharon.DistBefore";
        const string DistAfterKey = "SnowGlobe.Sharon.DistAfter";
        const string PlayStartKey = "SnowGlobe.Sharon.PlayStart";

        static readonly Vector3 DefaultCamPos = new Vector3(1.15f, 2.55f, -8.25f);
        static readonly Vector3 DefaultLook = new Vector3(0f, 2.12f, 0f);

        static Vector3 _camBeforeOrbit;
        static Vector3 _camAfterOrbit;
        static float _startYaw;
        static float _startDist;

        static SharonBenchmarkBuild()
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

        [MenuItem("Snow Globe/Rebuild Sharon Benchmark")]
        public static void RebuildFromMenu()
        {
            RebuildSharonOnly();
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
            Directory.CreateDirectory("Assets/Generated/Sharon Benchmark");
            Directory.CreateDirectory("Home Previews");

            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            try
            {
                switch (raw)
                {
                    case "rebuild":
                        RebuildSharonOnly();
                        CaptureSharonPreviews();
                        WriteDone("rebuild\n" + SnapshotValues() + SharonReport());
                        break;
                    case "capture":
                        CaptureSharonPreviews();
                        WriteDone("capture\n" + SnapshotValues() + SharonReport());
                        break;
                    case "sweep":
                        SweepInspectionCameras();
                        WriteDone("sweep\n" + SnapshotValues());
                        break;
                    case "diagnose-lights":
                        DiagnoseSharonLights();
                        WriteDone("diagnose-lights\n" + SnapshotValues());
                        break;
                    case "play-verify":
                        BeginPlay();
                        break;
                    case "report":
                        WriteDone("report\n" + SnapshotValues() + SharonReport());
                        break;
                    default:
                        WriteDone("UNKNOWN COMMAND: " + raw);
                        break;
                }
            }
            catch (System.Exception ex)
            {
                WriteDone("FAILED " + raw + "\n" + ex);
                Debug.LogError(ex);
            }
        }

        public static void RebuildSharonOnly()
        {
            var mats = SharonPavilionBuilder.CreateMaterials();
            SavePrefab(SharonPavilionBuilder.BuildResidence(mats), "Assets/Prefabs/Village/BrooksSharon.prefab");
            AssetDatabase.SaveAssets();

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            ReplaceSharonSceneObjects();
            ClearLanaiSightlineShrub();
            ApplyApprovedComposition();
            PlaceInspectionCamera();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
        }

        static void ReplaceSharonSceneObjects()
        {
            var estate = GameObject.Find("Brooks Estate");
            if (estate == null)
                throw new System.Exception("Brooks Estate missing.");

            ReplaceChild(estate.transform, "Sharon Hawaiian Residence",
                "Assets/Prefabs/Village/BrooksSharon.prefab", -0.46f, 0.52f, 318.5f, 1.85f);
            ReplaceChild(estate.transform, "Sharon Palm A",
                "Assets/Prefabs/Village/PalmTree.prefab", -0.63f, 0.64f, 28f, 1.16f);
            ReplaceChild(estate.transform, "Sharon Palm B",
                "Assets/Prefabs/Village/PalmTree.prefab", -0.24f, 0.58f, -22f, 1.08f);
            ReplaceChild(estate.transform, "Sharon Tropical Tree",
                "Assets/Prefabs/Village/TropicalChristmasTree.prefab", -0.64f, 0.40f, 12f, 1.10f);
        }

        static void ClearLanaiSightlineShrub()
        {
            // Keep tropical planting, but pull the lanai-approach shrubs off the inspection sightline.
            MoveShrub("Village Shrub 5", -0.58f, 0.16f);
            MoveShrub("Village Shrub 3", -0.50f, 0.06f);
        }

        static void MoveShrub(string name, float x, float z)
        {
            var shrub = GameObject.Find(name);
            if (shrub == null)
                return;
            float y = VillageMeshKit.FootprintY(x, z, 0.08f);
            shrub.transform.localPosition = new Vector3(x, y, z);
        }

        static void ReplaceChild(Transform parent, string name, string prefabPath, float x, float z, float yaw, float scale)
        {
            var existing = parent.Find(name);
            if (existing != null)
                Object.DestroyImmediate(existing.gameObject);

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
                throw new System.Exception("Missing prefab " + prefabPath);

            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.name = name;
            go.transform.SetParent(parent, false);
            float y = VillageMeshKit.FootprintY(x, z, 0.10f);
            go.transform.localPosition = new Vector3(x, y, z);
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            go.transform.localScale = Vector3.one * scale;
        }

        static void ApplyApprovedComposition()
        {
            var village = GameObject.Find("Village");
            if (village != null)
            {
                village.transform.localScale = Vector3.one * 1.18f;
                village.transform.localPosition = new Vector3(0f, 0.2304f, 0f);
            }

            var terrain = GameObject.Find("Snow Terrain");
            if (terrain != null)
            {
                Vector3 p = terrain.transform.localPosition;
                terrain.transform.localPosition = new Vector3(p.x, -1.28f, p.z);
            }
        }

        static void PlaceInspectionCamera()
        {
            var interior = GameObject.Find("Interior");
            if (interior == null)
                throw new System.Exception("Interior missing.");

            var existing = interior.transform.Find("Sharon Inspection Camera");
            if (existing != null)
                Object.DestroyImmediate(existing.gameObject);

            Vector3 look;
            Vector3 pos = ComputeThreeQuarterCamera(out look);
            var go = new GameObject("Sharon Inspection Camera");
            go.transform.SetParent(interior.transform, true);
            go.transform.position = pos;
            go.transform.LookAt(look);
            var cam = go.AddComponent<Camera>();
            cam.enabled = false;
            cam.fieldOfView = 34f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 40f;
            cam.depth = -10f;
            go.tag = "Untagged";
        }

        static Vector3 LanaiDirection(Transform home)
        {
            Vector3 facade = -home.forward;
            facade.y = 0f;
            if (facade.sqrMagnitude < 0.001f)
                facade = Vector3.back;
            return facade.normalized;
        }

        static Vector3 ComputeThreeQuarterCamera(out Vector3 look)
        {
            var home = GameObject.Find("Sharon Hawaiian Residence");
            if (home == null)
            {
                look = new Vector3(-0.54f, 1.16f, 0.62f);
                return ClampInsideGlass(new Vector3(0.36f, 1.40f, 0.50f));
            }

            Vector3 viewDir = SharonViewDirection();
            look = home.transform.position + Vector3.up * 0.097f;
            Vector3 pos = home.transform.position + viewDir * 1.08f + Vector3.up * 0.26f;
            return ClampInsideGlass(pos);
        }

        static Vector3 SharonViewDirection()
        {
            // Keep the inspection on the open lanai side that previously revealed the porch and entrance.
            return new Vector3(0.94f, 0f, -0.34f).normalized;
        }

        static Vector3 ComputeLanaiCamera(out Vector3 look)
        {
            var home = GameObject.Find("Sharon Hawaiian Residence");
            if (home == null)
            {
                look = new Vector3(-0.53f, 1.10f, 0.60f);
                return ClampInsideGlass(new Vector3(-0.30f, 1.12f, 0.34f));
            }

            Vector3 facade = LanaiDirection(home.transform);
            Vector3 side = Vector3.Cross(Vector3.up, facade).normalized;
            look = home.transform.position + Vector3.up * 0.072f - facade * 0.020f;
            Vector3 pos = home.transform.position + facade * 0.58f + side * 0.06f + Vector3.up * 0.125f;
            return ClampInsideGlass(pos);
        }

        static Vector3 ComputeLandscapeCamera(out Vector3 look)
        {
            var home = GameObject.Find("Sharon Hawaiian Residence");
            if (home == null)
            {
                look = new Vector3(-0.50f, 1.12f, 0.55f);
                return ClampInsideGlass(new Vector3(0.02f, 1.50f, -0.70f));
            }

            Vector3 viewDir = SharonViewDirection();
            look = home.transform.position + Vector3.up * 0.075f;
            Vector3 pos = home.transform.position + viewDir * 1.55f + Vector3.up * 0.42f;
            return ClampInsideGlass(pos);
        }

        static float ScoreArchitecturalCamera(Vector3 camPos, Vector3 look, float yaw)
        {
            float score = 0f;
            float absYaw = Mathf.Abs(yaw);
            score += 18f - Mathf.Abs(absYaw - 44f) * 0.35f;

            float dist = Vector3.Distance(camPos, look);
            score -= Mathf.Abs(dist - 0.96f) * 2.4f;
            score -= Mathf.Abs(camPos.y - (look.y + 0.24f)) * 1.6f;

            if (CameraHitsGeometry(camPos, 0.07f))
                score -= 80f;

            string[] blockers =
            {
                "David and Dori Retreat",
                "Alan Harvey Residence",
                "Robert Residence",
                "John Harvey Residence",
                "Sharon Palm A",
                "Sharon Palm B",
                "Sharon Tropical Tree"
            };
            Vector3 toLook = look - camPos;
            foreach (string name in blockers)
            {
                var go = GameObject.Find(name);
                if (go == null)
                    continue;
                Bounds b = Encapsulate(go);
                if (b.Contains(camPos))
                    score -= 50f;
                if (Vector3.Distance(camPos, b.ClosestPoint(camPos)) < 0.12f)
                    score -= 22f;

                Vector3 closestLook = b.ClosestPoint(look);
                float along = Vector3.Dot((closestLook - camPos).normalized, toLook.normalized);
                float lateral = Vector3.Cross(toLook.normalized, closestLook - camPos).magnitude;
                if (along > 0.06f && along < 0.92f && lateral < 0.16f)
                    score -= name.StartsWith("Sharon") ? 10f : 20f;
            }

            var interior = GameObject.Find("Interior");
            Vector3 center = interior != null ? interior.transform.position : new Vector3(0f, 2.18f, 0f);
            if (Vector3.Distance(camPos, center) > 1.82f)
                score -= 24f;

            return score;
        }

        static string NearbyReport(string label, Vector3 camPos)
        {
            var sb = new StringBuilder();
            var renderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            foreach (var renderer in renderers)
            {
                if (renderer == null)
                    continue;
                float dist = Vector3.Distance(camPos, renderer.bounds.ClosestPoint(camPos));
                if (dist > 0.22f)
                    continue;
                sb.AppendLine("near " + label + " " + renderer.gameObject.name +
                              " dist=" + dist.ToString("F3") +
                              " parent=" + (renderer.transform.parent != null ? renderer.transform.parent.name : "-"));
            }

            return sb.ToString();
        }

        static bool CameraHitsGeometry(Vector3 camPos, float radius)
        {
            var hits = Physics.OverlapSphere(camPos, radius);
            if (hits != null && hits.Length > 0)
                return true;

            string[] names =
            {
                "Sharon Hawaiian Residence",
                "David and Dori Retreat",
                "Alan Harvey Residence",
                "Robert Residence",
                "John Harvey Residence",
                "Sharon Palm A",
                "Sharon Palm B",
                "Sharon Tropical Tree"
            };
            foreach (string name in names)
            {
                var go = GameObject.Find(name);
                if (go == null)
                    continue;
                Bounds b = Encapsulate(go);
                if (Vector3.Distance(camPos, b.ClosestPoint(camPos)) < radius)
                    return true;
            }

            return false;
        }

        static Vector3 ChooseClearCamera(Vector3 look, float dist, float height, bool preferFacade)
        {
            var home = GameObject.Find("Sharon Hawaiian Residence");
            Vector3 facade = home != null ? home.transform.forward * -1f : Vector3.forward;
            facade.y = 0f;
            if (facade.sqrMagnitude < 0.001f)
                facade = Vector3.forward;
            facade.Normalize();

            Vector3 best = look + facade * dist + Vector3.up * height;
            float bestScore = float.NegativeInfinity;
            for (int i = 0; i < 16; i++)
            {
                float yaw = (preferFacade ? -50f : -80f) + i * (preferFacade ? 7f : 10f);
                Vector3 dir = Quaternion.Euler(0f, yaw, 0f) * facade;
                Vector3 pos = ClampInsideGlass(look + dir * dist + Vector3.up * height);
                float score = ScoreCamera(pos, look);
                if (score > bestScore)
                {
                    bestScore = score;
                    best = pos;
                }
            }

            return best;
        }

        static float ScoreCamera(Vector3 camPos, Vector3 look)
        {
            float score = 0f;
            Vector3 toLook = look - camPos;
            float dist = toLook.magnitude;
            score -= Mathf.Abs(dist - 0.72f) * 1.2f;

            string[] blockers = { "David and Dori Retreat", "Alan Harvey Residence", "Robert Residence" };
            foreach (string name in blockers)
            {
                var go = GameObject.Find(name);
                if (go == null)
                    continue;
                Bounds b = Encapsulate(go);
                if (b.Contains(camPos))
                    score -= 40f;
                Vector3 closest = b.ClosestPoint(camPos);
                if (Vector3.Distance(camPos, closest) < 0.10f)
                    score -= 18f;

                Vector3 closestLook = b.ClosestPoint(look);
                float along = Vector3.Dot((closestLook - camPos).normalized, toLook.normalized);
                float lateral = Vector3.Cross(toLook.normalized, closestLook - camPos).magnitude;
                if (along > 0.08f && along < 0.90f && lateral < 0.14f)
                    score -= 16f;
            }

            string[] foliage = { "Sharon Palm A", "Sharon Palm B", "Sharon Tropical Tree" };
            foreach (string name in foliage)
            {
                var go = GameObject.Find(name);
                if (go == null)
                    continue;
                Bounds b = Encapsulate(go);
                Vector3 closestLook = b.ClosestPoint(look);
                float along = Vector3.Dot((closestLook - camPos).normalized, toLook.normalized);
                float lateral = Vector3.Cross(toLook.normalized, closestLook - camPos).magnitude;
                if (along > 0.05f && along < 0.92f && lateral < 0.12f)
                    score -= 12f;
            }

            var interior = GameObject.Find("Interior");
            Vector3 center = interior != null ? interior.transform.position : new Vector3(0f, 2.18f, 0f);
            if (Vector3.Distance(camPos, center) > 1.82f)
                score -= 20f;

            return score;
        }

        static Vector3 ClampInsideGlass(Vector3 pos)
        {
            var interior = GameObject.Find("Interior");
            Vector3 center = interior != null ? interior.transform.position : new Vector3(0f, 2.18f, 0f);
            Vector3 delta = pos - center;
            float maxR = 1.82f;
            if (delta.magnitude > maxR)
                pos = center + delta.normalized * maxR;
            return pos;
        }

        static void CaptureSharonPreviews()
        {
            Camera cam = Camera.main;
            if (cam == null)
                throw new System.Exception("Main Camera missing.");

            ApplyApprovedComposition();
            foreach (var particles in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
                particles.Simulate(3.5f, true, true);

            var inspect = GameObject.Find("Sharon Inspection Camera");
            Vector3 look;
            Vector3 threeQuarter = ComputeThreeQuarterCamera(out look);
            if (inspect != null)
            {
                inspect.transform.position = threeQuarter;
                inspect.transform.LookAt(look);
                var inspectCam = inspect.GetComponent<Camera>();
                if (inspectCam != null)
                    inspectCam.fieldOfView = 34f;
            }
            Vector3 lanaiLook;
            Vector3 lanaiCam = ComputeLanaiCamera(out lanaiLook);
            Vector3 landscapeLook;
            Vector3 landscapeCam = ComputeLandscapeCamera(out landscapeLook);

            float savedNear = cam.nearClipPlane;
            cam.nearClipPlane = 0.05f;

            Capture(cam, "Assets/Generated/Sharon Benchmark/01-sharon-three-quarter-refine2.png", threeQuarter, look, 36f);
            Capture(cam, "Assets/Generated/Sharon Benchmark/02-sharon-lanai-interior-refine2.png", lanaiCam, lanaiLook, 40f);
            Capture(cam, "Assets/Generated/Sharon Benchmark/03-sharon-landscape-refine2.png", landscapeCam, landscapeLook, 42f);
            Capture(cam, "Assets/Generated/Sharon Benchmark/04-sharon-globe-exterior-refine2.png", DefaultCamPos, DefaultLook, 30f);

            Directory.CreateDirectory("Home Previews/Visual Fidelity");
            File.Copy("Assets/Generated/Sharon Benchmark/01-sharon-three-quarter-refine2.png", "Home Previews/Visual Fidelity/sharon-refine2-01-three-quarter.png", true);
            File.Copy("Assets/Generated/Sharon Benchmark/02-sharon-lanai-interior-refine2.png", "Home Previews/Visual Fidelity/sharon-refine2-02-lanai.png", true);
            File.Copy("Assets/Generated/Sharon Benchmark/03-sharon-landscape-refine2.png", "Home Previews/Visual Fidelity/sharon-refine2-03-landscape.png", true);
            File.Copy("Assets/Generated/Sharon Benchmark/04-sharon-globe-exterior-refine2.png", "Home Previews/Visual Fidelity/sharon-refine2-04-globe-exterior.png", true);

            cam.nearClipPlane = savedNear;
            cam.fieldOfView = 30f;
            cam.transform.position = DefaultCamPos;
            cam.transform.LookAt(DefaultLook);

            var sb = new StringBuilder();
            sb.AppendLine("threeQuarter cam=" + threeQuarter.ToString("F3") + " look=" + look.ToString("F3") +
                          " clear=" + (!CameraHitsGeometry(threeQuarter, 0.06f)));
            sb.AppendLine("lanai cam=" + lanaiCam.ToString("F3") + " look=" + lanaiLook.ToString("F3") +
                          " clear=" + (!CameraHitsGeometry(lanaiCam, 0.06f)));
            sb.AppendLine("landscape cam=" + landscapeCam.ToString("F3") + " look=" + landscapeLook.ToString("F3") +
                          " clear=" + (!CameraHitsGeometry(landscapeCam, 0.06f)));
            sb.AppendLine(ScreenClipReport(cam, landscapeCam, landscapeLook, 52f, "David and Dori Retreat"));
            sb.AppendLine(ScreenClipReport(cam, threeQuarter, look, 36f, "John Harvey Residence"));
            sb.AppendLine(ScreenClipReport(cam, threeQuarter, look, 36f, "David and Dori Retreat"));
            sb.Append(NearbyReport("threeQuarter", threeQuarter));
            sb.Append(NearbyReport("lanai", lanaiCam));
            sb.Append(NearbyReport("landscape", landscapeCam));
            if (inspect != null)
                sb.AppendLine("inspectionCamera pos=" + inspect.transform.position.ToString("F3") +
                              " rot=" + inspect.transform.eulerAngles.ToString("F1") +
                              " enabled=" + inspect.GetComponent<Camera>().enabled);
            File.WriteAllText("Logs/sharon-cameras.txt", sb.ToString());
        }

        static void DiagnoseSharonLights()
        {
            Camera cam = Camera.main;
            if (cam == null)
                throw new System.Exception("Main Camera missing.");

            ApplyApprovedComposition();
            Directory.CreateDirectory("Logs/sharon-lights");
            Vector3 look;
            Vector3 pos = ComputeThreeQuarterCamera(out look);
            float savedNear = cam.nearClipPlane;
            cam.nearClipPlane = 0.05f;

            string[] names =
            {
                "Warm Interior Glow",
                "Warm Fill",
                "Cool Rim",
                "Moon Key",
                "Lanai Warm Light",
                "Library Warm Light",
                "Desk Warm Light",
                "Interior Fill Light"
            };

            var lights = new Light[names.Length];
            var wasEnabled = new bool[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                var go = GameObject.Find(names[i]);
                lights[i] = go != null ? go.GetComponent<Light>() : null;
                wasEnabled[i] = lights[i] != null && lights[i].enabled;
            }

            Capture(cam, "Logs/sharon-lights/00-all.png", pos, look, 34f);
            for (int i = 0; i < names.Length; i++)
            {
                if (lights[i] == null)
                    continue;
                lights[i].enabled = false;
                Capture(cam, "Logs/sharon-lights/" + (i + 1).ToString("00") + "-off-" + names[i].Replace(' ', '-') + ".png", pos, look, 34f);
                lights[i].enabled = wasEnabled[i];
            }

            var sharon = GameObject.Find("Sharon Hawaiian Residence");
            if (sharon != null)
            {
                var local = sharon.GetComponentsInChildren<Light>();
                foreach (var light in local)
                    light.enabled = false;
                Capture(cam, "Logs/sharon-lights/20-sharon-locals-off.png", pos, look, 34f);
                foreach (var light in local)
                    light.enabled = true;
            }

            cam.nearClipPlane = savedNear;
            cam.fieldOfView = 30f;
            cam.transform.position = DefaultCamPos;
            cam.transform.LookAt(DefaultLook);
        }

        static void SweepInspectionCameras()
        {
            Camera cam = Camera.main;
            if (cam == null)
                throw new System.Exception("Main Camera missing.");

            var home = GameObject.Find("Sharon Hawaiian Residence");
            if (home == null)
                throw new System.Exception("Sharon Hawaiian Residence missing.");

            ApplyApprovedComposition();
            foreach (var particles in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
                particles.Simulate(3.5f, true, true);

            Directory.CreateDirectory("Logs/sharon-sweep");
            Vector3 facade = LanaiDirection(home.transform);
            Vector3 right = Vector3.Cross(Vector3.up, facade).normalized;
            Vector3 origin = home.transform.position;
            float savedNear = cam.nearClipPlane;
            cam.nearClipPlane = 0.05f;

            var sb = new StringBuilder();
            int n = 0;
            float[] yawOff = { -52f, -40f, -32f, 32f, 40f, 52f };
            float[] dists = { 0.70f, 0.86f };
            float[] heights = { 0.16f, 0.22f };
            foreach (float yaw in yawOff)
            {
                foreach (float dist in dists)
                {
                    foreach (float height in heights)
                    {
                        Vector3 dir = Quaternion.Euler(0f, yaw, 0f) * facade;
                        Vector3 look = origin + Vector3.up * 0.108f;
                        Vector3 pos = ClampInsideGlass(origin + dir * dist + Vector3.up * height);
                        string name = "tq-" + n.ToString("00") + "-y" + yaw.ToString("F0") + "-d" + dist.ToString("F2") + "-h" + height.ToString("F2");
                        Capture(cam, "Logs/sharon-sweep/" + name + ".png", pos, look, 36f);
                        sb.AppendLine(name + " pos=" + pos.ToString("F3") + " look=" + look.ToString("F3") +
                                      " clear=" + (!CameraHitsGeometry(pos, 0.06f)));
                        n++;
                    }
                }
            }

            float[] lanaiDist = { 0.70f, 0.78f, 0.86f, 0.94f };
            float[] lanaiH = { 0.11f, 0.13f, 0.15f };
            float[] lanaiRight = { 0.00f, 0.06f, 0.10f };
            int li = 0;
            foreach (float dist in lanaiDist)
            {
                foreach (float height in lanaiH)
                {
                    foreach (float side in lanaiRight)
                    {
                        Vector3 look = origin + Vector3.up * 0.072f - facade * 0.012f;
                        Vector3 pos = ClampInsideGlass(origin + facade * dist + right * side + Vector3.up * height);
                        string name = "lanai-" + li.ToString("00") + "-d" + dist.ToString("F2") + "-h" + height.ToString("F2") + "-s" + side.ToString("F2");
                        Capture(cam, "Logs/sharon-sweep/" + name + ".png", pos, look, 34f);
                        sb.AppendLine(name + " pos=" + pos.ToString("F3") + " look=" + look.ToString("F3") +
                                      " clear=" + (!CameraHitsGeometry(pos, 0.06f)));
                        li++;
                    }
                }
            }

            Vector3[] landPos =
            {
                new Vector3(0.531f, 1.435f, 0.335f),
                new Vector3(0.480f, 1.480f, 0.280f),
                new Vector3(0.560f, 1.400f, 0.390f),
                new Vector3(0.420f, 1.520f, 0.220f),
                origin + facade * 0.92f - right * 0.62f + Vector3.up * 0.42f,
                origin + facade * 1.05f - right * 0.48f + Vector3.up * 0.38f,
                new Vector3(0.360f, 1.560f, 0.180f),
                new Vector3(0.610f, 1.380f, 0.300f)
            };
            for (int i = 0; i < landPos.Length; i++)
            {
                Vector3 look = origin + Vector3.up * 0.07f - right * 0.08f;
                Vector3 pos = ClampInsideGlass(landPos[i]);
                string name = "land-" + i.ToString("00");
                Capture(cam, "Logs/sharon-sweep/" + name + ".png", pos, look, 46f);
                sb.AppendLine(name + " pos=" + pos.ToString("F3") + " look=" + look.ToString("F3") +
                              " clear=" + (!CameraHitsGeometry(pos, 0.06f)) + " " +
                              ScreenClipReport(cam, pos, look, 46f, "David and Dori Retreat"));
            }

            cam.nearClipPlane = savedNear;
            cam.fieldOfView = 30f;
            cam.transform.position = DefaultCamPos;
            cam.transform.LookAt(DefaultLook);
            File.WriteAllText("Logs/sharon-sweep.txt", sb.ToString());
        }

        static string ScreenClipReport(Camera cam, Vector3 pos, Vector3 look, float fov, string objectName)
        {
            var go = GameObject.Find(objectName);
            if (go == null || cam == null)
                return "clip " + objectName + " missing";

            float savedFov = cam.fieldOfView;
            Vector3 savedPos = cam.transform.position;
            Quaternion savedRot = cam.transform.rotation;
            cam.fieldOfView = fov;
            cam.transform.position = pos;
            cam.transform.LookAt(look);

            Bounds b = Encapsulate(go);
            float minX = 1f, maxX = 0f, minY = 1f, maxY = 0f;
            bool any = false;
            foreach (var corner in Corners(b))
            {
                Vector3 vp = cam.WorldToViewportPoint(corner);
                if (vp.z <= 0f)
                    continue;
                any = true;
                minX = Mathf.Min(minX, vp.x);
                maxX = Mathf.Max(maxX, vp.x);
                minY = Mathf.Min(minY, vp.y);
                maxY = Mathf.Max(maxY, vp.y);
            }

            cam.fieldOfView = savedFov;
            cam.transform.position = savedPos;
            cam.transform.rotation = savedRot;
            if (!any)
                return "clip " + objectName + " behind";
            bool clips = minX < 0.01f || maxX > 0.99f || minY < 0.01f || maxY > 0.99f;
            return "clip " + objectName + " x=" + minX.ToString("F3") + ".." + maxX.ToString("F3") +
                   " y=" + minY.ToString("F3") + ".." + maxY.ToString("F3") + " clips=" + clips;
        }

        static void Capture(Camera cam, string path, Vector3 pos, Vector3 look, float fov)
        {
            cam.fieldOfView = fov;
            cam.transform.position = pos;
            cam.transform.LookAt(look);

            const int width = 1600;
            const int height = 900;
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

            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? "Assets/Generated");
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
            sb.AppendLine("inspectionCamera=" + (GameObject.Find("Sharon Inspection Camera") != null));
            sb.AppendLine("mainCamera=" + (GameObject.Find("Main Camera") != null));
            return sb.ToString();
        }

        static string SharonReport()
        {
            var sb = new StringBuilder();
            string[] names =
            {
                "David and Dori Retreat",
                "Robert Residence",
                "Sharon Hawaiian Residence",
                "Alan Harvey Residence",
                "John Harvey Residence",
                "Karen and Mike Ranch",
                "Sharon Palm A",
                "Sharon Palm B",
                "Sharon Tropical Tree",
                "Sharon Inspection Camera",
                "Glass Outer",
                "Glass Inner",
                "OrnamentBase",
                "Snow Terrain",
                "Snowfall"
            };
            foreach (string name in names)
            {
                var go = GameObject.Find(name);
                if (go == null)
                {
                    sb.AppendLine("MISSING  " + name);
                    continue;
                }

                sb.AppendLine("OK  " + name +
                              " pos=" + go.transform.position.ToString("F3") +
                              " local=" + go.transform.localPosition.ToString("F3") +
                              " yaw=" + go.transform.eulerAngles.y.ToString("F1") +
                              " scale=" + go.transform.localScale.x.ToString("F2"));
            }

            var interior = GameObject.Find("Interior");
            Vector3 glassCenter = interior != null ? interior.transform.position : new Vector3(0f, 2.18f, 0f);
            const float innerRadius = 2.0f * 0.975f;
            string[] boundNames =
            {
                "Sharon Hawaiian Residence",
                "Sharon Palm A",
                "Sharon Palm B",
                "Sharon Tropical Tree",
                "David and Dori Retreat",
                "Alan Harvey Residence"
            };
            foreach (string name in boundNames)
            {
                var go = GameObject.Find(name);
                if (go == null)
                    continue;
                Bounds b = Encapsulate(go);
                float maxR = 0f;
                foreach (var c in Corners(b))
                {
                    float r = Vector3.Distance(c, glassCenter);
                    if (r > maxR) maxR = r;
                }

                sb.AppendLine((maxR > innerRadius ? "GLASS  " : "BOUND  ") + name +
                              " maxSphereR=" + maxR.ToString("F3") +
                              " y=" + b.min.y.ToString("F3") + ".." + b.max.y.ToString("F3"));
            }

            var ornament = GameObject.Find("OrnamentBase");
            var village = GameObject.Find("Village");
            if (ornament != null && village != null)
            {
                Bounds ob = Encapsulate(ornament);
                Bounds vb = Encapsulate(village);
                sb.AppendLine("baseMaxY=" + ob.max.y.ToString("F3"));
                sb.AppendLine("villageMinY=" + vb.min.y.ToString("F3"));
                sb.AppendLine("villageHitsBaseApprox=" + (vb.min.y < ob.max.y - 0.02f));
            }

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
                c + new Vector3(e.x, e.y, e.z),
                c + new Vector3(e.x, e.y, -e.z),
                c + new Vector3(e.x, -e.y, e.z),
                c + new Vector3(e.x, -e.y, -e.z),
                c + new Vector3(-e.x, e.y, e.z),
                c + new Vector3(-e.x, e.y, -e.z),
                c + new Vector3(-e.x, -e.y, e.z),
                c + new Vector3(-e.x, -e.y, -e.z)
            };
        }

        static void SavePrefab(GameObject root, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }

        static void BeginPlay()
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

            if (step == 0 && elapsed >= 1.25)
            {
                InspectCurves();
                CapturePlay("Logs/sharon-play-default.png");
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
                CapturePlay("Logs/sharon-play-orbit.png");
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
                CapturePlay("Logs/sharon-play-zoom.png");
                if (orbit != null)
                {
                    var flags = BindingFlags.Instance | BindingFlags.NonPublic;
                    var type = typeof(SnowGlobeOrbitCamera);
                    FieldInfo yaw = type.GetField("_targetYaw", flags);
                    FieldInfo dist = type.GetField("_targetDistance", flags);
                    if (yaw != null && _startYaw != 0f)
                        yaw.SetValue(orbit, _startYaw);
                    if (dist != null && _startDist > 0f)
                        dist.SetValue(orbit, _startDist);
                    FieldInfo distNow = type.GetField("_distance", flags);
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
            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? "Logs");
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
            sb.AppendLine("Sharon Play verification");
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

            File.WriteAllText("Logs/sharon-play.txt", sb.ToString());
            WriteDone(sb.ToString() + SnapshotValues() + SharonReport());
            Running = false;
        }

        static void WriteDone(string text)
        {
            File.WriteAllText(DonePath, text);
            Debug.Log("SharonBenchmarkBuild done:\n" + text);
        }
    }
}
