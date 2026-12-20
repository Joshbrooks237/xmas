using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Phase 4 village enrichment driver for the open Unity editor.
    /// Drop Logs/phase4-cmd.txt with: build | capture | play-verify | report
    /// </summary>
    [InitializeOnLoad]
    public static class Phase4VillageBuild
    {
        const string ScenePath = "Assets/Scenes/SnowGlobe.unity";
        const string CmdPath = "Logs/phase4-cmd.txt";
        const string DonePath = "Logs/phase4-done.txt";
        const string ReportPath = "Logs/phase4-report.txt";
        const string RunningKey = "SnowGlobe.Phase4.Running";
        const string StepKey = "SnowGlobe.Phase4.Step";
        const string VelKey = "SnowGlobe.Phase4.Vel";
        const string OtherKey = "SnowGlobe.Phase4.Other";
        const string WarnKey = "SnowGlobe.Phase4.Warn";
        const string ErrorTextKey = "SnowGlobe.Phase4.ErrorText";
        const string CurveKey = "SnowGlobe.Phase4.Curves";
        const string OrbitKey = "SnowGlobe.Phase4.Orbit";
        const string ZoomKey = "SnowGlobe.Phase4.Zoom";
        const string DistBeforeKey = "SnowGlobe.Phase4.DistBefore";
        const string DistAfterKey = "SnowGlobe.Phase4.DistAfter";
        const string PlayStartKey = "SnowGlobe.Phase4.PlayStart";

        static readonly Vector3 DefaultCamPos = new Vector3(1.15f, 2.55f, -8.25f);
        static readonly Vector3 DefaultLook = new Vector3(0f, 2.12f, 0f);
        static readonly Vector3 AngleCamPos = new Vector3(-1.6f, 3.05f, -6.6f);
        static readonly Vector3 AngleLook = new Vector3(0f, 1.35f, 0f);

        static Vector3 _camBeforeOrbit;
        static Vector3 _camAfterOrbit;
        static float _startYaw;
        static float _startDist;

        static Phase4VillageBuild()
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

        [MenuItem("Snow Globe/Build Phase 4 Village")]
        public static void BuildFromMenu()
        {
            BuildVillage();
        }

        public static void BuildPersonalityPass()
        {
            BuildVillage();
            CapturePersonalityPreviews();
        }

        public static void RebuildTreeClearance()
        {
            BuildVillage();
            VillageSceneBuilder.DumpTreeRoofClearance();
            CaptureInspect();
            CapturePersonalityPreviews();
        }

        public static void CapturePersonalityOnly()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            CaptureAll();
            CapturePersonalityPreviews();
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
            Directory.CreateDirectory("Logs/phase4");
            Directory.CreateDirectory("Assets/Generated");

            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            try
            {
                switch (raw)
                {
                    case "build":
                        BuildVillage();
                        WriteDone("build\n" + SnapshotValues() + BoundsReport());
                        break;
                    case "capture":
                        CaptureAll();
                        WriteDone("capture\n" + SnapshotValues() + BoundsReport());
                        break;
                    case "play-verify":
                        BeginPlay();
                        break;
                    case "report":
                        WriteDone("report\n" + SnapshotValues() + BoundsReport() + ChildBounds("Brooks Estate") + ChildBounds("Harvey Territory") + ChildBounds("Maguire Territory"));
                        break;
                    case "close-inspect":
                        CaptureInspect();
                        WriteDone("close-inspect\n" + SnapshotValues() + ChildBounds("Brooks Estate"));
                        break;
                    case "home-previews":
                        CaptureHomePreviews();
                        WriteDone("home-previews\n" + SnapshotValues() + DumpPreviewLayout());
                        break;
                    case "personality-previews":
                        CapturePersonalityPreviews();
                        WriteDone("personality-previews\n" + SnapshotValues());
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

        static void BuildVillage()
        {
            VillageSceneBuilder.RebuildVillage();
            ApplyApprovedComposition();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
            CaptureAll();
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

        static void CaptureInspect()
        {
            Camera cam = Camera.main;
            if (cam == null)
                throw new System.Exception("Main Camera missing.");

            foreach (var particles in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
                particles.Simulate(3.5f, true, true);

            Capture(cam, "Assets/Generated/phase4-inspect-david.png", new Vector3(-1.85f, 1.58f, -1.55f), new Vector3(-0.88f, 1.26f, 0.32f), 24f);
            Capture(cam, "Assets/Generated/phase4-inspect-robert.png", new Vector3(-1.95f, 1.48f, -1.85f), new Vector3(-0.86f, 1.16f, -0.32f), 24f);
            Capture(cam, "Assets/Generated/phase4-inspect-sharon.png", new Vector3(-1.95f, 1.68f, 1.45f), new Vector3(-0.54f, 1.24f, 0.62f), 24f);
            Capture(cam, "Assets/Generated/phase4-inspect-harvey.png", new Vector3(0.05f, 1.82f, 2.25f), new Vector3(0.00f, 1.28f, 0.88f), 26f);
            Capture(cam, "Assets/Generated/phase4-inspect-maguire.png", new Vector3(1.85f, 1.55f, -1.55f), new Vector3(0.78f, 1.24f, -0.36f), 24f);
            Capture(cam, "Assets/Generated/phase4-inspect-travel.png", new Vector3(1.95f, 1.48f, -0.85f), new Vector3(0.90f, 1.16f, 0.18f), 24f);
            Capture(cam, "Assets/Generated/phase4-inspect-nativity.png", new Vector3(1.05f, 1.42f, -2.15f), new Vector3(0.56f, 1.16f, -0.50f), 22f);

            cam.fieldOfView = 30f;
            cam.transform.position = DefaultCamPos;
            cam.transform.LookAt(DefaultLook);
        }

        static void CapturePersonalityPreviews()
        {
            Camera cam = Camera.main;
            if (cam == null)
                throw new System.Exception("Main Camera missing.");

            ApplyApprovedComposition();
            Directory.CreateDirectory("Home Previews");
            Directory.CreateDirectory("Assets/Generated/Home Previews");

            float savedNear = cam.nearClipPlane;
            cam.nearClipPlane = 0.04f;

            CaptureHomeFront(cam, "01-David-and-Dori-Brooks", "David and Dori Retreat", 0.42f, 0.22f);
            CaptureHomeFront(cam, "02-Robert-Brooks", "Robert Residence", 0.46f, 0.20f);
            CaptureHomeFront(cam, "03-Sharon-Brooks", "Sharon Hawaiian Residence", 0.48f, 0.20f);
            CaptureHomeFront(cam, "04-Alan-Harvey", "Alan Harvey Residence", 0.40f, 0.20f);
            CaptureHomeFront(cam, "05-John-Harvey", "John Harvey Residence", 0.42f, 0.20f);
            CaptureHomeFront(cam, "06-Maguire-Ranch", "Karen and Mike Ranch", 0.50f, 0.22f);

            cam.nearClipPlane = savedNear;
            cam.fieldOfView = 30f;
            cam.transform.position = DefaultCamPos;
            cam.transform.LookAt(DefaultLook);
        }

        static void CaptureHomeFront(Camera cam, string fileStem, string homeName, float dist, float height)
        {
            var home = GameObject.Find(homeName);
            if (home == null)
                throw new System.Exception("Missing home " + homeName);

            Vector3 look = home.transform.position + Vector3.up * 0.16f;
            Vector3 away = home.transform.position;
            away.y = 0f;
            if (away.sqrMagnitude < 0.0001f)
                away = -home.transform.forward;
            away.Normalize();
            Vector3 side = Vector3.Cross(Vector3.up, away).normalized;
            Vector3 pos = ClampInsideGlass(look + away * (dist + 0.28f) + side * 0.22f + Vector3.up * (height + 0.18f));
            string generated = "Assets/Generated/Home Previews/" + fileStem + ".png";
            Capture(cam, generated, pos, look, 34f);
            File.Copy(generated, "Home Previews/" + fileStem + ".png", true);
        }

        static void CaptureHomePreviews()
        {
            Camera cam = Camera.main;
            if (cam == null)
                throw new System.Exception("Main Camera missing.");

            ApplyApprovedComposition();

            foreach (var particles in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
                particles.Simulate(3.5f, true, true);

            Directory.CreateDirectory("Assets/Generated/Home Previews");
            Directory.CreateDirectory("Logs/home-previews");
            if (File.Exists("Logs/home-previews/layout.txt"))
                File.Delete("Logs/home-previews/layout.txt");

            float savedNear = cam.nearClipPlane;
            cam.nearClipPlane = 0.05f;

            CaptureHomeOrbit(cam, "david", "David and Dori Retreat");
            CaptureHomeOrbit(cam, "robert", "Robert Residence");
            CaptureHomeOrbit(cam, "sharon", "Sharon Hawaiian Residence");
            CaptureHomeOrbit(cam, "alan", "Alan Harvey Residence");
            CaptureHomeOrbit(cam, "john", "John Harvey Residence");
            CaptureHomeOrbit(cam, "maguire", "Karen and Mike Ranch");

            cam.nearClipPlane = savedNear;
            cam.fieldOfView = 30f;
            cam.transform.position = DefaultCamPos;
            cam.transform.LookAt(DefaultLook);
        }

        static void CaptureHomeOrbit(Camera cam, string slug, string homeName)
        {
            var home = GameObject.Find(homeName);
            if (home == null)
                throw new System.Exception("Missing home " + homeName);

            Vector3 origin = home.transform.position;
            Vector3 look = origin + Vector3.up * 0.30f;
            float[] dists = { 1.05f, 1.32f };
            float[] heights = { 0.48f, 0.68f };
            int i = 0;
            var log = new StringBuilder();
            foreach (float dist in dists)
            {
                foreach (float height in heights)
                {
                    for (int a = 0; a < 12; a++)
                    {
                        float ang = a * 30f * Mathf.Deg2Rad;
                        Vector3 dir = new Vector3(Mathf.Sin(ang), 0f, Mathf.Cos(ang));
                        Vector3 pos = ClampInsideGlass(origin + dir * dist + Vector3.up * height);
                        string path = "Logs/home-previews/" + slug + "-o" + i.ToString("00") + ".png";
                        Capture(cam, path, pos, look, 32f);
                        log.AppendLine(slug + "-o" + i.ToString("00") + " cam=" + pos.ToString("F3") +
                                       " look=" + look.ToString("F3") +
                                       " score=" + PreviewScore(pos, look, homeName).ToString("F2"));
                        i++;
                    }
                }
            }

            File.AppendAllText("Logs/home-previews/layout.txt", log.ToString());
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

        static float PreviewScore(Vector3 camPos, Vector3 look, string homeName)
        {
            float score = 0f;
            Vector3 toLook = look - camPos;
            float dist = toLook.magnitude;
            if (dist < 0.28f)
                score -= 8f;
            score -= Mathf.Abs(dist - 0.62f) * 1.4f;

            foreach (var renderer in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (renderer == null || !renderer.enabled)
                    continue;
                string n = renderer.transform.root.name + "/" + renderer.name;
                Transform t = renderer.transform;
                bool tree = false;
                while (t != null)
                {
                    string tn = t.name;
                    if (tn.IndexOf("Tree", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                        tn.IndexOf("Evergreen", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                        tn.IndexOf("Palm", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        tree = true;
                        break;
                    }
                    t = t.parent;
                }

                if (!tree)
                    continue;

                Bounds b = renderer.bounds;
                Vector3 closest = b.ClosestPoint(camPos);
                float camClear = Vector3.Distance(camPos, closest);
                if (camClear < 0.18f)
                    score -= 12f;
                else if (camClear < 0.28f)
                    score -= 4f;

                Vector3 closestLook = b.ClosestPoint(look);
                float along = Vector3.Dot((closestLook - camPos).normalized, toLook.normalized);
                float lateral = Vector3.Cross(toLook.normalized, closestLook - camPos).magnitude;
                if (along > 0.05f && along < 0.92f && lateral < 0.16f && b.max.y > look.y - 0.05f)
                    score -= 10f;
            }

            var home = GameObject.Find(homeName);
            if (home != null)
            {
                Bounds hb = Encapsulate(home);
                Vector3 homeClosest = hb.ClosestPoint(camPos);
                if (Vector3.Distance(camPos, homeClosest) < 0.12f)
                    score -= 6f;
            }

            return score;
        }

        static string DumpPreviewLayout()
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
                "Village Edge Trees",
                "Landscape Trees"
            };
            foreach (string name in names)
            {
                var go = GameObject.Find(name);
                if (go == null)
                {
                    sb.AppendLine("MISSING " + name);
                    continue;
                }

                sb.AppendLine(name + " pos=" + go.transform.position.ToString("F3") +
                              " yaw=" + go.transform.eulerAngles.y.ToString("F1"));
                foreach (Transform child in go.transform)
                    sb.AppendLine("  " + child.name + " pos=" + child.position.ToString("F3"));
            }

            if (File.Exists("Logs/home-previews/layout.txt"))
                sb.Append(File.ReadAllText("Logs/home-previews/layout.txt"));
            return sb.ToString();
        }

        static string ChildBounds(string parentName)
        {
            var sb = new StringBuilder();
            var parent = GameObject.Find(parentName);
            if (parent == null)
                return "MISSING parent " + parentName + "\n";

            var interior = GameObject.Find("Interior");
            Vector3 glassCenter = interior != null ? interior.transform.position : new Vector3(0f, 2.18f, 0f);
            const float innerRadius = 2.0f * 0.975f;
            sb.AppendLine("children " + parentName);
            foreach (Transform child in parent.transform)
            {
                var renderers = child.GetComponentsInChildren<Renderer>();
                if (renderers.Length == 0)
                    continue;
                Bounds b = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++)
                    b.Encapsulate(renderers[i].bounds);
                float maxR = 0f;
                foreach (var c in Corners(b))
                {
                    float r = Vector3.Distance(c, glassCenter);
                    if (r > maxR) maxR = r;
                }

                sb.AppendLine((maxR > innerRadius ? "GLASS  " : "OK     ") + child.name +
                              " maxSphereR=" + maxR.ToString("F3") +
                              " y=" + b.min.y.ToString("F3") + ".." + b.max.y.ToString("F3"));
            }

            return sb.ToString();
        }

        static void CaptureAll()
        {
            Camera cam = Camera.main;
            if (cam == null)
                throw new System.Exception("Main Camera missing.");

            Vector3 savedPos = cam.transform.position;
            Quaternion savedRot = cam.transform.rotation;
            float savedFov = cam.fieldOfView;

            foreach (var particles in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
                particles.Simulate(3.5f, true, true);

            Capture(cam, "Assets/Generated/phase4-preview-default.png", DefaultCamPos, DefaultLook, 30f);
            Capture(cam, "Assets/Generated/phase4-preview-default.png", DefaultCamPos, DefaultLook, 30f);
            Capture(cam, "Assets/Generated/phase4-preview-angle2.png", AngleCamPos, AngleLook, 34f);
            Capture(cam, "Assets/Generated/phase4-preview-close.png", new Vector3(0.35f, 2.55f, -6.15f), new Vector3(0f, 1.15f, 0.05f), 28f);
            Capture(cam, "Assets/Generated/phase4-preview-brooks.png", new Vector3(-2.35f, 2.35f, -5.55f), new Vector3(-0.70f, 1.20f, 0.05f), 28f);
            Capture(cam, "Assets/Generated/phase4-preview-harvey.png", new Vector3(0.15f, 2.55f, -5.35f), new Vector3(0.00f, 1.22f, 0.70f), 28f);
            Capture(cam, "Assets/Generated/phase4-preview-maguire.png", new Vector3(2.15f, 2.40f, -5.45f), new Vector3(0.72f, 1.18f, -0.18f), 28f);
            Capture(cam, "Assets/Generated/phase4-preview-rim.png", new Vector3(0.15f, 1.55f, -4.55f), new Vector3(0f, 0.95f, 0.05f), 32f);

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
            sb.AppendLine(VerifyResidences());
            return sb.ToString();
        }

        static string VerifyResidences()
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
                "Communal Christmas Tree",
                "BROOKS Entrance",
                "HARVEY Sign",
                "MAGUIRE Sign",
                "Roadside Travel Stop",
                "Ranch Nativity",
                "Uncle David Aggie Detail",
                "Glass Outer",
                "Glass Inner",
                "OrnamentBase",
                "Snow Terrain",
                "Snowfall"
            };
            foreach (string name in names)
                sb.AppendLine((GameObject.Find(name) != null ? "OK  " : "MISSING  ") + name);
            return sb.ToString();
        }

        static string BoundsReport()
        {
            var sb = new StringBuilder();
            var interior = GameObject.Find("Interior");
            Vector3 glassCenter = interior != null ? interior.transform.position : new Vector3(0f, 2.18f, 0f);
            const float innerRadius = 2.0f * 0.975f;

            string[] names =
            {
                "David and Dori Retreat",
                "Robert Residence",
                "Sharon Hawaiian Residence",
                "Alan Harvey Residence",
                "John Harvey Residence",
                "Karen and Mike Ranch",
                "Communal Christmas Tree",
                "Roadside Travel Stop",
                "Village Edge Trees",
                "Brooks Estate",
                "Harvey Territory",
                "Maguire Territory",
                "Village Landscaping"
            };

            int glassHits = 0;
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
                foreach (var c in Corners(b))
                {
                    float r = Vector3.Distance(c, glassCenter);
                    if (r > maxR) maxR = r;
                }

                bool hitGlass = maxR > innerRadius;
                if (hitGlass) glassHits++;
                sb.AppendLine((hitGlass ? "GLASS  " : "OK     ") + name +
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

            sb.AppendLine("glassHits=" + glassHits);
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
                CapturePlay("Logs/phase4/play-default.png");
                CapturePlay("Assets/Generated/phase4-play-default.png");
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
                CapturePlay("Logs/phase4/play-orbit.png");
                CapturePlay("Assets/Generated/phase4-play-orbit.png");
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
                CapturePlay("Logs/phase4/play-zoom.png");
                CapturePlay("Assets/Generated/phase4-play-zoom.png");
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
            sb.AppendLine("Phase 4 Play verification");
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

            File.WriteAllText("Logs/phase4-play.txt", sb.ToString());
            WriteDone(sb.ToString() + SnapshotValues() + BoundsReport());
            Running = false;
        }

        static void WriteDone(string text)
        {
            File.WriteAllText(DonePath, text);
            Debug.Log("Phase4VillageBuild done:\n" + text);
        }
    }
}
