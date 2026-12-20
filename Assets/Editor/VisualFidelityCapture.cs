using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Captures exterior, aerial, square, and Sharon close-up views for visual-fidelity review.
    /// Drop Logs/fidelity-cmd.txt with: before | after
    /// </summary>
    [InitializeOnLoad]
    public static class VisualFidelityCapture
    {
        const string ScenePath = "Assets/Scenes/SnowGlobe.unity";
        const string CmdPath = "Logs/fidelity-cmd.txt";
        const string DonePath = "Logs/fidelity-done.txt";

        static VisualFidelityCapture()
        {
            EditorApplication.update += Tick;
        }

        static void Tick()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
                return;
            if (!File.Exists(CmdPath) || EditorApplication.isPlaying)
                return;

            string raw = File.ReadAllText(CmdPath).Trim();
            File.Delete(CmdPath);
            if (File.Exists(DonePath))
                File.Delete(DonePath);

            try
            {
                CaptureSet(raw);
                File.WriteAllText(DonePath, raw + "\nOK");
            }
            catch (System.Exception ex)
            {
                File.WriteAllText(DonePath, "FAILED " + raw + "\n" + ex);
                Debug.LogError(ex);
            }
        }

        static void CaptureSet(string label)
        {
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Camera cam = Camera.main;
            if (cam == null)
                throw new System.Exception("Main Camera missing.");

            foreach (var particles in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
                particles.Simulate(3.5f, true, true);

            string folder = "Logs/visual-fidelity/" + label;
            Directory.CreateDirectory(folder);
            Directory.CreateDirectory("Home Previews/Visual Fidelity");

            float savedNear = cam.nearClipPlane;
            float savedFov = cam.fieldOfView;
            Vector3 savedPos = cam.transform.position;
            Quaternion savedRot = cam.transform.rotation;
            cam.nearClipPlane = 0.05f;

            Capture(cam, folder + "/01-exterior.png", new Vector3(1.15f, 2.55f, -8.25f), new Vector3(0f, 2.12f, 0f), 30f);
            Capture(cam, folder + "/02-aerial.png", new Vector3(0.15f, 5.65f, -2.55f), new Vector3(0f, 1.28f, 0.05f), 36f);
            Capture(cam, folder + "/03-square.png", new Vector3(0.22f, 1.58f, -0.62f), new Vector3(-0.02f, 1.18f, 0.08f), 40f);

            var home = GameObject.Find("Sharon Hawaiian Residence");
            Vector3 sharonLook = home != null ? home.transform.position + Vector3.up * 0.11f : new Vector3(-0.54f, 1.12f, 0.61f);
            Vector3 sharonCam = new Vector3(0.282f, 1.235f, 0.369f);
            Capture(cam, folder + "/04-sharon-close.png", sharonCam, sharonLook, 34f);

            cam.nearClipPlane = savedNear;
            cam.fieldOfView = savedFov;
            cam.transform.position = savedPos;
            cam.transform.rotation = savedRot;

            File.Copy(folder + "/01-exterior.png", "Home Previews/Visual Fidelity/" + label + "-01-exterior.png", true);
            File.Copy(folder + "/02-aerial.png", "Home Previews/Visual Fidelity/" + label + "-02-aerial.png", true);
            File.Copy(folder + "/03-square.png", "Home Previews/Visual Fidelity/" + label + "-03-square.png", true);
            File.Copy(folder + "/04-sharon-close.png", "Home Previews/Visual Fidelity/" + label + "-04-sharon-close.png", true);

            if (label == "refine2")
            {
                File.Copy(folder + "/01-exterior.png", "Home Previews/Visual Fidelity/sharon-refine2-04-globe-exterior.png", true);
            }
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

            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? "Logs");
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            rt.Release();
            Object.DestroyImmediate(rt);
        }
    }
}
