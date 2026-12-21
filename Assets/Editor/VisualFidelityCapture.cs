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
        static readonly System.Collections.Generic.List<MeshCollider> CaptureSightColliders = new System.Collections.Generic.List<MeshCollider>();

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

            var orbit = cam.GetComponent<SnowGlobe.SnowGlobeOrbitCamera>();
            bool orbitWasActive = orbit != null && orbit.ControlsActive;
            if (orbit != null)
                orbit.ControlsActive = false;

            BeginCaptureSightColliders();
            try
            {
                CaptureVillageSetBody(cam, label);
            }
            finally
            {
                EndCaptureSightColliders();
                if (orbit != null)
                    orbit.ControlsActive = orbitWasActive;
            }
        }

        static void CaptureVillageSetBody(Camera cam, string label)
        {
            string folder = "Logs/village-review/" + label;
            string preview = "Home Previews/Village Review";
            Directory.CreateDirectory(folder);
            Directory.CreateDirectory(preview);
            File.WriteAllText("Logs/village-cameras.txt", label + "\n");

            float savedNear = cam.nearClipPlane;
            float savedFov = cam.fieldOfView;
            Vector3 savedPos = cam.transform.position;
            Quaternion savedRot = cam.transform.rotation;
            cam.nearClipPlane = 0.04f;
            WarmupCapture(cam);

            Vector3 globeCam = new Vector3(1.15f, 2.55f, -8.25f);
            Vector3 globeLook = new Vector3(0f, 2.12f, 0f);
            if (CameraBlocked(globeCam) || ViewBlocked(globeCam, globeLook))
            {
                globeCam = new Vector3(0.35f, 2.72f, -8.55f);
                if (CameraBlocked(globeCam) || ViewBlocked(globeCam, globeLook))
                    globeCam = new Vector3(-1.35f, 2.68f, -8.15f);
            }
            CaptureVillage(cam, folder, preview, label, "01-globe", globeCam, globeLook, 30f);
            File.AppendAllText("Logs/village-cameras.txt",
                label + "-01-globe cam=" + cam.transform.position.ToString("F3")
                + " look=" + globeLook.ToString("F3") + "\n");
            Vector3 squareLook = new Vector3(0.04f, 1.14f, 0.06f);
            Vector3 squareCam = WalkStreetCam(new Vector3(-0.02f, 0f, -0.46f));
            squareCam = ClearWalkCamera(squareCam, squareLook, Vector3.forward, Vector3.right, GameObject.Find("Village"));
            CaptureVillage(cam, folder, preview, label, "02-square", squareCam, squareLook, 58f);
            CaptureVillage(cam, folder, preview, label, "03-streets", new Vector3(0.10f, 2.48f, -1.72f), new Vector3(0.00f, 1.08f, 0.00f), 46f);
            CaptureHomeFront(cam, folder, preview, label, "04-brooks", "David and Dori Retreat", 0.60f, 0.22f, 50f, -0.08f);
            CaptureHomeFront(cam, folder, preview, label, "05-harvey", "Alan Harvey Residence", 0.58f, 0.22f, 48f);
            CaptureHomeFront(cam, folder, preview, label, "06-maguire", "Karen and Mike Ranch", 0.60f, 0.22f, 46f, 0.08f);

            var denise = GameObject.Find("Denise Brooks Residence");
            if (denise != null)
            {
                CaptureHomeFront(cam, folder, preview, label, "07-denise", "Denise Brooks Residence", 0.62f, 0.24f, 46f, 0.02f);
                Vector3 patioLook = denise.transform.TransformPoint(new Vector3(0.00f, 0.03f, 0.13f));
                Vector3 patioCam = denise.transform.position + denise.transform.forward * 0.78f + denise.transform.right * 0.16f + Vector3.up * 0.18f;
                patioCam = ClearWalkCamera(patioCam, patioLook, denise.transform.forward, denise.transform.right, GameObject.Find("Village"));
                if (CameraBlocked(patioCam) || ViewBlocked(patioCam, patioLook))
                    patioCam = FindClearPatioCamera(patioLook, denise.transform, GameObject.Find("Village"));
                CaptureVillage(cam, folder, preview, label, "07b-denise-patio", patioCam, patioLook, 42f);
            }
            else
                CaptureVillage(cam, folder, preview, label, "07-denise-site", new Vector3(-0.10f, 1.48f, -1.05f), new Vector3(-0.36f, 1.08f, -0.62f), 40f);

            Vector3 walkSquareLook = new Vector3(0.00f, 1.18f, 0.04f);
            Vector3 walkSquareCam = new Vector3(0.30f, 1.20f, -0.96f);
            walkSquareCam = ClearWalkCamera(walkSquareCam, walkSquareLook, Vector3.forward, Vector3.right, GameObject.Find("Village"));
            CaptureVillage(cam, folder, preview, label, "08-walk-square", walkSquareCam, walkSquareLook, 52f);
            CaptureVillage(cam, folder, preview, label, "09-night", new Vector3(0.42f, 1.52f, -1.18f), new Vector3(-0.04f, 1.14f, -0.04f), 46f);
            Vector3 loopLook = new Vector3(-0.04f, 1.12f, 0.06f);
            Vector3 loopCam = WalkStreetCam(new Vector3(-0.58f, 0f, -0.36f));
            loopCam = ClearWalkCamera(loopCam, loopLook, Vector3.right, Vector3.forward, GameObject.Find("Village"));
            CaptureVillage(cam, folder, preview, label, "10-walk-loop", loopCam, loopLook, 56f);
            CaptureHomeFront(cam, folder, preview, label, "11-walk-maguire", "Karen and Mike Ranch", 0.58f, 0.20f, 46f, 0.08f);
            CaptureHomeFront(cam, folder, preview, label, "12-walk-harvey", "Alan Harvey Residence", 0.56f, 0.20f, 48f);
            CaptureHomeFront(cam, folder, preview, label, "12b-john-harvey", "John Harvey Residence", 0.58f, 0.22f, 46f, 0.08f);
            CaptureHomeFront(cam, folder, preview, label, "13-walk-brooks", "David and Dori Retreat", 0.60f, 0.22f, 50f, -0.08f);
            CaptureHomeFront(cam, folder, preview, label, "14-robert", "Robert Residence", 0.58f, 0.22f, 46f);
            CaptureHomeFront(cam, folder, preview, label, "14b-sharon", "Sharon Hawaiian Residence", 0.62f, 0.22f, 44f);
            CaptureRobertSignBack(cam, folder, preview, label);
            CaptureSignBack(cam, folder, preview, label, "15b-sharon-sign-back", "SHARON");
            CaptureSignBack(cam, folder, preview, label, "16-dave-sign-back", "DAVE & DORI");
            CaptureSignBack(cam, folder, preview, label, "17-harvey-sign-back", "HARVEY Sign");
            CaptureSignBack(cam, folder, preview, label, "18-brooks-crest-back", "BROOKS Entrance");
            CaptureSignBack(cam, folder, preview, label, "19-maguire-sign-back", "MAGUIRE Sign");
            CaptureSignBack(cam, folder, preview, label, "19b-john-harvey-sign-back", "JOHN HARVEY");
            CaptureDeniseYardSignFront(cam, folder, preview, label);
            CaptureDeniseYardSignBack(cam, folder, preview, label);
            CaptureSharonLanai(cam, folder, preview, label);
            CaptureVillage(cam, folder, preview, label, "01-globe", globeCam, globeLook, 30f);

            cam.nearClipPlane = savedNear;
            cam.fieldOfView = savedFov;
            cam.transform.SetPositionAndRotation(savedPos, savedRot);
        }

        static void CaptureRobertSignBack(Camera cam, string folder, string preview, string label)
        {
            CaptureSignBack(cam, folder, preview, label, "15-robert-sign-back", "ROBERT");
        }

        static void CaptureSignBack(Camera cam, string folder, string preview, string label, string name, string signName)
        {
            var sign = GameObject.Find(signName);
            if (sign == null)
                return;

            Transform plate = sign.transform.Find("Name Plate Back")
                ?? sign.transform.Find("Board Back")
                ?? sign.transform.Find("BROOKS Plaque Back")
                ?? sign.transform.Find("Name Plate")
                ?? sign.transform.Find("Board");
            Vector3 look = plate != null ? plate.position : sign.transform.position + Vector3.up * 0.070f;
            Vector3 facing = SignVisibleDir(plate, -sign.transform.forward);
            bool streetSign = signName == "HARVEY Sign" || signName == "BROOKS Entrance" || signName == "MAGUIRE Sign";
            Vector3 side = plate != null ? plate.right : sign.transform.right;
            side.y = 0f;
            if (side.sqrMagnitude < 0.0001f)
                side = Vector3.right;
            side.Normalize();
            Vector3 camPos = FindClearBackCamera(look, facing, side, plate, GameObject.Find("Village"), streetSign);
            float fov = signName == "MAGUIRE Sign" || signName == "HARVEY Sign" || signName == "BROOKS Entrance" ? 42f : 46f;
            File.AppendAllText("Logs/village-cameras.txt",
                label + "-" + name + " cam=" + camPos.ToString("F3") + " look=" + look.ToString("F3") + "\n");
            CaptureVillage(cam, folder, preview, label, name, camPos, look, fov);

            if (signName != "ROBERT")
                return;

            Transform front = sign.transform.Find("Name Plate") ?? sign.transform.Find("Board");
            if (front == null)
                return;

            front.gameObject.SetActive(false);
            CaptureVillage(cam, folder, preview, label, "15c-robert-back-plate-only", camPos, look, 30f);
            front.gameObject.SetActive(true);
        }

        static void CaptureDeniseYardSignFront(Camera cam, string folder, string preview, string label)
        {
            var board = GameObject.Find("Live Laugh Love Sign");
            if (board == null)
                return;

            Transform plate = board.transform;
            Vector3 look = plate.position;
            Vector3 facing = SignVisibleDir(plate, -plate.forward);
            Vector3 side = plate.right;
            side.y = 0f;
            if (side.sqrMagnitude < 0.0001f)
                side = Vector3.right;
            side.Normalize();
            Vector3 camPos = FindClearBackCamera(look, facing, side, plate, GameObject.Find("Village"), true);
            File.AppendAllText("Logs/village-cameras.txt",
                label + "-20a-denise-yard-sign cam=" + camPos.ToString("F3") + " look=" + look.ToString("F3") + "\n");
            CaptureVillage(cam, folder, preview, label, "20a-denise-yard-sign", camPos, look, 36f);
        }

        static void CaptureDeniseYardSignBack(Camera cam, string folder, string preview, string label)
        {
            var back = GameObject.Find("Live Laugh Love Sign Back") ?? GameObject.Find("Live Laugh Love Sign");
            var house = GameObject.Find("Denise Brooks Residence");
            if (back == null)
                return;

            Vector3 look = back.transform.position;
            Vector3 facing;
            if (house != null)
            {
                facing = house.transform.position - look;
                facing.y = 0f;
            }
            else
            {
                facing = back.transform.forward;
                facing.y = 0f;
            }

            if (facing.sqrMagnitude < 0.0001f)
                facing = Vector3.forward;
            facing.Normalize();
            Transform plate = back.transform;
            look = plate.position;
            facing = SignVisibleDir(plate, facing);
            Vector3 side = plate.right;
            side.y = 0f;
            if (side.sqrMagnitude < 0.0001f)
                side = Vector3.right;
            side.Normalize();
            Vector3 camPos = FindClearBackCamera(look, facing, side, plate, GameObject.Find("Village"), false);
            File.AppendAllText("Logs/village-cameras.txt",
                label + "-20-denise-yard-sign-back cam=" + camPos.ToString("F3") + " look=" + look.ToString("F3") + "\n");
            CaptureVillage(cam, folder, preview, label, "20-denise-yard-sign-back", camPos, look, 36f);
        }

        static Vector3 SignVisibleDir(Transform plate, Vector3 fallback)
        {
            Vector3 facing = fallback;
            if (plate != null)
            {
                facing = -plate.forward;
                facing.y = 0f;
            }

            if (facing.sqrMagnitude < 0.0001f)
                facing = fallback;
            facing.y = 0f;
            if (facing.sqrMagnitude < 0.0001f)
                facing = Vector3.back;
            return facing.normalized;
        }

        static float HomeFrontExtent(GameObject home, Vector3 outward)
        {
            var renderers = home.GetComponentsInChildren<Renderer>();
            if (renderers == null || renderers.Length == 0)
                return 0.32f;

            Bounds bounds = new Bounds(home.transform.position, Vector3.zero);
            bool any = false;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null || renderers[i].name.Contains("Contact"))
                    continue;
                Vector3 delta = renderers[i].bounds.center - home.transform.position;
                delta.y = 0f;
                if (delta.magnitude > 0.72f)
                    continue;
                if (!any)
                {
                    bounds = renderers[i].bounds;
                    any = true;
                }
                else
                    bounds.Encapsulate(renderers[i].bounds);
            }

            if (!any)
                return 0.32f;

            float extent = 0f;
            Vector3 c = bounds.center;
            Vector3 e = bounds.extents;
            for (int x = -1; x <= 1; x += 2)
            for (int y = -1; y <= 1; y += 2)
            for (int z = -1; z <= 1; z += 2)
            {
                Vector3 corner = c + new Vector3(e.x * x, e.y * y, e.z * z);
                extent = Mathf.Max(extent, Vector3.Dot(corner - home.transform.position, outward));
            }

            return extent;
        }

        static void CaptureSharonLanai(Camera cam, string folder, string preview, string label)
        {
            var home = GameObject.Find("Sharon Hawaiian Residence");
            if (home == null)
                return;

            Vector3 outward = -home.transform.forward;
            outward.y = 0f;
            if (outward.sqrMagnitude < 0.0001f)
                outward = Vector3.back;
            outward.Normalize();
            Vector3 look = home.transform.position + Vector3.up * 0.070f + outward * 0.02f;
            Vector3 camPos = home.transform.position + outward * 0.46f + home.transform.right * 0.12f;
            camPos.y = WalkEyeY(camPos, GameObject.Find("Village"));
            camPos = ClearWalkCamera(camPos, look, outward, home.transform.right, GameObject.Find("Village"));
            CaptureVillage(cam, folder, preview, label, "21-sharon-lanai", camPos, look, 46f);
        }

        static void CaptureStreetHome(Camera cam, string folder, string preview, string label, string name, string homeName, float side, float up, float fov)
        {
            var home = GameObject.Find(homeName);
            Vector3 look = home != null ? home.transform.position + Vector3.up * 0.06f : new Vector3(0f, 1.10f, 0f);
            Vector3 outward = home != null ? home.transform.position : Vector3.back;
            outward.y = 0f;
            if (outward.sqrMagnitude < 0.0001f)
                outward = Vector3.back;
            outward.Normalize();
            Vector3 right = Vector3.Cross(Vector3.up, outward).normalized;
            Vector3 camPos = outward * 0.54f + right * side + Vector3.up * (look.y + up);
            if (home != null)
                look = home.transform.position + Vector3.up * 0.07f;
            CaptureVillage(cam, folder, preview, label, name, camPos, look, fov);
        }

        static void CaptureHomeFront(Camera cam, string folder, string preview, string label, string name, string homeName, float back, float up, float fov, float side = 0.04f)
        {
            var home = GameObject.Find(homeName);
            var square = GameObject.Find("Village Square");
            var village = GameObject.Find("Village");
            Vector3 look = home != null ? home.transform.position + Vector3.up * 0.12f : new Vector3(0f, 1.16f, 0f);
            Vector3 front = home != null ? -home.transform.forward : Vector3.back;
            if (home != null && square != null)
            {
                front = square.transform.position - home.transform.position;
                front.y = 0f;
            }

            front.y = 0f;
            if (front.sqrMagnitude < 0.0001f)
                front = Vector3.back;
            front.Normalize();
            Vector3 right = Vector3.Cross(Vector3.up, front).normalized;

            string signName = HomeSignName(homeName);
            var sign = string.IsNullOrEmpty(signName) ? null : GameObject.Find(signName);
            if (home != null)
            {
                look = home.transform.position + Vector3.up * 0.085f + front * 0.02f;
                if (sign != null)
                    look = Vector3.Lerp(sign.transform.position + Vector3.up * 0.072f, home.transform.position + Vector3.up * 0.090f, 0.42f);
            }

            Vector3 camPos;
            if (home != null && square != null)
            {
                Vector3 radial = (sign != null ? sign.transform.position : home.transform.position) - square.transform.position;
                radial.y = 0f;
                if (radial.sqrMagnitude < 0.0001f)
                    radial = -front;
                float signR = radial.magnitude;
                radial.Normalize();
                float scale = village != null ? Mathf.Max(0.01f, village.transform.lossyScale.x) : 1f;
                float walkR = (VillageNeighborhoodBuild.StreetRadius - VillageNeighborhoodBuild.StreetWidth * 0.12f) * scale;
                float camR = signR - 0.32f;
                if (signR > walkR + 0.16f)
                    camR = walkR;
                camR = Mathf.Clamp(camR, 0.36f, Mathf.Max(0.36f, signR - 0.24f));
                camPos = square.transform.position + radial * camR;
            }
            else
            {
                float standOff = Mathf.Max(back, 0.48f);
                camPos = (home != null ? home.transform.position : look) + front * standOff + right * side;
            }

            camPos.y = WalkEyeY(camPos, village);
            Transform plate = null;
            if (sign != null)
            {
                plate = sign.transform.Find("Name Plate") ?? sign.transform.Find("Board") ?? sign.transform;
                look = plate.position;
            }
            else if (home != null)
                look = home.transform.position + Vector3.up * 0.10f;

            float shotFov = 50f;
            if (homeName == "Karen and Mike Ranch")
            {
                var maguire = GameObject.Find("MAGUIRE Sign");
                if (maguire != null)
                {
                    Transform maguirePlate = maguire.transform.Find("Board") ?? maguire.transform;
                    look = Vector3.Lerp(look, maguirePlate.position, 0.42f);
                    Vector3 away = camPos - look;
                    away.y = 0f;
                    if (away.sqrMagnitude > 0.0001f)
                        camPos += away.normalized * 0.08f;
                    shotFov = 56f;
                }
            }

            if (plate != null)
            {
                camPos = KeepFrontalSignCamera(camPos, plate, village);
                if (CameraBlocked(camPos) || !PlateClearFrom(camPos, plate))
                    camPos = SlideUntilPlateClear(camPos, plate, village, true);
            }
            else if (home != null)
                camPos = ClearWalkCamera(camPos, look, front, right, village);
            File.AppendAllText("Logs/village-cameras.txt",
                label + "-" + name + " cam=" + camPos.ToString("F3") + " look=" + look.ToString("F3") + "\n");
            CaptureVillage(cam, folder, preview, label, name, camPos, look, shotFov);
        }

        static float WalkEyeY(Vector3 worldPos, GameObject village)
        {
            if (village == null)
                village = GameObject.Find("Village");
            if (village == null)
                return worldPos.y + 0.176f;

            Vector3 local = village.transform.InverseTransformPoint(worldPos);
            local.y = VillageMeshKit.SnowHeight(local.x, local.z);
            return village.transform.TransformPoint(local).y + 0.176f;
        }

        static Vector3 KeepFrontalSignCamera(Vector3 camPos, Transform plate, GameObject village)
        {
            if (plate == null)
                return camPos;

            var square = GameObject.Find("Village Square");
            Vector3 start = camPos;
            for (int i = 0; i < 7; i++)
            {
                camPos.y = WalkEyeY(camPos, village);
                Vector3 toPlate = plate.position - camPos;
                toPlate.y = 0f;
                Vector3 face = plate.forward;
                face.y = 0f;
                bool frontal = toPlate.sqrMagnitude > 0.0001f && face.sqrMagnitude > 0.0001f
                    && Vector3.Dot(toPlate.normalized, face.normalized) > 0.82f;
                if (frontal && !CameraBlocked(camPos) && PlateClearFrom(camPos, plate))
                    return camPos;

                if (square == null)
                    break;

                Vector3 flat = start - square.transform.position;
                flat.y = 0f;
                if (flat.sqrMagnitude < 0.0001f)
                    break;
                float radius = flat.magnitude;
                float sideSign = i % 2 == 0 ? 1f : -1f;
                float step = 0.022f + 0.010f * (i / 2);
                float angle = Mathf.Atan2(flat.x, flat.z) + sideSign * step / Mathf.Max(0.2f, radius);
                camPos = square.transform.position + new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * radius;
                start = camPos;
            }

            camPos.y = WalkEyeY(camPos, village);
            return camPos;
        }

        static Vector3 SlideUntilPlateClear(Vector3 camPos, Transform plate, GameObject village, bool stayOnStreet = true)
        {
            if (plate == null)
                return camPos;

            var square = GameObject.Find("Village Square");
            Vector3 look = plate.position;
            Vector3 start = camPos;
            float slideR = 0.46f;
            if (square != null)
            {
                Vector3 startFlat = start - square.transform.position;
                startFlat.y = 0f;
                if (startFlat.magnitude > 0.05f)
                    slideR = startFlat.magnitude;
            }

            for (int i = 0; i < 12; i++)
            {
                camPos.y = WalkEyeY(camPos, village);
                if (!CameraBlocked(camPos) && PlateClearFrom(camPos, plate))
                    return camPos;

                float sideSign = i % 2 == 0 ? 1f : -1f;
                float step = 0.034f + 0.014f * (i / 2);
                if (stayOnStreet && square != null)
                {
                    Vector3 flat = start - square.transform.position;
                    flat.y = 0f;
                    if (flat.sqrMagnitude < 0.0001f)
                        flat = Vector3.back;
                    float angle = Mathf.Atan2(flat.x, flat.z) + sideSign * step / Mathf.Max(0.2f, slideR);
                    camPos = square.transform.position + new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * slideR;
                }
                else
                {
                    Vector3 side = plate.right;
                    side.y = 0f;
                    if (side.sqrMagnitude < 0.0001f)
                        side = Vector3.right;
                    side.Normalize();
                    camPos = start + side * sideSign * step;
                }
            }

            camPos = start;
            camPos.y = WalkEyeY(camPos, village);
            return camPos;
        }

        static bool PlateClearFrom(Vector3 camPos, Transform plate)
        {
            Vector3 right = plate.right;
            Vector3 up = plate.up;
            float halfW = Mathf.Max(0.018f, Mathf.Abs(plate.lossyScale.x) * 0.42f);
            float halfH = Mathf.Max(0.006f, Mathf.Abs(plate.lossyScale.y) * 0.36f);
            Vector3[] samples =
            {
                plate.position,
                plate.position + right * halfW,
                plate.position - right * halfW,
                plate.position + up * halfH,
                plate.position - up * halfH
            };

            for (int i = 0; i < samples.Length; i++)
            {
                if (ViewBlocked(camPos, samples[i]))
                    return false;
            }

            return true;
        }

        static Vector3 FindClearBackCamera(Vector3 look, Vector3 facing, Vector3 side, Transform plate, GameObject village, bool streetSign)
        {
            facing.y = 0f;
            side.y = 0f;
            if (facing.sqrMagnitude < 0.0001f)
                facing = Vector3.back;
            if (side.sqrMagnitude < 0.0001f)
                side = Vector3.right;
            facing.Normalize();
            side.Normalize();

            float[] dists = streetSign
                ? new[] { 0.28f, 0.34f, 0.22f, 0.40f, 0.48f, 0.56f, 0.64f }
                : new[] { 0.30f, 0.36f, 0.24f, 0.42f, 0.50f, 0.58f, 0.66f };
            float[] sides = { 0.00f, 0.10f, -0.10f, 0.18f, -0.18f, 0.26f, -0.26f, 0.34f, -0.34f, 0.42f, -0.42f, 0.52f, -0.52f, 0.62f, -0.62f };
            float[] lifts = { 0.02f, 0.08f, 0.14f, 0.20f };
            Vector3 best = look + facing * dists[0];
            best.y = WalkEyeY(best, village) + 0.02f;
            int bestScore = 999;
            Vector3 bestOpen = best;
            int bestOpenScore = 999;
            for (int di = 0; di < dists.Length; di++)
            {
                for (int si = 0; si < sides.Length; si++)
                {
                    for (int li = 0; li < lifts.Length; li++)
                    {
                        Vector3 candidate = look + facing * dists[di] + side * sides[si];
                        candidate.y = WalkEyeY(candidate, village) + lifts[li];
                        bool inside = CameraBlocked(candidate) || CameraNearLamp(candidate) || CameraNoseBlocked(candidate, look, plate);
                        bool plateClear = plate == null || PlateClearFrom(candidate, plate);
                        bool viewClear = plateClear || !ViewBlocked(candidate, look);
                        int score = 0;
                        if (inside)
                            score += 12;
                        if (!plateClear)
                            score += 5;
                        else if (!viewClear)
                            score += 3;
                        score += di + li;
                        if (score < bestScore)
                        {
                            bestScore = score;
                            best = candidate;
                        }

                        if (!inside && score < bestOpenScore)
                        {
                            bestOpenScore = score;
                            bestOpen = candidate;
                        }

                        if (!inside && plateClear)
                            return candidate;
                    }
                }
            }

            return bestOpenScore < 999 ? bestOpen : best;
        }

        static Vector3 FindClearPatioCamera(Vector3 look, Transform house, GameObject village)
        {
            Vector3 forward = house != null ? house.forward : Vector3.back;
            Vector3 right = house != null ? house.right : Vector3.right;
            forward.y = 0f;
            right.y = 0f;
            if (forward.sqrMagnitude < 0.0001f)
                forward = Vector3.back;
            if (right.sqrMagnitude < 0.0001f)
                right = Vector3.right;
            forward.Normalize();
            right.Normalize();

            float[] dists = { 0.62f, 0.72f, 0.52f, 0.84f, 0.94f };
            float[] sides = { 0.16f, -0.16f, 0.28f, -0.28f, 0.00f, 0.40f, -0.40f };
            Vector3 best = look + forward * 0.72f;
            best.y = WalkEyeY(best, village) + 0.04f;
            int bestScore = 999;
            for (int di = 0; di < dists.Length; di++)
            {
                for (int si = 0; si < sides.Length; si++)
                {
                    Vector3 candidate = look + forward * dists[di] + right * sides[si];
                    candidate.y = WalkEyeY(candidate, village) + 0.06f;
                    int score = 0;
                    if (CameraBlocked(candidate))
                        score += 8;
                    if (ViewBlocked(candidate, look))
                        score += 4;
                    score += di;
                    if (score < bestScore)
                    {
                        bestScore = score;
                        best = candidate;
                    }

                    if (score == di)
                        return candidate;
                }
            }

            return best;
        }

        static Vector3 ClearBackSignCamera(Vector3 camPos, Vector3 look, Vector3 facing, Vector3 side, GameObject village)
        {
            facing.y = 0f;
            side.y = 0f;
            if (facing.sqrMagnitude < 0.0001f)
                facing = Vector3.back;
            if (side.sqrMagnitude < 0.0001f)
                side = Vector3.right;
            facing.Normalize();
            side.Normalize();

            Vector3 start = camPos;
            for (int i = 0; i < 10; i++)
            {
                camPos.y = WalkEyeY(camPos, village);
                if (!CameraBlocked(camPos) && !ViewBlocked(camPos, look))
                    return camPos;

                float sideSign = i % 2 == 0 ? 1f : -1f;
                float step = 0.040f + 0.018f * (i / 2);
                camPos = start + side * sideSign * step + facing * 0.012f * (i / 2);
            }

            camPos = start;
            camPos.y = WalkEyeY(camPos, village);
            return camPos;
        }

        static Vector3 StandBackForSign(Vector3 camPos, Vector3 look, Vector3 towardStreet, GameObject village)
        {
            towardStreet.y = 0f;
            if (towardStreet.sqrMagnitude < 0.0001f)
                towardStreet = Vector3.back;
            towardStreet.Normalize();

            var square = GameObject.Find("Village Square");
            float scale = village != null ? Mathf.Max(0.01f, village.transform.lossyScale.x) : 1.18f;
            float minR = (VillageNeighborhoodBuild.StreetRadius - VillageNeighborhoodBuild.StreetWidth * 0.5f) * scale;

            for (int i = 0; i < 6; i++)
            {
                camPos.y = WalkEyeY(camPos, village);
                Vector3 flat = look - camPos;
                flat.y = 0f;
                if (flat.magnitude >= 0.20f && !CameraBlocked(camPos) && !ViewBlocked(camPos, look))
                    return camPos;

                Vector3 next = camPos + towardStreet * 0.028f;
                if (square != null)
                {
                    Vector3 fromSquare = next - square.transform.position;
                    fromSquare.y = 0f;
                    if (fromSquare.magnitude < minR)
                        break;
                }

                camPos = next;
            }

            camPos.y = WalkEyeY(camPos, village);
            return camPos;
        }

        static Vector3 ClearWalkCamera(Vector3 camPos, Vector3 look, Vector3 facing, Vector3 side, GameObject village)
        {
            facing.y = 0f;
            side.y = 0f;
            if (facing.sqrMagnitude < 0.0001f)
                facing = Vector3.back;
            if (side.sqrMagnitude < 0.0001f)
                side = Vector3.right;
            facing.Normalize();
            side.Normalize();

            var square = GameObject.Find("Village Square");
            float scale = village != null ? Mathf.Max(0.01f, village.transform.lossyScale.x) : 1.18f;
            float streetR = (VillageNeighborhoodBuild.StreetRadius - VillageNeighborhoodBuild.StreetWidth * 0.28f) * scale;
            Vector3 start = camPos;

            for (int i = 0; i < 10; i++)
            {
                camPos.y = WalkEyeY(camPos, village);
                if (!CameraBlocked(camPos) && !ViewBlocked(camPos, look))
                    return camPos;

                float sideSign = i % 2 == 0 ? 1f : -1f;
                float step = 0.045f + 0.02f * (i / 2);
                if (square != null)
                {
                    Vector3 flat = start - square.transform.position;
                    flat.y = 0f;
                    if (flat.sqrMagnitude < 0.0001f)
                        flat = -facing;
                    float angle = Mathf.Atan2(flat.x, flat.z) + sideSign * step / Mathf.Max(0.2f, streetR);
                    camPos = square.transform.position + new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * streetR;
                }
                else
                    camPos = start + side * sideSign * step;
            }

            camPos = start;
            camPos.y = WalkEyeY(camPos, village);
            return camPos;
        }

        static string HomeSignName(string homeName)
        {
            if (homeName == "David and Dori Retreat") return "DAVE & DORI";
            if (homeName == "Robert Residence") return "ROBERT";
            if (homeName == "Sharon Hawaiian Residence") return "SHARON";
            if (homeName == "Alan Harvey Residence") return "ALAN HARVEY";
            if (homeName == "John Harvey Residence") return "JOHN HARVEY";
            if (homeName == "Karen and Mike Ranch") return "KAREN & MIKE";
            if (homeName == "Denise Brooks Residence") return "DENISE";
            return null;
        }

        static float StreetStandOff(GameObject home, Vector3 outward)
        {
            var square = GameObject.Find("Village Square");
            var village = GameObject.Find("Village");
            float scale = village != null ? village.transform.lossyScale.x : 1.18f;
            float street = (VillageNeighborhoodBuild.StreetRadius - 0.02f) * scale;
            if (square == null)
                return 0.40f;

            Vector3 toSquare = square.transform.position - home.transform.position;
            toSquare.y = 0f;
            float homeRadius = toSquare.magnitude;
            return Mathf.Clamp(homeRadius - street, 0.34f, 0.52f);
        }

        static Vector3 ClearCamera(Vector3 camPos, Vector3 look, Vector3 facing, Vector3 side)
        {
            facing.y = 0f;
            side.y = 0f;
            if (facing.sqrMagnitude < 0.0001f)
                facing = Vector3.back;
            if (side.sqrMagnitude < 0.0001f)
                side = Vector3.right;
            facing.Normalize();
            side.Normalize();

            for (int i = 0; i < 6; i++)
            {
                if (!CameraBlocked(camPos))
                    return camPos;
                camPos += facing * 0.04f + side * (i % 2 == 0 ? 0.05f : -0.05f) + Vector3.up * 0.02f;
            }

            return camPos;
        }

        static Vector3 ClearSignCamera(Vector3 camPos, Vector3 look, Vector3 facing, Vector3 side)
        {
            facing.y = 0f;
            side.y = 0f;
            if (facing.sqrMagnitude < 0.0001f)
                facing = Vector3.back;
            if (side.sqrMagnitude < 0.0001f)
                side = Vector3.right;
            facing.Normalize();
            side.Normalize();

            for (int i = 0; i < 10; i++)
            {
                if (!CameraBlocked(camPos) && !ViewBlocked(camPos, look))
                    return camPos;
                float sideSign = i % 2 == 0 ? 1f : -1f;
                camPos += facing * 0.035f + side * sideSign * 0.045f + Vector3.up * 0.018f;
            }

            return camPos;
        }

        static void BeginCaptureSightColliders()
        {
            EndCaptureSightColliders();
            foreach (var renderer in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (renderer == null || !renderer.enabled)
                    continue;
                if (IgnoreCaptureOccluder(renderer))
                    continue;
                if (renderer.GetComponent<Collider>() != null)
                    continue;

                var filter = renderer.GetComponent<MeshFilter>();
                if (filter == null || filter.sharedMesh == null || !filter.sharedMesh.isReadable)
                    continue;

                var collider = renderer.gameObject.AddComponent<MeshCollider>();
                collider.sharedMesh = filter.sharedMesh;
                CaptureSightColliders.Add(collider);
            }

            Physics.SyncTransforms();
        }

        static void EndCaptureSightColliders()
        {
            for (int i = 0; i < CaptureSightColliders.Count; i++)
            {
                if (CaptureSightColliders[i] != null)
                    Object.DestroyImmediate(CaptureSightColliders[i]);
            }

            CaptureSightColliders.Clear();
        }

        static bool ViewBlocked(Vector3 camPos, Vector3 look)
        {
            Vector3 delta = look - camPos;
            float dist = delta.magnitude;
            if (dist < 0.04f)
                return false;

            Vector3 dir = delta / dist;
            if (CaptureSightColliders.Count > 0)
            {
                var hits = Physics.RaycastAll(camPos, dir, dist - 0.012f, ~0, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < hits.Length; i++)
                {
                    Transform t = hits[i].transform;
                    if (t == null)
                        continue;
                    var renderer = t.GetComponent<Renderer>();
                    if (renderer != null && IgnoreCaptureOccluder(renderer))
                        continue;
                    if (hits[i].distance > 0.02f)
                        return true;
                }
            }

            foreach (var renderer in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (renderer == null || !renderer.enabled)
                    continue;
                if (IgnoreCaptureOccluder(renderer))
                    continue;
                if (renderer.GetComponent<Collider>() != null)
                    continue;

                Bounds bounds = renderer.bounds;
                if (!bounds.IntersectRay(new Ray(camPos, dir), out float hitDist))
                    continue;
                if (hitDist > 0.02f && hitDist < dist - 0.012f)
                    return true;
            }

            return false;
        }

        static bool CameraNoseBlocked(Vector3 camPos, Vector3 look, Transform plate)
        {
            Vector3 delta = look - camPos;
            float dist = delta.magnitude;
            if (dist < 0.16f)
                return true;

            Vector3 dir = delta / dist;
            return ViewBlocked(camPos, camPos + dir * 0.08f);
        }

        static bool CameraNearLamp(Vector3 camPos)
        {
            foreach (var renderer in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (renderer == null || !renderer.enabled || !IsCaptureLamp(renderer))
                    continue;

                Bounds bounds = renderer.bounds;
                bounds.Expand(0.08f);
                if (bounds.Contains(camPos))
                    return true;
            }

            return false;
        }

        static bool CameraBlocked(Vector3 camPos)
        {
            var overlaps = Physics.OverlapSphere(camPos, 0.022f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < overlaps.Length; i++)
            {
                if (overlaps[i] == null)
                    continue;
                var renderer = overlaps[i].GetComponent<Renderer>();
                if (renderer != null && IgnoreCaptureOccluder(renderer))
                    continue;
                if (renderer == null && IgnoreCaptureOccluderName(overlaps[i].transform))
                    continue;
                return true;
            }

            foreach (var renderer in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (renderer == null || !renderer.enabled)
                    continue;
                if (IgnoreCaptureOccluder(renderer))
                    continue;

                Bounds bounds = renderer.bounds;
                if (IsCaptureFoliage(renderer))
                {
                    bounds.Expand(0.03f);
                    if (bounds.Contains(camPos))
                        return true;
                    continue;
                }

                if (IsCaptureLamp(renderer))
                {
                    bounds.Expand(0.05f);
                    if (bounds.Contains(camPos))
                        return true;
                    continue;
                }

                if (renderer.GetComponent<Collider>() != null)
                    bounds.Expand(-0.04f);
                else
                    bounds.Expand(0.012f);

                if (bounds.size.x > 0.02f && bounds.size.y > 0.02f && bounds.size.z > 0.02f && bounds.Contains(camPos))
                    return true;
            }

            return false;
        }

        static bool IsCaptureFoliage(Renderer renderer)
        {
            Transform t = renderer.transform;
            while (t != null)
            {
                string n = t.name;
                if (n.StartsWith("Evergreen") || n.Contains("Palm") || n.Contains("Shrub")
                    || n.Contains("Hedge") || n.Contains("Foliage") || n.Contains("Tropical"))
                    return true;
                t = t.parent;
            }

            return false;
        }

        static bool IgnoreCaptureOccluderName(Transform t)
        {
            while (t != null)
            {
                string n = t.name;
                if (n.Contains("Contact") || n.Contains("SnowTerrain") || n.Contains("Glass")
                    || n.Contains("Globe") || n.Contains("Base") || n.Contains("PackedSnow")
                    || n.Contains("Neighborhood Loop") || n.Contains("Park Ring") || n.Contains("Park Path")
                    || IsIgnoredRoadSurface(n)
                    || n.Contains("Snow Terrain") || n.Contains("Sign") || n.Contains("Name Plate")
                    || n.Contains("Board") || n.Contains("Plaque"))
                    return true;
                t = t.parent;
            }

            return false;
        }

        static bool IgnoreCaptureOccluder(Renderer renderer)
        {
            Transform t = renderer.transform;
            while (t != null)
            {
                string n = t.name;
                if (n.Contains("Contact") || n.Contains("SnowTerrain") || n.Contains("Glass")
                    || n.Contains("Globe") || n.Contains("Base") || n.Contains("PackedSnow")
                    || n.Contains("Neighborhood Loop") || n.Contains("Park Ring") || n.Contains("Park Path")
                    || IsIgnoredRoadSurface(n)
                    || n.Contains("Snow Terrain") || n.Contains("Sign") || n.Contains("Name Plate")
                    || n.Contains("Board") || n.Contains("Plaque")
                    || n == "DAVE & DORI" || n == "ROBERT" || n == "SHARON" || n == "ALAN HARVEY"
                    || n == "JOHN HARVEY" || n == "KAREN & MIKE" || n == "DENISE")
                    return true;
                t = t.parent;
            }

            return false;
        }

        static bool IsIgnoredRoadSurface(string name)
        {
            if (string.IsNullOrEmpty(name) || name.Contains("Lamp"))
                return false;
            return name.Contains("Street") || name.Contains("Road") || name.Contains("Curb");
        }

        static bool IsCaptureLamp(Renderer renderer)
        {
            Transform t = renderer.transform;
            while (t != null)
            {
                if (t.name.Contains("Lamp"))
                    return true;
                t = t.parent;
            }

            return false;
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

        static Vector3 WalkStreetCam(Vector3 xz)
        {
            var village = GameObject.Find("Village");
            xz.y = WalkEyeY(xz, village);
            return xz;
        }

        static void CaptureVillage(Camera cam, string folder, string preview, string label, string name, Vector3 pos, Vector3 look, float fov)
        {
            string path = folder + "/" + name + ".png";
            Capture(cam, path, pos, look, fov);
            File.Copy(path, preview + "/" + label + "-" + name + ".png", true);
        }

        static void WarmupCapture(Camera cam)
        {
            var rt = new RenderTexture(64, 64, 16, RenderTextureFormat.ARGB32);
            var prev = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            cam.Render();
            cam.targetTexture = prev;
            rt.Release();
            Object.DestroyImmediate(rt);
        }

        static void Capture(Camera cam, string path, Vector3 pos, Vector3 look, float fov)
        {
            cam.fieldOfView = fov;
            cam.transform.SetPositionAndRotation(pos, Quaternion.LookRotation((look - pos).normalized, Vector3.up));
            cam.transform.LookAt(look);

            const int width = 1600;
            const int height = 900;
            var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            var prev = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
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
