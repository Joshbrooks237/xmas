using System.IO;
using UnityEditor;
using UnityEngine;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Live Game-view isolation. Write a command into Logs/light-probe-cmd.txt.
    /// </summary>
    [InitializeOnLoad]
    public static class LightOrbGameViewProbe
    {
        const string CmdPath = "Logs/light-probe-cmd.txt";
        const string AckPath = "Logs/light-probe-ack.txt";

        static LightOrbGameViewProbe()
        {
            EditorApplication.update += Tick;
        }

        static void Tick()
        {
            if (!EditorApplication.isPlaying || EditorApplication.isCompiling)
                return;
            if (!File.Exists(CmdPath))
                return;

            string cmd = File.ReadAllText(CmdPath).Trim();
            File.Delete(CmdPath);
            Apply(cmd);
            File.WriteAllText(AckPath, cmd + "\n" + System.DateTime.Now.ToString("HH:mm:ss.fff"));
        }

        static void Apply(string cmd)
        {
            Restore();
            if (cmd == "restore" || cmd == "all-on")
                return;

            if (cmd.StartsWith("yaw:"))
            {
                float yaw;
                if (float.TryParse(cmd.Substring(4), out yaw))
                    SetYaw(yaw);
                return;
            }

            if (cmd == "no-glass")
            {
                SetActive("Glass Outer", false);
                SetActive("Glass Inner", false);
            }
            else if (cmd == "no-haze") SetActive("Interior Haze", false);
            else if (cmd == "no-warm-interior") SetActive("Warm Interior Glow", false);
            else if (cmd == "no-warm-fill") SetActive("Warm Fill", false);
            else if (cmd == "no-cool-rim") SetActive("Cool Rim", false);
            else if (cmd == "no-moon") SetActive("Moon Key", false);
            else if (cmd == "no-snow") SetActive("Snowfall", false);
            else if (cmd == "no-probe") SetActive("Globe Reflection Probe", false);
            else if (cmd == "no-gold") DisableGold();
            else if (cmd == "no-point-lights") DisablePointLights();
            else if (cmd == "no-sharon") DisableSharonLights();
            else if (cmd == "no-post")
            {
                Camera cam = Camera.main;
                if (cam != null)
                {
                    var extra = cam.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
                    if (extra != null)
                        extra.renderPostProcessing = false;
                }
            }
            else if (cmd == "freeze")
            {
                var orbit = Object.FindFirstObjectByType<SnowGlobeOrbitCamera>();
                if (orbit != null)
                {
                    orbit.ControlsActive = false;
                    orbit.RestoreDefaultView();
                }
            }
        }

        static void Restore()
        {
            SetActive("Glass Outer", true);
            SetActive("Glass Inner", true);
            SetActive("Interior Haze", true);
            SetActive("Warm Interior Glow", true);
            SetActive("Warm Fill", true);
            SetActive("Cool Rim", true);
            SetActive("Moon Key", true);
            SetActive("Snowfall", true);
            SetActive("Globe Reflection Probe", true);
            EnableGold();
            EnableAllLights();
            Camera cam = Camera.main;
            if (cam != null)
            {
                var extra = cam.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
                if (extra != null)
                    extra.renderPostProcessing = true;
            }
        }

        static void SetYaw(float yaw)
        {
            Camera cam = Camera.main;
            if (cam == null)
                return;
            var orbit = Object.FindFirstObjectByType<SnowGlobeOrbitCamera>();
            if (orbit != null)
                orbit.ControlsActive = false;
            Vector3 focus = new Vector3(0f, 2.12f, 0f);
            Quaternion rotation = Quaternion.Euler(7.5f, yaw, 0f);
            cam.transform.position = focus + rotation * (Vector3.back * 8.35f);
            cam.transform.rotation = Quaternion.LookRotation(focus - cam.transform.position, Vector3.up);
        }

        static void SetActive(string name, bool active)
        {
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (t.name == name)
                    t.gameObject.SetActive(active);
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

        static void DisablePointLights()
        {
            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (light.type == LightType.Point)
                    light.enabled = false;
            }
        }

        static void DisableSharonLights()
        {
            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (light.type == LightType.Point && light.range < 0.5f)
                    light.enabled = false;
            }
        }

        static void EnableAllLights()
        {
            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                light.enabled = true;
        }
    }
}
