using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Captures village review views. Drop Logs/village-cmd.txt with: before | after | play-shot
    /// </summary>
    [InitializeOnLoad]
    public static class VillageReviewCapture
    {
        const string ScenePath = "Assets/Scenes/SnowGlobe.unity";
        const string CmdPath = "Logs/village-review-legacy-cmd.txt";
        const string DonePath = "Logs/village-done.txt";

        static VillageReviewCapture()
        {
            EditorApplication.update += Tick;
        }

        static void Tick()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
                return;
            if (!File.Exists(CmdPath))
                return;

            string raw = File.ReadAllText(CmdPath).Trim();
            File.Delete(CmdPath);
            if (File.Exists(DonePath))
                File.Delete(DonePath);

            try
            {
                if (raw == "play-shot")
                {
                    if (!EditorApplication.isPlaying)
                        throw new System.Exception("Play mode required for play-shot.");
                    Directory.CreateDirectory("Logs/village-review/play");
                    ScreenCapture.CaptureScreenshot("Logs/village-review/play/game.png");
                    File.WriteAllText(DonePath, "play-shot\nOK");
                    return;
                }

                if (EditorApplication.isPlaying)
                    throw new System.Exception("Stop Play before edit-mode captures.");

                CaptureSet(raw);
                File.WriteAllText(DonePath, raw + "\nOK");
            }
            catch (System.Exception ex)
            {
                File.WriteAllText(DonePath, "FAILED " + raw + "\n" + ex);
                Debug.LogError(ex);
            }
        }

        public static void CaptureSet(string label)
        {
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Camera cam = Camera.main;
            if (cam == null)
                throw new System.Exception("Main Camera missing.");

            foreach (var particles in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
                particles.Simulate(3.5f, true, true);

            string folder = "Logs/village-review/" + label;
            string preview = "Home Previews/Village Review";
            Directory.CreateDirectory(folder);
            Directory.CreateDirectory(preview);

            float savedNear = cam.nearClipPlane;
            float savedFov = cam.fieldOfView;
            Vector3 savedPos = cam.transform.position;
            Quaternion savedRot = cam.transform.rotation;
            cam.nearClipPlane = 0.04f;

            Capture(cam, folder, preview, label, "01-globe", new Vector3(1.15f, 2.55f, -8.25f), new Vector3(0f, 2.12f, 0f), 30f);
            Capture(cam, folder, preview, label, "02-square", new Vector3(0.18f, 1.52f, -0.58f), new Vector3(0f, 1.16f, 0.06f), 42f);
            Capture(cam, folder, preview, label, "03-streets", new Vector3(0.05f, 2.35f, -1.55f), new Vector3(0f, 1.12f, 0.02f), 40f);
            CaptureHome(cam, folder, preview, label, "04-brooks", "David and Dori Retreat", 0.42f, 0.22f);
            CaptureHome(cam, folder, preview, label, "05-harvey", "Alan Harvey Residence", 0.38f, 0.24f);
            CaptureHome(cam, folder, preview, label, "06-maguire", "Karen and Mike Ranch", 0.46f, 0.22f);

            var denise = GameObject.Find("Denise Brooks Residence");
            if (denise != null)
                CaptureHome(cam, folder, preview, label, "07-denise", "Denise Brooks Residence", 0.48f, 0.24f);
            else
                Capture(cam, folder, preview, label, "07-denise-site", new Vector3(-0.10f, 1.48f, -1.05f), new Vector3(-0.36f, 1.08f, -0.62f), 40f);

            Capture(cam, folder, preview, label, "08-walk-square", new Vector3(0.02f, 1.18f, -0.52f), new Vector3(0f, 1.16f, 0.08f), 62f);
            Capture(cam, folder, preview, label, "09-night", new Vector3(0.55f, 1.72f, -0.95f), new Vector3(-0.05f, 1.18f, 0.05f), 38f);

            cam.nearClipPlane = savedNear;
            cam.fieldOfView = savedFov;
            cam.transform.SetPositionAndRotation(savedPos, savedRot);
        }

        static void CaptureHome(Camera cam, string folder, string preview, string label, string name, string homeName, float back, float up)
        {
            var home = GameObject.Find(homeName);
            Vector3 look = home != null ? home.transform.position + Vector3.up * 0.10f : new Vector3(0f, 1.12f, 0f);
            Vector3 forward = home != null ? home.transform.forward : Vector3.back;
            Vector3 camPos = look - forward * back + Vector3.up * up + homeRight(home) * 0.16f;
            Capture(cam, folder, preview, label, name, camPos, look, 36f);
        }

        static Vector3 homeRight(GameObject home)
        {
            return home != null ? home.transform.right : Vector3.right;
        }

        static void Capture(Camera cam, string folder, string preview, string label, string name, Vector3 pos, Vector3 look, float fov)
        {
            cam.fieldOfView = fov;
            cam.transform.position = pos;
            cam.transform.rotation = Quaternion.LookRotation((look - pos).normalized, Vector3.up);

            var rt = new RenderTexture(1600, 900, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(1600, 900, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0);
            tex.Apply();
            cam.targetTexture = null;
            RenderTexture.active = null;
            byte[] png = tex.EncodeToPNG();
            File.WriteAllBytes(folder + "/" + name + ".png", png);
            File.WriteAllBytes(preview + "/" + label + "-" + name + ".png", png);
            Object.DestroyImmediate(tex);
            rt.Release();
            Object.DestroyImmediate(rt);
        }
    }
}
