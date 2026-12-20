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
        const string VillageCmdPath = "Logs/village-cmd.txt";
        const string VillageDonePath = "Logs/village-done.txt";

        static VisualFidelityCapture()
        {
            EditorApplication.update += Tick;
        }

        static void Tick()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
                return;

            if (File.Exists(VillageCmdPath))
            {
                string villageRaw = File.ReadAllText(VillageCmdPath).Trim();
                File.Delete(VillageCmdPath);
                if (File.Exists(VillageDonePath))
                    File.Delete(VillageDonePath);

                try
                {
                    if (villageRaw == "play-shot")
                    {
                        if (!EditorApplication.isPlaying)
                            throw new System.Exception("Play mode required for play-shot.");
                        Directory.CreateDirectory("Logs/village-review/play");
                        ScreenCapture.CaptureScreenshot("Logs/village-review/play/game.png");
                        File.WriteAllText(VillageDonePath, "play-shot\nOK");
                        return;
                    }

                    if (EditorApplication.isPlaying)
                        throw new System.Exception("Stop Play before edit-mode captures.");

                    CaptureVillageSet(villageRaw);
                    File.WriteAllText(VillageDonePath, villageRaw + "\nOK");
                }
                catch (System.Exception ex)
                {
                    File.WriteAllText(VillageDonePath, "FAILED " + villageRaw + "\n" + ex);
                    Debug.LogError(ex);
                }

                return;
            }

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

        static void CaptureVillageSet(string label)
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

            CaptureVillage(cam, folder, preview, label, "01-globe", new Vector3(1.15f, 2.55f, -8.25f), new Vector3(0f, 2.12f, 0f), 30f);
            CaptureVillage(cam, folder, preview, label, "02-square", new Vector3(0.48f, 1.42f, -0.92f), new Vector3(0.00f, 1.20f, 0.04f), 40f);
            CaptureVillage(cam, folder, preview, label, "03-streets", new Vector3(0.18f, 2.15f, -1.62f), new Vector3(-0.04f, 1.12f, -0.08f), 42f);
            CaptureHomeFront(cam, folder, preview, label, "04-brooks", "David and Dori Retreat", 1.16f, 0.14f);
            CaptureHomeFront(cam, folder, preview, label, "05-harvey", "Alan Harvey Residence", 1.04f, 0.16f);
            CaptureHomeFront(cam, folder, preview, label, "06-maguire", "Karen and Mike Ranch", 1.16f, 0.17f);

            var denise = GameObject.Find("Denise Brooks Residence");
            if (denise != null)
            {
                CaptureHomeFront(cam, folder, preview, label, "07-denise", "Denise Brooks Residence", 0.98f, 0.16f);
                Vector3 patioLook = denise.transform.TransformPoint(new Vector3(0.02f, 0.05f, 0.16f));
                Vector3 patioCam = denise.transform.position + denise.transform.forward * 0.58f + denise.transform.right * 0.18f + Vector3.up * 0.16f;
                CaptureVillage(cam, folder, preview, label, "07b-denise-patio", patioCam, patioLook, 42f);
            }
            else
                CaptureVillage(cam, folder, preview, label, "07-denise-site", new Vector3(-0.10f, 1.48f, -1.05f), new Vector3(-0.36f, 1.08f, -0.62f), 40f);

            CaptureVillage(cam, folder, preview, label, "08-walk-square", new Vector3(0.30f, 1.20f, -0.96f), new Vector3(0.00f, 1.18f, 0.04f), 52f);
            CaptureVillage(cam, folder, preview, label, "09-night", new Vector3(0.62f, 1.58f, -1.05f), new Vector3(-0.04f, 1.18f, 0.02f), 38f);
            CaptureVillage(cam, folder, preview, label, "10-walk-loop", new Vector3(-0.08f, 1.20f, -0.72f), new Vector3(-0.48f, 1.12f, -0.22f), 54f);
            CaptureHomeFront(cam, folder, preview, label, "11-walk-maguire", "Karen and Mike Ranch", 0.86f, 0.13f);
            CaptureHomeFront(cam, folder, preview, label, "12-walk-harvey", "Alan Harvey Residence", 0.78f, 0.13f);
            CaptureHomeFront(cam, folder, preview, label, "13-walk-brooks", "David and Dori Retreat", 0.80f, 0.13f);

            cam.nearClipPlane = savedNear;
            cam.fieldOfView = savedFov;
            cam.transform.SetPositionAndRotation(savedPos, savedRot);
        }

        static void CaptureHomeFront(Camera cam, string folder, string preview, string label, string name, string homeName, float back, float up)
        {
            var home = GameObject.Find(homeName);
            Vector3 look = home != null ? home.transform.position + Vector3.up * 0.07f : new Vector3(0f, 1.12f, 0f);
            Vector3 front = home != null ? -home.transform.forward : Vector3.back;
            front.y = 0f;
            if (front.sqrMagnitude < 0.0001f)
                front = Vector3.back;
            front.Normalize();
            Vector3 right = home != null ? home.transform.right : Vector3.right;
            Vector3 camPos = look + front * back + Vector3.up * up + right * 0.10f;
            float fov = back < 0.95f ? 46f : 38f;
            CaptureVillage(cam, folder, preview, label, name, camPos, look + Vector3.up * 0.01f, fov);
        }

        static void CaptureTerritory(Camera cam, string folder, string preview, string label, string name, string homeA, string homeB, float back)
        {
            var a = GameObject.Find(homeA);
            var b = GameObject.Find(homeB);
            Vector3 look = new Vector3(0f, 1.14f, 0.78f);
            if (a != null && b != null)
                look = (a.transform.position + b.transform.position) * 0.5f + Vector3.up * 0.08f;
            else if (a != null)
                look = a.transform.position + Vector3.up * 0.08f;

            var square = GameObject.Find("Village Square");
            Vector3 dir = Vector3.back;
            if (square != null)
            {
                dir = square.transform.position - look;
                dir.y = 0f;
                if (dir.sqrMagnitude < 0.0001f)
                    dir = Vector3.back;
                dir.Normalize();
            }

            Vector3 camPos = look + dir * back + Vector3.up * 0.12f;
            CaptureVillage(cam, folder, preview, label, name, camPos, look, 40f);
        }

        static void CaptureFromSquare(Camera cam, string folder, string preview, string label, string name, string homeName, float back)
        {
            var home = GameObject.Find(homeName);
            var square = GameObject.Find("Village Square");
            Vector3 look = home != null ? home.transform.position + Vector3.up * 0.08f : new Vector3(0f, 1.10f, 0f);
            Vector3 dir = Vector3.back;
            if (home != null && square != null)
            {
                dir = square.transform.position - home.transform.position;
                dir.y = 0f;
                if (dir.sqrMagnitude < 0.0001f)
                    dir = Vector3.back;
                dir.Normalize();
            }

            Vector3 camPos = look + dir * back + Vector3.up * 0.22f;
            CaptureVillage(cam, folder, preview, label, name, camPos, look, 38f);
        }

        static void CaptureVillageHome(Camera cam, string folder, string preview, string label, string name, string homeName, float back, float up)
        {
            var home = GameObject.Find(homeName);
            Vector3 look = home != null ? home.transform.position + Vector3.up * 0.07f : new Vector3(0f, 1.10f, 0f);
            Vector3 towardSquare = Vector3.back;
            var square = GameObject.Find("Village Square");
            if (home != null && square != null)
            {
                towardSquare = square.transform.position - home.transform.position;
                towardSquare.y = 0f;
                if (towardSquare.sqrMagnitude < 0.0001f)
                    towardSquare = Vector3.back;
                towardSquare.Normalize();
            }

            Vector3 right = Vector3.Cross(Vector3.up, towardSquare).normalized;
            Vector3 camPos = look + towardSquare * back + Vector3.up * 0.12f + right * 0.16f;
            CaptureVillage(cam, folder, preview, label, name, camPos, look, 38f);
        }

        static void CaptureVillage(Camera cam, string folder, string preview, string label, string name, Vector3 pos, Vector3 look, float fov)
        {
            string path = folder + "/" + name + ".png";
            Capture(cam, path, pos, look, fov);
            File.Copy(path, preview + "/" + label + "-" + name + ".png", true);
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
