using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Command runner for the village lighting work. dump, capture and shrubreport are read-only; stage1 and
    /// stage1save delegate to VillageLightingStage1. Nothing runs unless a command file exists.
    /// Drive it by dropping Logs/lighting-cmd.txt with one of:
    ///   dump                 write every light and the render settings to Logs/lighting-dump.txt
    ///   capture &lt;label&gt;      render the fixed review cameras to Home Previews/Lighting Review/
    ///   shrubreport &lt;label&gt;  write hedge/override/integrity numbers to Logs/shrub-report-&lt;label&gt;.txt
    ///   stage1 | stage1save  apply lighting Stage 1 in memory / apply and save (see VillageLightingStage1)
    /// Results are written to Logs/lighting-done.txt. The sceneDirty value is informational only: script edits made
    /// without Undo/SetDirty may not raise it, so verify with a file hash instead.
    /// </summary>
    [InitializeOnLoad]
    public static class VillageLightingPass
    {
        const string ScenePath = "Assets/Scenes/SnowGlobe.unity";
        const string CmdPath = "Logs/lighting-cmd.txt";
        const string DonePath = "Logs/lighting-done.txt";
        const string PreviewFolder = "Home Previews/Lighting Review";

        static VillageLightingPass()
        {
            EditorApplication.update += Tick;
        }

        static void Tick()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlaying)
                return;
            if (!File.Exists(CmdPath))
                return;

            string raw = File.ReadAllText(CmdPath).Trim();
            File.Delete(CmdPath);
            if (File.Exists(DonePath))
                File.Delete(DonePath);

            try
            {
                string[] parts = raw.Split(new[] { ' ' }, 2);
                switch (parts[0])
                {
                    case "dump":
                        DumpLights();
                        break;
                    case "capture":
                        CaptureSet(parts.Length > 1 ? parts[1] : "shot");
                        break;
                    case "stage1":
                        VillageLightingStage1.Apply(false);
                        break;
                    case "stage1save":
                        VillageLightingStage1.Apply(true);
                        break;
                    case "shrubreport":
                        ShrubReport(parts.Length > 1 ? parts[1] : "report");
                        break;
                    case "fixmeshes":
                        VillageMeshWindingFix.FixAllVillageMeshes();
                        break;
                    case "fixscene":
                        VillageMeshWindingFix.FixSceneShrubsAndSign();
                        break;
                    case "fixpolish":
                        VillageMeshWindingFix.FixPolish();
                        break;
                    case "auditpaths":
                        VillagePathConnectivity.AuditPaths();
                        break;
                    case "repairpaths":
                        VillagePathConnectivity.RepairPaths();
                        break;
                    case "verifywalk":
                        VillagePathConnectivity.StartWalkVerify();
                        break;
                    case "buildwebgl":
                        BuildWebGL();
                        break;
                    default:
                        throw new System.Exception("Unknown command: " + raw);
                }

                File.WriteAllText(DonePath, raw + "\nOK sceneDirty=" + EditorSceneManager.GetActiveScene().isDirty);
            }
            catch (System.Exception ex)
            {
                File.WriteAllText(DonePath, "FAILED " + raw + "\n" + ex);
                Debug.LogError(ex);
            }
        }

        static void EnsureScene()
        {
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        // ------------------------------------------------------------------ dump

        static void DumpLights()
        {
            EnsureScene();
            var sb = new StringBuilder();
            sb.AppendLine("RenderSettings ambientMode=" + RenderSettings.ambientMode + " sky=" + RenderSettings.ambientSkyColor
                + " eq=" + RenderSettings.ambientEquatorColor + " ground=" + RenderSettings.ambientGroundColor
                + " fog=" + RenderSettings.fogColor + " density=" + RenderSettings.fogDensity
                + " reflInt=" + RenderSettings.reflectionIntensity);
            foreach (string n in new[] { "Denise Brooks Residence", "Denise Patio", "Village Square", "Village", "Communal Christmas Tree" })
            {
                var go = GameObject.Find(n);
                if (go != null)
                    sb.AppendLine(n + " pos=" + go.transform.position.ToString("F3") + " euler=" + go.transform.eulerAngles.ToString("F1")
                        + " lossy=" + go.transform.lossyScale.ToString("F3"));
            }

            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                sb.AppendLine(Path(light.transform) + " | " + light.type + " | col=" + light.color.ToString("F2")
                    + " | int=" + light.intensity.ToString("F2") + " | rng=" + light.range.ToString("F3")
                    + " | shadow=" + light.shadows + " | pos=" + light.transform.position.ToString("F3")
                    + " | mode=" + light.renderMode);
            }

            File.WriteAllText("Logs/lighting-dump.txt", sb.ToString());
        }

        static string Path(Transform t)
        {
            string p = t.name;
            int depth = 0;
            while (t.parent != null && depth++ < 3)
            {
                t = t.parent;
                p = t.name + "/" + p;
            }

            return p;
        }

        // --------------------------------------------------------------- capture

        struct Shot
        {
            public string name;
            public Vector3 pos;
            public Vector3 look;
            public float fov;
        }

        static void CaptureSet(string label)
        {
            EnsureScene();
            Camera cam = Camera.main;
            if (cam == null)
                throw new System.Exception("Main Camera missing.");

            var savedSeeds = new System.Collections.Generic.Dictionary<ParticleSystem, KeyValuePair<bool, uint>>();
            foreach (var particles in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
            {
                savedSeeds[particles] = new KeyValuePair<bool, uint>(particles.useAutoRandomSeed, particles.randomSeed);
                particles.useAutoRandomSeed = false;
                particles.randomSeed = 4242;
                particles.Simulate(3.5f, true, true);
            }

            var orbit = cam.GetComponent<SnowGlobe.SnowGlobeOrbitCamera>();
            bool orbitWasActive = orbit != null && orbit.ControlsActive;
            if (orbit != null)
                orbit.ControlsActive = false;

            Directory.CreateDirectory(PreviewFolder);
            float savedNear = cam.nearClipPlane;
            float savedFov = cam.fieldOfView;
            Vector3 savedPos = cam.transform.position;
            Quaternion savedRot = cam.transform.rotation;
            cam.nearClipPlane = 0.04f;

            try
            {
                var shots = BuildShots();
                // Warm up once so URP allocates shadow maps and SSAO targets before the first real frame.
                Render(cam, shots[0], null);
                foreach (var shot in shots)
                    Render(cam, shot, PreviewFolder + "/" + label + "-" + shot.name + ".png");
            }
            finally
            {
                cam.nearClipPlane = savedNear;
                cam.fieldOfView = savedFov;
                cam.transform.SetPositionAndRotation(savedPos, savedRot);
                if (orbit != null)
                    orbit.ControlsActive = orbitWasActive;
                foreach (var kv in savedSeeds)
                {
                    if (kv.Key == null)
                        continue;
                    kv.Key.randomSeed = kv.Value.Value;
                    kv.Key.useAutoRandomSeed = kv.Value.Key;
                }
            }
        }

        static System.Collections.Generic.List<Shot> BuildShots()
        {
            var list = new System.Collections.Generic.List<Shot>();
            list.Add(new Shot { name = "01-globe", pos = new Vector3(1.15f, 2.55f, -8.25f), look = new Vector3(0f, 2.12f, 0f), fov = 30f });
            list.Add(new Shot { name = "02-square-aerial", pos = new Vector3(0.55f, 1.72f, -0.95f), look = new Vector3(-0.05f, 1.18f, 0.05f), fov = 38f });
            list.Add(new Shot { name = "03-square-walk", pos = new Vector3(0.34f, 1.19f, -0.30f), look = new Vector3(-0.02f, 1.17f, 0.10f), fov = 62f });
            list.Add(new Shot { name = "04-square-tree", pos = new Vector3(-0.42f, 1.22f, -0.20f), look = new Vector3(0.00f, 1.24f, 0.04f), fov = 55f });
            list.Add(new Shot { name = "05-denise-front", pos = new Vector3(0.000f, 1.248f, -0.341f), look = new Vector3(0.000f, 1.108f, -0.656f), fov = 46f });
            list.Add(new Shot { name = "06-denise-three-quarter", pos = new Vector3(0.32f, 1.24f, -0.34f), look = new Vector3(-0.02f, 1.13f, -0.68f), fov = 42f });
            list.Add(new Shot { name = "07-denise-roofline", pos = new Vector3(-0.30f, 1.30f, -0.30f), look = new Vector3(0.00f, 1.16f, -0.68f), fov = 40f });
            var patio = GameObject.Find("Denise Patio");
            if (patio != null)
            {
                // Patio local +z points to the rear of the house (away from the square). The baked hedge strip
                // lives along the patio's rear edge at local z ~0.15.
                Transform t = patio.transform;
                Vector3 rear = t.TransformDirection(Vector3.forward);
                Vector3 right = t.TransformDirection(Vector3.right);
                Vector3 hedge = t.TransformPoint(new Vector3(0f, 0.02f, 0.15f));
                list.Add(new Shot { name = "08-patio-rear-high", pos = hedge + Vector3.up * 0.55f + rear * 0.30f, look = hedge, fov = 40f });
                list.Add(new Shot { name = "09-patio-side-high", pos = hedge + Vector3.up * 0.50f + right * 0.62f - rear * 0.12f, look = hedge, fov = 42f });
                list.Add(new Shot { name = "10-patio-top-down", pos = hedge + Vector3.up * 0.95f - rear * 0.10f, look = hedge - rear * 0.05f, fov = 38f });
            }

            var sign = GameObject.Find("Live Laugh Love Sign");
            if (sign != null)
            {
                Vector3 sp = sign.transform.position;
                list.Add(new Shot { name = "11-denise-sign", pos = sp + new Vector3(0.02f, 0.06f, 0.34f), look = sp + new Vector3(0f, 0.01f, 0f), fov = 40f });
            }

            var sharon = GameObject.Find("Sharon Hawaiian Residence");
            if (sharon != null)
            {
                Vector3 sp = sharon.transform.position;
                Vector3 fwd = (-sp); fwd.y = 0f; fwd.Normalize();
                list.Add(new Shot { name = "12-sharon-front", pos = sp + fwd * 0.62f + Vector3.up * 0.24f, look = sp + Vector3.up * 0.12f, fov = 46f });
            }

            var robert = GameObject.Find("Robert Residence");
            if (robert != null)
            {
                Vector3 rp = robert.transform.position;
                Vector3 fwd = (-rp); fwd.y = 0f; fwd.Normalize();
                list.Add(new Shot { name = "13-robert-front", pos = rp + fwd * 0.62f + Vector3.up * 0.24f, look = rp + Vector3.up * 0.12f, fov = 46f });
            }

            return list;
        }

        static void BuildWebGL()
        {
            EnsureScene();
            string outDir = "Builds/WebGL";
            Directory.CreateDirectory(outDir);
            var opts = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = outDir,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(opts);
            var sb = new StringBuilder();
            sb.AppendLine($"result={report.summary.result}");
            sb.AppendLine($"errors={report.summary.totalErrors} warnings={report.summary.totalWarnings}");
            sb.AppendLine($"totalSize={report.summary.totalSize} totalTime={report.summary.totalTime}");
            sb.AppendLine($"outputPath={report.summary.outputPath}");
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/webgl-build-report.txt", sb.ToString());
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
                throw new System.Exception("WebGL build failed: " + report.summary.result + " errors=" + report.summary.totalErrors);
        }

        static void ShrubReport(string label)
        {
            EnsureScene();
            var sb = new StringBuilder();
            int gos = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
            int missing = 0;
            foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                missing += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
            sb.AppendLine("scene=" + EditorSceneManager.GetActiveScene().path + " transforms=" + gos + " missingScripts=" + missing
                + " lights=" + Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Length);

            foreach (string home in new[] { "Denise Patio", "Denise Brooks Residence", "Robert Residence", "Alan Harvey Residence", "John Harvey Residence", "Karen and Mike Ranch" })
            {
                var root = GameObject.Find(home);
                if (root == null)
                {
                    sb.AppendLine(home + ": NOT FOUND");
                    continue;
                }

                sb.AppendLine("== " + home + " | prefab=" + PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(root)
                    + " | root pos=" + root.transform.position.ToString("F3") + " scale=" + root.transform.localScale.ToString("F3"));
                Transform shrub = null;
                foreach (var c in root.GetComponentsInChildren<Transform>(true))
                    if (c.name == "VillageShrub")
                        shrub = c;

                if (shrub == null)
                {
                    sb.AppendLine("   no VillageShrub child");
                    continue;
                }

                sb.AppendLine("   child local pos=" + shrub.localPosition.ToString("F4") + " euler=" + shrub.localEulerAngles.ToString("F1")
                    + " scale=" + shrub.localScale.ToString("F4"));

                // Prefab overrides that target this child transform.
                int transformOverrides = 0;
                var mods = PrefabUtility.GetPropertyModifications(root);
                var asset = PrefabUtility.GetCorrespondingObjectFromSource(shrub);
                if (mods != null)
                    foreach (var m in mods)
                        if (m.target == asset && m.propertyPath.StartsWith("m_Local"))
                            transformOverrides++;
                sb.AppendLine("   m_Local* overrides on child=" + transformOverrides);

                Bounds? childB = null, restB = null;
                foreach (var r in root.GetComponentsInChildren<Renderer>(true))
                {
                    bool isChild = r.transform == shrub || r.transform.IsChildOf(shrub);
                    if (isChild)
                    {
                        if (childB == null) childB = r.bounds; else { var b = childB.Value; b.Encapsulate(r.bounds); childB = b; }
                    }
                    else if (!r.name.Contains("Snow") && !r.name.Contains("Light"))
                    {
                        if (restB == null) restB = r.bounds; else { var b = restB.Value; b.Encapsulate(r.bounds); restB = b; }
                    }
                }

                if (childB != null)
                    sb.AppendLine("   hedge world bounds center=" + childB.Value.center.ToString("F3") + " size=" + childB.Value.size.ToString("F3"));
                if (restB != null)
                    sb.AppendLine("   rest-of-" + home + " world bounds center=" + restB.Value.center.ToString("F3") + " size=" + restB.Value.size.ToString("F3"));
                if (childB != null && restB != null)
                    sb.AppendLine("   hedge center inside rest bounds (xz)? " + (restB.Value.Contains(new Vector3(childB.Value.center.x, restB.Value.center.y, childB.Value.center.z))));
            }

            File.WriteAllText("Logs/shrub-report-" + label + ".txt", sb.ToString());
        }

        static void Render(Camera cam, Shot shot, string file)
        {
            cam.fieldOfView = shot.fov;
            cam.transform.position = shot.pos;
            cam.transform.rotation = Quaternion.LookRotation((shot.look - shot.pos).normalized, Vector3.up);

            var rt = new RenderTexture(1600, 900, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;
            cam.Render();
            if (file != null)
            {
                RenderTexture.active = rt;
                var tex = new Texture2D(1600, 900, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0);
                tex.Apply();
                File.WriteAllBytes(file, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
            }

            cam.targetTexture = null;
            RenderTexture.active = null;
            rt.Release();
            Object.DestroyImmediate(rt);
        }
    }
}
