using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Environmental correctness and visual polish after the neighborhood exists.
    /// Keeps the established village layout while seating props, signs, shadows,
    /// materials, lighting, and vegetation.
    /// </summary>
    public static class VillageEnvironmentPass
    {
        const string ReportPath = "Logs/village-environment.txt";
        static Renderer[] SignSightRenderers;
        static readonly System.Collections.Generic.List<MeshCollider> AddedSightColliders = new System.Collections.Generic.List<MeshCollider>();
        static string LastTreeClear = "";

        public static void Apply()
        {
            BeginSignSightColliders();
            try
            {
                ApplyPass();
            }
            finally
            {
                EndSignSightColliders();
            }
        }

        static void ApplyPass()
        {
            RelocateLeftoverDressing();
            ReseatLoopAndSnow();
            SeatHomeSignsInYards();
            SeatMaguireSign();
            SeatDeniseYardSign();
            SeatYardProps();
            SeatPalmsBesideHomes();
            SeparateCrowdedProps();
            KeepLoopDressingOnStreet();
            ClearWalkCorridors();
            ClearSignSightlines();
            ClearHomeFrontCorridors();
            EnsureReadableSigns();
            RefreshSceneShrubs();
            NormalizeShrubsAndHedges();
            VaryVegetation();
            DensifyShrubs();
            NormalizeShrubsAndHedges();
            ClearPatioTrees();
            SeatPalmsBesideHomes();
            ClearHomeFrontCorridors();
            ClearWalkCorridors();
            ClearSignSightlines();
            ClearPatioShrubs();
            SeparateSignsFromClutter();
            KeepLoopDressingOnStreet();
            PlaceParkCane("Park Cane S", 0.00f, -0.43f);
            PlaceParkCane("Park Cane N", 0.00f, 0.43f);
            PlaceParkCane("Park Cane W", -0.43f, 0.00f);
            PlaceParkCane("Park Cane E", 0.43f, 0.00f);
            SeatDeniseYardSign();
            ClearFrontSightlines();
            PlaceLampBesideHome("Maguire Path Lamp", "Karen and Mike Ranch", -0.56f, 0.10f);
            PlaceContactShadows();
            PolishPackedSnow();
            SoftenWindowGlow();
            LightMaguirePorch();
            LightSharonLanai();
            ScaleHomeLightRanges();
            SoftenWindowGlow();
            PolishLighting();
            OrientDeniseYardSign();
            UnblockSignsFromStreet();
            PlantSignsOnCurbSightline();
            SweepBlockedSignProps();
            ClearSignForeground();
            ClearTreeOffSign("DENISE");
            ClearLampsFromSignViews();
            OpenSignViews();
            SeatBlockedSignsOnOpenCurb();
            ClearLampsFromSignViews();
            PullHomeSignsClearOfEaves();
            ClearLampsFromSignViews();
            PullSignsClearOfPorches();
            ClearLampsFromSignViews();
            NudgeAway("Snowman John", "JOHN HARVEY", 0.34f);
            NudgeAway("Snowman Alan", "ALAN HARVEY", 0.30f);
            NudgeAway("Snowman David", "DAVE & DORI", 0.30f);
            ClearTreeOffSign("DAVE & DORI");
            ClearTreeOffSign("SHARON");
            ClearTreeOffSign("JOHN HARVEY");
            ClearTreeOffSign("MAGUIRE Sign");
            PullSignsClearOfPorches();
            SeatHomeSignsOnOpenWalk();
            SweepBlockedSignProps();
            ClearTreeOffSign("ALAN HARVEY");
            ClearTreeOffSign("DAVE & DORI");
            ClearTreeOffSign("SHARON");
            ClearLampsFromSignViews();
            SeatHomeSignsOnOpenWalk();
            SweepBlockedSignProps();
            NudgeAway("Harvey Path Lamp", "ALAN HARVEY", 0.36f);
            ClearLampsFromSignViews();
            PullHomeSignsInFrontOfPorches();
            ClearLampsFromSignViews();
            ClearDeniseYardSign();
            NudgeAway("Snowman Denise", "Live Laugh Love Sign", 0.40f);
            ClearTreeOffSign("Live Laugh Love Sign");
            ClearTreeOffSign("Live Laugh Love Sign Back");
            RestoreMaguireStreetSign();
            OpenSignBackViews();
            ClearTreeOffSign("DAVE & DORI");
            ClearTreeOffSign("SHARON");
            ClearTreeOffSign("ALAN HARVEY");
            ClearTreeOffSign("DENISE");
            SeatHomeSignsOnOpenWalk();
            OpenSignBackViews();
            SeparateStackedTrees();
            VillageNeighborhoodBuild.RestoreAndContainTrees();
            SeparateStackedTrees();
            ClearTreeOffSign("DAVE & DORI");
            ClearTreeOffSign("ROBERT");
            ClearTreeOffSign("SHARON");
            ClearTreeOffSign("ALAN HARVEY");
            ClearTreeOffSign("JOHN HARVEY");
            ClearTreeOffSign("KAREN & MIKE");
            ClearTreeOffSign("DENISE");
            ClearTreeOffSign("HARVEY Sign");
            ClearTreeOffSign("BROOKS Entrance");
            ClearTreeOffSign("MAGUIRE Sign");
            SeatHomeSignsOnOpenWalk();
            UnblockSharonStreetSign();
            RestoreMaguireStreetSign();
            OpenSignBackViews();
            RestoreMaguireStreetSign();
            UnblockSharonStreetSign();
            ClearDeniseYardSign();
            NudgeAway("Snowman Denise", "Live Laugh Love Sign", 0.58f);
            ClearTreeOffSign("Live Laugh Love Sign");
            ClearTreeOffSign("Live Laugh Love Sign Back");
            PullHomeSignsStreetwardForBacks();
            ClearLampsFromSignViews();
            UnblockSharonStreetSign();
            NudgeAway("Snowman Denise", "Live Laugh Love Sign", 0.58f);
            ContainVillageLamps();
            ClearLampsFromSignViews();
            ContainVillageLamps();
            RestoreSquareLamps();
            ReseatHomeSignOnLot("DENISE", -0.16f);
            ReseatHomeSignOnLot("SHARON", 0.18f);
            ClearSnowmanOffYardSign();
            ClearLampsFromSignViews();
            SlideLampOutOfSignViews("Road Lamp Brooks", GameObject.Find("Village"), GameObject.Find("Village Square"), true);
            SlideLampOutOfSignViews("Square Lamp SW", GameObject.Find("Village"), GameObject.Find("Village Square"), false);
            SlideLampOutOfSignViews("Square Lamp SE", GameObject.Find("Village"), GameObject.Find("Village Square"), false);
            ContainVillageLamps();
            NormalizeShrubsAndHedges();
            PlaceContactShadows();
            EnsureReadableSigns();
            WriteAudit();
            if (!string.IsNullOrEmpty(LastTreeClear))
                System.IO.File.AppendAllText(ReportPath, LastTreeClear);
        }

        static void BeginSignSightColliders()
        {
            EndSignSightColliders();
            SignSightRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            foreach (var renderer in SignSightRenderers)
            {
                if (renderer == null || !renderer.enabled)
                    continue;
                if (IgnoreSightRenderer(renderer))
                    continue;
                if (renderer.GetComponent<Collider>() != null)
                    continue;

                var filter = renderer.GetComponent<MeshFilter>();
                if (filter == null || filter.sharedMesh == null || !filter.sharedMesh.isReadable)
                    continue;

                var collider = renderer.gameObject.AddComponent<MeshCollider>();
                collider.sharedMesh = filter.sharedMesh;
                AddedSightColliders.Add(collider);
            }

            Physics.SyncTransforms();
        }

        static void EndSignSightColliders()
        {
            for (int i = 0; i < AddedSightColliders.Count; i++)
            {
                if (AddedSightColliders[i] != null)
                    Object.DestroyImmediate(AddedSightColliders[i]);
            }

            AddedSightColliders.Clear();
        }

        static bool IgnoreSightRenderer(Renderer renderer)
        {
            Transform t = renderer.transform;
            if (IsSignSurface(t))
                return true;

            string n = renderer.gameObject.name;
            if (n.Contains("Contact") || n.Contains("SnowTerrain") || n.Contains("Snow Terrain")
                || n.Contains("PackedSnow") || n.Contains("Glass") || n.Contains("Globe")
                || n.Contains("Neighborhood Loop") || n.Contains("Park Ring") || n.Contains("Park Path"))
                return true;

            Vector3 size = renderer.bounds.size;
            if (size.x > 1.6f && size.z > 1.6f && size.y < 0.45f)
                return true;
            return size.magnitude > 8.0f;
        }

        static void RelocateLeftoverDressing()
        {
            PlaceAlongLot("Harvey Fence", 37f, 0.90f, 37f, 1.08f);
            PlaceAlongLot("Brooks Fence A", 258f, 0.90f, 258f, 1.08f);
            PlaceAlongLot("Ranch Fence A", 104f, 0.92f, 28f, 1.08f);
            PlaceAlongLot("Ranch Fence B", 132f, 0.92f, 208f, 1.08f);
            PlaceAlongLot("Denise Fence", 180f, 0.98f, 180f, 1.08f);

            PlaceAlongLot("Harvey Shrub A", 16f, 0.90f, 16f, 1.12f);
            PlaceAlongLot("Harvey Shrub B", 58f, 0.90f, 58f, 1.08f);
            PlaceAlongLot("Brooks Shrub A", 284f, 0.92f, 284f, 1.14f);
            PlaceAlongLot("Brooks Shrub B", 232f, 0.92f, 232f, 1.08f);
            PlaceAlongLot("Ranch Shrub", 118f, 0.96f, 118f, 1.10f);

            PlaceLampBesideHome("Harvey Path Lamp", "Alan Harvey Residence", -0.36f, 0.04f);
            PlaceLampBesideHome("Brooks Path Lamp", "David and Dori Retreat", 0.38f, 0.04f);
            PlaceLampBesideHome("Maguire Path Lamp", "Karen and Mike Ranch", -0.56f, 0.10f);
            PlaceLampBesideHome("Denise Path Lamp", "Denise Brooks Residence", -0.40f, 0.02f);
            ShiftLoopLampsOffEntrances();

            PlaceAlongLot("HARVEY Sign", 30f, 0.70f, 30f, 1.18f);
            PlaceAlongLot("BROOKS Entrance", 258f, 0.64f, 258f, 1.7f);
            PlaceAlongLot("Uncle David Aggie Detail", 37f, 0.745f, 37f, -1f);
            PlaceAlongLot("Longhorn Yard Marker", 22f, 0.73f, 16f, -1f);
            PlaceAlongLot("Aggie Yard Marker", 52f, 0.73f, 58f, -1f);
            PlaceAlongLot("Rivalry Football", 37f, 0.715f, 37f, -1f);

            PlaceAlongLot("Square Lamp SW", 208f, 0.40f, 0f, 1.00f);
            PlaceAlongLot("Square Lamp SE", 152f, 0.40f, 0f, 1.00f);
            PlaceAlongLot("Square Lamp NW", 332f, 0.40f, 0f, 1.00f);
            PlaceAlongLot("Square Lamp NE", 28f, 0.40f, 0f, 1.00f);
            PlaceAlongLot("Road Lamp Brooks", 258f, 0.50f, 0f, 1.02f);
            PlaceAlongLot("Road Lamp Harvey", 37f, 0.50f, 0f, 1.02f);
            PlaceAlongLot("Road Lamp Maguire", 118f, 0.50f, 0f, 1.02f);
            PlaceAlongLot("Park Lamp W", 300f, 0.36f, 0f, 0.96f);
            PlaceAlongLot("Park Lamp E", 70f, 0.36f, 0f, 0.96f);
        }

        static void SeatYardProps()
        {
            string[] names =
            {
                "Snowman Denise", "Snowman Robert", "Snowman David", "Snowman Sharon",
                "Snowman Alan", "Snowman John", "Snowman Maguire",
                "Park Snowman Papa", "Park Snowman Mama", "Park Snowman Kid", "Park Snowman Gazebo",
                "Gift Denise", "Gift Robert", "Gift David", "Gift Sharon",
                "Gift Alan", "Gift John", "Gift Maguire",
                "Mailbox Denise", "Mailbox Robert", "Mailbox David", "Mailbox Sharon",
                "Mailbox Alan", "Mailbox John", "Mailbox Maguire",
                "Texas Flag Pole", "MAGUIRE Sign", "Denise Patio",
                "Robert Electric Sedan", "Maguire Pickup", "Cowboy Christmas Tree",
                "Ranch Nativity", "Roadside Travel Stop"
            };

            foreach (string name in names)
                SeatOnSnow(GameObject.Find(name), 0.04f);

            var homeNames = GameObject.Find("Home Names");
            if (homeNames != null)
            {
                foreach (Transform child in homeNames.transform)
                    SeatOnSnow(child.gameObject, 0.03f);
            }

            foreach (var transform in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                if (transform == null)
                    continue;
                string n = transform.name;
                if (n.StartsWith("Loop Cane") || n.StartsWith("Snow Drift") || n.StartsWith("Stoop Snow")
                    || n.StartsWith("Yard Shrub") || n.StartsWith("Hedge") || n.Contains("Lamp")
                    || n.Contains("Bench") || n.Contains("Sled"))
                    SeatOnSnow(transform.gameObject, 0.03f);
            }
        }

        static void SeparateCrowdedProps()
        {
            NudgeAway("Loop Cane 0", "DAVE & DORI", 0.18f);
            NudgeAway("Loop Cane 0", "BROOKS Entrance", 0.20f);
            NudgeAway("Loop Cane 6", "BROOKS Entrance", 0.20f);
            NudgeAway("Loop Cane 7", "BROOKS Entrance", 0.20f);
            NudgeAway("Loop Cane 1", "ROBERT", 0.16f);
            NudgeAway("Loop Cane 2", "SHARON", 0.16f);
            NudgeAway("Loop Cane 3", "ALAN HARVEY", 0.16f);
            NudgeAway("Loop Cane 4", "JOHN HARVEY", 0.16f);
            NudgeAway("Loop Cane 5", "KAREN & MIKE", 0.16f);
            NudgeAway("Loop Cane 6", "DENISE", 0.16f);
            NudgeAway("Loop Cane 7", "MAGUIRE Sign", 0.16f);
            NudgeAway("Loop Lamp 4", "DAVE & DORI", 0.20f);
            NudgeAway("Park Lamp W", "Loop Lamp 5", 0.18f);
            NudgeAway("Park Lamp E", "Loop Lamp 0", 0.18f);
            NudgeAway("Road Lamp Maguire", "KAREN & MIKE", 0.22f);
            NudgeAway("Texas Flag Pole", "KAREN & MIKE", 0.28f);
            NudgeAway("Denise Path Lamp", "DENISE", 0.22f);
            NudgeAway("Brooks Path Lamp", "DAVE & DORI", 0.16f);
            NudgeAway("Harvey Path Lamp", "ALAN HARVEY", 0.16f);
            NudgeAway("Maguire Path Lamp", "KAREN & MIKE", 0.24f);
            NudgeAway("Maguire Path Lamp", "MAGUIRE Sign", 0.18f);
            PushLampOffSign("Maguire Path Lamp", "KAREN & MIKE", 0.26f);
            PushLampOffSign("Loop Lamp 2", "KAREN & MIKE", 0.22f);
            PushLampOffSign("Loop Lamp 3", "KAREN & MIKE", 0.22f);
            NudgeAway("Harvey Fence", "ALAN HARVEY", 0.12f);
            NudgeAway("Harvey Fence", "JOHN HARVEY", 0.12f);
            NudgeAway("Ranch Fence A", "KAREN & MIKE", 0.12f);
            NudgeAway("Ranch Fence A", "MAGUIRE Sign", 0.12f);
            NudgeAway("Rivalry Football", "ALAN HARVEY", 0.11f);
            NudgeAway("Rivalry Football", "JOHN HARVEY", 0.11f);

            var patio = GameObject.Find("Denise Patio");
            if (patio == null)
                return;

            foreach (var transform in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                if (transform == null || !transform.name.StartsWith("Snow Drift") && !transform.name.StartsWith("Stoop Snow"))
                    continue;

                Vector3 delta = transform.position - patio.transform.position;
                delta.y = 0f;
                if (delta.magnitude > 0.22f)
                    continue;

                Vector3 push = delta.sqrMagnitude > 0.0001f ? delta.normalized : Vector3.back;
                transform.position += push * 0.22f;
                SeatOnSnow(transform.gameObject, 0.03f);
            }

            var denise = GameObject.Find("Denise Brooks Residence");
            if (denise == null)
                return;

            Vector3 patioOut = denise.transform.forward;
            patioOut.y = 0f;
            if (patioOut.sqrMagnitude < 0.0001f)
                patioOut = Vector3.back;
            patioOut.Normalize();

            foreach (var transform in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                if (transform == null)
                    continue;
                if (!transform.name.StartsWith("Snow Drift") && !transform.name.StartsWith("Stoop Snow"))
                    continue;

                Vector3 delta = transform.position - patio.transform.position;
                delta.y = 0f;
                if (delta.magnitude > 0.38f)
                    continue;

                transform.position += patioOut * 0.18f;
                SeatOnSnow(transform.gameObject, 0.03f);
            }
        }

        static void EnsureReadableSigns()
        {
            var harvey = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Village/SignHarvey.mat");
            var brooks = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Village/SignBrooks.mat");
            EnsureBackBoard("HARVEY Sign", harvey, 0.082f, 0.024f, 0.056f);
            EnsureBackBoard("BROOKS Entrance", brooks, 0.082f, 0.024f, 0.056f);

            string[] homeSigns =
            {
                "DAVE & DORI", "ROBERT", "SHARON", "ALAN HARVEY", "JOHN HARVEY", "KAREN & MIKE", "DENISE"
            };

            foreach (string name in homeSigns)
            {
                var sign = GameObject.Find(name);
                if (sign == null)
                    continue;

                Transform plate = sign.transform.Find("Name Plate");
                Transform back = sign.transform.Find("Name Plate Back");
                Vector3 toStreet = StreetDirection(sign.transform.position, sign.transform.forward);

                if (plate != null)
                {
                    var filter = plate.GetComponent<MeshFilter>();
                    if (filter != null)
                        filter.sharedMesh = VillageLook.SignQuad(false);
                    FaceQuad(plate, toStreet);
                    plate.localPosition = new Vector3(0f, 0.088f, 0.0052f);
                }

                if (back != null)
                {
                    var filter = back.GetComponent<MeshFilter>();
                    if (filter != null)
                        filter.sharedMesh = VillageLook.SignQuad(false);
                    FaceQuad(back, -toStreet);
                    back.localPosition = new Vector3(0f, 0.088f, -0.0052f);
                }
            }

            FaceStreetAndBack("HARVEY Sign", "Board", "Board Back");
            FaceStreetAndBack("BROOKS Entrance", "BROOKS Plaque", "BROOKS Plaque Back");
            FaceStreetAndBack("MAGUIRE Sign", "Board", "Board Back");
            FaceNamedQuad("Dave and Dori Marker Back", false);
            FaceStreetPlate("Live Laugh Love Sign");
            FaceYardSignBack("Live Laugh Love Sign Back");
            OrientDeniseYardSign();

            CullSign("SignHarvey");
            CullSign("SignBrooks");
            CullSign("SignMaguire");
            CullSign("SignUncle");
            CullSign("DeniseLiveLaughLove");
            foreach (string name in homeSigns)
                CullSign("SignHome" + name.Replace(" ", "").Replace("&", "And"));
        }

        static void RefreshSceneShrubs()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Village/VillageShrub.prefab");
            if (prefab == null)
                return;

            Mesh foliage = null;
            Mesh snow = null;
            Material shrubMat = null;
            Material snowMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Snow.mat");
            Transform prefabFoliage = prefab.transform.Find("Foliage");
            Transform prefabSnow = prefab.transform.Find("Snow");
            if (prefabFoliage != null)
            {
                var filter = prefabFoliage.GetComponent<MeshFilter>();
                var renderer = prefabFoliage.GetComponent<MeshRenderer>();
                if (filter != null)
                    foliage = filter.sharedMesh;
                if (renderer != null)
                    shrubMat = renderer.sharedMaterial;
            }

            if (prefabSnow != null)
            {
                var filter = prefabSnow.GetComponent<MeshFilter>();
                if (filter != null)
                    snow = filter.sharedMesh;
            }

            if (foliage == null)
                return;

            foreach (var transform in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                if (transform == null)
                    continue;
                if (!transform.name.Contains("Shrub") && !transform.name.Contains("Hedge"))
                    continue;
                if (transform.name == "VillageShrub" && transform.GetComponent<MeshFilter>() != null)
                    continue;
                if (transform.parent != null && (transform.parent.name.Contains("Shrub") || transform.parent.name.Contains("Hedge")))
                    continue;

                Transform foliageT = transform.Find("Foliage");
                Transform snowT = transform.Find("Snow");
                if (foliageT == null)
                    continue;

                var filter = foliageT.GetComponent<MeshFilter>();
                var renderer = foliageT.GetComponent<MeshRenderer>();
                if (filter != null)
                    filter.sharedMesh = foliage;
                if (renderer != null && shrubMat != null)
                    renderer.sharedMaterial = shrubMat;

                if (snowT != null && snow != null)
                {
                    var snowFilter = snowT.GetComponent<MeshFilter>();
                    var snowRenderer = snowT.GetComponent<MeshRenderer>();
                    if (snowFilter != null)
                        snowFilter.sharedMesh = snow;
                    if (snowRenderer != null && snowMat != null)
                        snowRenderer.sharedMaterial = snowMat;
                }
            }
        }

        static void VaryVegetation()
        {
            int i = 0;
            foreach (Transform tree in CollectTrees())
            {
                float yaw = (i * 47.3f) % 360f;
                float scale = 0.42f + (i % 5) * 0.028f;
                if (tree.parent != null && tree.parent.name == "Village Edge Trees")
                    scale = 0.40f + (i % 4) * 0.03f;
                tree.localRotation = Quaternion.Euler(0f, yaw, 0f);
                tree.localScale = new Vector3(scale * (0.96f + (i % 3) * 0.03f), scale * (0.98f + (i % 4) * 0.025f), scale * (0.96f + ((i + 1) % 3) * 0.03f));
                SeatTree(tree);
                i++;
            }

            i = 0;
            foreach (var transform in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                if (transform == null)
                    continue;
                if (!transform.name.Contains("Shrub") && !transform.name.Contains("Hedge"))
                    continue;
                if (transform.name == "VillageShrub" && transform.GetComponent<MeshFilter>() != null)
                    continue;
                if (transform.parent != null && (transform.parent.name.Contains("Shrub") || transform.parent.name.Contains("Hedge")))
                    continue;

                float yaw = transform.localEulerAngles.y + (i % 7) * 11f;
                bool hedge = transform.name.Contains("Hedge");
                float s = hedge ? 1f : 0.86f + (i % 5) * 0.04f;
                transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
                transform.localScale = hedge
                    ? Vector3.one
                    : new Vector3(s, s * (0.94f + (i % 3) * 0.04f), s);
                i++;
            }
        }

        static void NormalizeShrubsAndHedges()
        {
            var village = GameObject.Find("Village");
            var landscaping = GameObject.Find("Village Landscaping");
            Transform shrubParent = landscaping != null ? landscaping.transform : village != null ? village.transform : null;

            ReseatPolishShrub(shrubParent, "Polish Shrub Square A", -0.22f, 0.18f, 18f, 1.08f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Square B", 0.24f, 0.16f, -14f, 1.02f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Square C", -0.18f, -0.20f, 32f, 0.96f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Square D", 0.20f, -0.18f, -26f, 1.04f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Harvey", 0.08f, 0.86f, 12f, 1.00f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Brooks", -0.62f, 0.28f, -20f, 1.06f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Maguire", 0.78f, -0.08f, 24f, 0.98f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Denise", 0.10f, -0.90f, -8f, 1.02f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Robert", -0.78f, -0.42f, 16f, 0.94f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Sharon", -0.52f, 0.72f, -18f, 1.00f);
            ReseatPolishShrub(shrubParent, "Polish Shrub John", 0.78f, 0.42f, 22f, 0.96f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Ranch", 0.70f, -0.52f, -12f, 1.04f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Edge A", -0.08f, 0.98f, 8f, 0.90f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Edge B", 0.92f, 0.08f, -28f, 0.92f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Square E", -0.30f, 0.04f, 41f, 0.88f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Square F", 0.28f, -0.06f, -36f, 0.92f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Alan", 0.22f, 0.78f, 18f, 0.94f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Denise B", -0.22f, -0.82f, 14f, 0.90f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Loop A", -0.48f, -0.62f, 28f, 0.86f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Loop B", 0.52f, -0.58f, -22f, 0.88f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Loop C", 0.62f, 0.46f, 16f, 0.84f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Loop D", -0.58f, 0.50f, -30f, 0.90f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Park A", -0.34f, 0.28f, 12f, 0.82f);
            ReseatPolishShrub(shrubParent, "Polish Shrub Park B", 0.36f, 0.26f, -18f, 0.80f);

            foreach (var transform in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                if (transform == null)
                    continue;
                if (!transform.name.Contains("Shrub") && !transform.name.Contains("Hedge"))
                    continue;
                if (transform.name == "VillageShrub" && transform.GetComponent<MeshFilter>() != null)
                    continue;
                if (transform.parent != null && (transform.parent.name.Contains("Shrub") || transform.parent.name.Contains("Hedge")))
                    continue;

                bool hedge = transform.name.Contains("Hedge");
                float scale = transform.localScale.x;
                if (hedge)
                {
                    if (scale < 0.85f || scale > 1.15f)
                        transform.localScale = Vector3.one;
                }
                else if (scale < 0.70f || scale > 1.20f)
                {
                    float restored = Mathf.Clamp(scale, 0.80f, 1.08f);
                    if (scale > 1.20f || scale < 0.20f)
                        restored = 0.94f;
                    transform.localScale = Vector3.one * restored;
                }

                if (village != null)
                {
                    Vector3 local = village.transform.InverseTransformPoint(transform.position);
                    float radius = Mathf.Sqrt(local.x * local.x + local.z * local.z);
                    if (radius > 1.12f)
                    {
                        float pull = 1.02f / radius;
                        local.x *= pull;
                        local.z *= pull;
                        local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                        transform.position = village.transform.TransformPoint(local);
                    }
                }

                SeatOnSnow(transform.gameObject, 0.03f);
            }
        }

        static void ReseatPolishShrub(Transform parent, string name, float x, float z, float yaw, float scale)
        {
            var shrub = GameObject.Find(name);
            if (shrub == null || parent == null)
                return;

            if (shrub.transform.parent != parent)
                shrub.transform.SetParent(parent, true);

            float y = VillageMeshKit.FootprintY(x, z, 0.04f);
            shrub.transform.localPosition = new Vector3(x, y, z);
            shrub.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            shrub.transform.localScale = Vector3.one * scale;
        }

        static void DensifyShrubs()
        {
            var village = GameObject.Find("Village");
            var landscaping = GameObject.Find("Village Landscaping");
            if (village == null)
                return;

            Transform parent = landscaping != null ? landscaping.transform : village.transform;
            PlaceShrubIfMissing(parent, "Polish Shrub Square A", -0.22f, 0.18f, 18f, 1.08f);
            PlaceShrubIfMissing(parent, "Polish Shrub Square B", 0.24f, 0.16f, -14f, 1.02f);
            PlaceShrubIfMissing(parent, "Polish Shrub Square C", -0.18f, -0.20f, 32f, 0.96f);
            PlaceShrubIfMissing(parent, "Polish Shrub Square D", 0.20f, -0.18f, -26f, 1.04f);
            PlaceShrubIfMissing(parent, "Polish Shrub Harvey", 0.08f, 0.86f, 12f, 1.00f);
            PlaceShrubIfMissing(parent, "Polish Shrub Brooks", -0.62f, 0.28f, -20f, 1.06f);
            PlaceShrubIfMissing(parent, "Polish Shrub Maguire", 0.78f, -0.08f, 24f, 0.98f);
            PlaceShrubIfMissing(parent, "Polish Shrub Denise", 0.10f, -0.90f, -8f, 1.02f);
            PlaceShrubIfMissing(parent, "Polish Shrub Robert", -0.78f, -0.42f, 16f, 0.94f);
            PlaceShrubIfMissing(parent, "Polish Shrub Sharon", -0.52f, 0.72f, -18f, 1.00f);
            PlaceShrubIfMissing(parent, "Polish Shrub John", 0.78f, 0.42f, 22f, 0.96f);
            PlaceShrubIfMissing(parent, "Polish Shrub Ranch", 0.70f, -0.52f, -12f, 1.04f);
            PlaceShrubIfMissing(parent, "Polish Shrub Edge A", -0.08f, 0.98f, 8f, 0.90f);
            PlaceShrubIfMissing(parent, "Polish Shrub Edge B", 0.92f, 0.08f, -28f, 0.92f);
            PlaceShrubIfMissing(parent, "Polish Shrub Square E", -0.30f, 0.04f, 41f, 0.88f);
            PlaceShrubIfMissing(parent, "Polish Shrub Square F", 0.28f, -0.06f, -36f, 0.92f);
            PlaceShrubIfMissing(parent, "Polish Shrub Alan", 0.22f, 0.78f, 18f, 0.94f);
            PlaceShrubIfMissing(parent, "Polish Shrub Denise B", -0.22f, -0.82f, 14f, 0.90f);
            PlaceShrubIfMissing(parent, "Polish Shrub Loop A", -0.48f, -0.62f, 28f, 0.86f);
            PlaceShrubIfMissing(parent, "Polish Shrub Loop B", 0.52f, -0.58f, -22f, 0.88f);
            PlaceShrubIfMissing(parent, "Polish Shrub Loop C", 0.62f, 0.46f, 16f, 0.84f);
            PlaceShrubIfMissing(parent, "Polish Shrub Loop D", -0.58f, 0.50f, -30f, 0.90f);
            PlaceShrubIfMissing(parent, "Polish Shrub Park A", -0.34f, 0.28f, 12f, 0.82f);
            PlaceShrubIfMissing(parent, "Polish Shrub Park B", 0.36f, 0.26f, -18f, 0.80f);
        }

        static void PlaceContactShadows()
        {
            var village = GameObject.Find("Village");
            if (village == null)
                return;

            var existing = village.transform.Find("Contact Shadows");
            if (existing != null)
                Object.DestroyImmediate(existing.gameObject);

            var root = new GameObject("Contact Shadows");
            root.transform.SetParent(village.transform, false);
            Material mat = ContactShadowMaterial();
            Mesh disc = ContactDisc();

            string[] homes =
            {
                "David and Dori Retreat", "Robert Residence", "Sharon Hawaiian Residence",
                "Alan Harvey Residence", "John Harvey Residence", "Karen and Mike Ranch",
                "Denise Brooks Residence"
            };
            foreach (string home in homes)
            {
                var homeGo = GameObject.Find(home);
                float sx = 0.22f;
                float sz = 0.18f;
                if (homeGo != null)
                {
                    var rends = homeGo.GetComponentsInChildren<Renderer>();
                    if (rends != null && rends.Length > 0)
                    {
                        Bounds bounds = rends[0].bounds;
                        for (int i = 1; i < rends.Length; i++)
                            bounds.Encapsulate(rends[i].bounds);
                        float villageScale = village.transform.lossyScale.x;
                        if (villageScale < 0.01f)
                            villageScale = 1f;
                        sx = Mathf.Clamp(bounds.size.x * 0.58f / villageScale, 0.22f, 0.62f);
                        sz = Mathf.Clamp(bounds.size.z * 0.58f / villageScale, 0.18f, 0.56f);
                    }
                }

                AddShadow(root.transform, homeGo, mat, disc, sx * 1.08f, sz * 1.08f);
            }

            string[] props =
            {
                "DAVE & DORI", "ROBERT", "SHARON", "ALAN HARVEY", "JOHN HARVEY", "KAREN & MIKE", "DENISE",
                "HARVEY Sign", "BROOKS Entrance", "MAGUIRE Sign", "Texas Flag Pole",
                "Live Laugh Love Sign", "Denise Patio",
                "Snowman Denise", "Snowman Robert", "Snowman David", "Snowman Sharon",
                "Snowman Alan", "Snowman John", "Snowman Maguire",
                "Park Snowman Papa", "Park Snowman Mama", "Park Snowman Kid", "Park Snowman Gazebo",
                "Mailbox Denise", "Mailbox Robert", "Mailbox David", "Mailbox Sharon",
                "Mailbox Alan", "Mailbox John", "Mailbox Maguire",
                "Gift Denise", "Gift Robert", "Gift David", "Gift Sharon",
                "Gift Alan", "Gift John", "Gift Maguire",
                "Communal Christmas Tree", "Cowboy Christmas Tree"
            };
            foreach (string prop in props)
            {
                bool snowman = prop.Contains("Snowman");
                AddShadow(root.transform, GameObject.Find(prop), mat, disc, snowman ? 0.074f : 0.052f, snowman ? 0.074f : 0.052f);
            }

            foreach (Transform tree in CollectTrees())
                AddShadow(root.transform, tree.gameObject, mat, disc, 0.058f, 0.058f);

            string[] lamps =
            {
                "Harvey Path Lamp", "Brooks Path Lamp", "Maguire Path Lamp", "Denise Path Lamp",
                "Park Lamp W", "Park Lamp E", "Square Lamp SW", "Square Lamp SE", "Square Lamp NW", "Square Lamp NE",
                "Road Lamp Brooks", "Road Lamp Harvey", "Road Lamp Maguire",
                "Loop Lamp 0", "Loop Lamp 1", "Loop Lamp 2", "Loop Lamp 3", "Loop Lamp 4", "Loop Lamp 5", "Loop Lamp 6"
            };
            foreach (string lamp in lamps)
                AddShadow(root.transform, GameObject.Find(lamp), mat, disc, 0.024f, 0.024f);

            for (int i = 0; i < 8; i++)
                AddShadow(root.transform, GameObject.Find("Loop Cane " + i), mat, disc, 0.018f, 0.018f);
        }

        static void PolishPackedSnow()
        {
            var packed = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Village/PackedSnow.mat");
            var snow = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Snow.mat");
            if (packed == null)
                return;

            packed.SetColor("_BaseColor", new Color(0.91f, 0.94f, 0.98f));
            packed.SetFloat("_Metallic", 0.03f);
            packed.SetFloat("_Smoothness", 0.28f);
            if (snow != null)
            {
                packed.SetTexture("_BaseMap", snow.GetTexture("_BaseMap"));
                packed.SetTexture("_BumpMap", snow.GetTexture("_BumpMap"));
                packed.EnableKeyword("_NORMALMAP");
                packed.SetFloat("_BumpScale", 0.52f);
                packed.SetTextureScale("_BaseMap", new Vector2(4.2f, 4.2f));
                packed.SetTextureScale("_BumpMap", new Vector2(4.4f, 4.4f));
            }

            if (snow != null)
            {
                snow.SetColor("_BaseColor", new Color(0.90f, 0.93f, 0.97f));
                snow.SetFloat("_BumpScale", 0.56f);
                snow.SetFloat("_Smoothness", 0.30f);
                snow.SetTextureScale("_BaseMap", new Vector2(4.0f, 4.0f));
                snow.SetTextureScale("_BumpMap", new Vector2(4.2f, 4.2f));
                EditorUtility.SetDirty(snow);
            }

            EditorUtility.SetDirty(packed);
        }

        static void ScaleHomeLightRanges()
        {
            string[] homes =
            {
                "David and Dori Retreat", "Robert Residence", "Sharon Hawaiian Residence",
                "Alan Harvey Residence", "John Harvey Residence", "Karen and Mike Ranch",
                "Denise Brooks Residence", "Denise Patio"
            };

            foreach (string homeName in homes)
            {
                var home = GameObject.Find(homeName);
                if (home == null)
                    continue;

                foreach (var light in home.GetComponentsInChildren<Light>(true))
                {
                    if (light.type == LightType.Directional)
                        continue;

                bool porch = light.name.Contains("Porch") || light.name.Contains("Lanai")
                    || light.name.Contains("Patio") || light.name.Contains("Fill") || light.name.Contains("Yard");
                bool denisePatio = homeName.Contains("Denise") && porch;
                light.range = Mathf.Clamp(light.range, 0.08f, porch ? (denisePatio ? 0.12f : 0.18f) : 0.16f);
                if (porch)
                    light.intensity = denisePatio
                        ? Mathf.Clamp(light.intensity, 0.28f, 0.48f)
                        : Mathf.Clamp(light.intensity, 0.38f, 0.64f);
                else
                    light.intensity = Mathf.Min(light.intensity, 0.72f);
                }
            }
        }

        static void PolishLighting()
        {
            var presentation = Object.FindFirstObjectByType<SnowGlobePresentation>();
            if (presentation != null)
            {
                var so = new SerializedObject(presentation);
                so.FindProperty("fogColor").colorValue = new Color(0.56f, 0.64f, 0.76f, 1f);
                so.FindProperty("fogDensity").floatValue = 0.011f;
                so.FindProperty("ambientSky").colorValue = new Color(0.66f, 0.73f, 0.86f);
                so.FindProperty("ambientEquator").colorValue = new Color(0.56f, 0.52f, 0.48f);
                so.FindProperty("ambientGround").colorValue = new Color(0.38f, 0.36f, 0.34f);
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.66f, 0.73f, 0.86f);
            RenderSettings.ambientEquatorColor = new Color(0.56f, 0.52f, 0.48f);
            RenderSettings.ambientGroundColor = new Color(0.38f, 0.36f, 0.34f);
            RenderSettings.reflectionIntensity = 0.68f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.56f, 0.64f, 0.76f, 1f);
            RenderSettings.fogDensity = 0.011f;

            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (light.type == LightType.Directional && light.name.Contains("Moon"))
                {
                    light.color = new Color(0.78f, 0.85f, 0.97f);
                    light.intensity = 1.02f;
                    light.shadows = LightShadows.Soft;
                    light.shadowStrength = 0.72f;
                    light.shadowBias = 0.02f;
                    light.shadowNormalBias = 0.18f;
                }
            }

            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/Settings/PC_Renderer.asset");
            if (renderer != null)
            {
                foreach (var feature in renderer.rendererFeatures)
                {
                    if (feature == null || feature.name != "ScreenSpaceAmbientOcclusion")
                        continue;
                    var so = new SerializedObject(feature);
                    so.FindProperty("m_Settings.Intensity").floatValue = 0.92f;
                    so.FindProperty("m_Settings.Radius").floatValue = 0.086f;
                    so.FindProperty("m_Settings.Samples").intValue = 3;
                    so.FindProperty("m_Settings.BlurQuality").intValue = 2;
                    so.FindProperty("m_Settings.DirectLightingStrength").floatValue = 0.34f;
                    so.FindProperty("m_Settings.Downsample").boolValue = false;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(feature);
                }
            }

            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Settings/SnowGlobeVolumeProfile.asset");
            if (profile != null)
            {
                if (profile.TryGet(out ColorAdjustments color))
                {
                    color.postExposure.Override(-0.04f);
                    color.contrast.Override(12f);
                    color.saturation.Override(7f);
                    color.colorFilter.Override(new Color(1f, 0.978f, 0.95f));
                }

                if (profile.TryGet(out Bloom bloom))
                {
                    bloom.threshold.Override(1.18f);
                    bloom.intensity.Override(0.08f);
                    bloom.scatter.Override(0.48f);
                }

                EditorUtility.SetDirty(profile);
            }
        }

        static void WriteAudit()
        {
            var sb = new StringBuilder();
            string[] signs =
            {
                "DAVE & DORI", "ROBERT", "SHARON", "ALAN HARVEY", "JOHN HARVEY", "KAREN & MIKE", "DENISE",
                "HARVEY Sign", "BROOKS Entrance", "MAGUIRE Sign", "Uncle David Marker"
            };

            foreach (string name in signs)
            {
                var go = GameObject.Find(name);
                if (go == null)
                {
                    sb.AppendLine(name + " MISSING");
                    continue;
                }

                sb.AppendLine(name + " pos=" + go.transform.position.ToString("F3") + " yaw=" + go.transform.eulerAngles.y.ToString("F1")
                    + " r=" + new Vector2(go.transform.position.x, go.transform.position.z).magnitude.ToString("F3"));
                Transform back = go.transform.Find("Name Plate Back") ?? go.transform.Find("Board Back") ?? go.transform.Find("BROOKS Plaque Back");
                if (back != null)
                {
                    var filter = back.GetComponent<MeshFilter>();
                    Vector3 toStreet = StreetDirection(go.transform.position, go.transform.forward);
                    Vector3 backVisible = -back.forward;
                    backVisible.y = 0f;
                    float backDot = backVisible.sqrMagnitude > 0.0001f ? Vector3.Dot(backVisible.normalized, -toStreet) : 0f;
                    sb.AppendLine("  back mesh=" + (filter != null && filter.sharedMesh != null ? filter.sharedMesh.name : "none")
                    + " yaw=" + back.localEulerAngles.y.ToString("F1")
                    + " faceDot=" + backDot.ToString("F2"));
                }

                Transform front = go.transform.Find("Name Plate") ?? go.transform.Find("Board") ?? go.transform.Find("BROOKS Plaque");
                if (front != null)
                {
                    Vector3 toStreet = StreetDirection(go.transform.position, go.transform.forward);
                    Vector3 frontVisible = -front.forward;
                    frontVisible.y = 0f;
                    float frontDot = frontVisible.sqrMagnitude > 0.0001f ? Vector3.Dot(frontVisible.normalized, toStreet) : 0f;
                    sb.AppendLine("  front faceDot=" + frontDot.ToString("F2"));
                    sb.AppendLine("  streetView=" + StreetSignView(front, toStreet, go.transform)
                        + (SignBehindHomePorch(go, front) ? " porch=behind" : " porch=clear"));
                }
            }

            var village = GameObject.Find("Village");
            if (village != null)
            {
                foreach (string lampName in new[] { "Brooks Path Lamp", "Harvey Path Lamp", "Maguire Path Lamp", "Loop Lamp 4", "Loop Lamp 5" })
                {
                    var lamp = GameObject.Find(lampName);
                    var dave = GameObject.Find("DAVE & DORI");
                    if (lamp == null || dave == null)
                        continue;
                    Vector3 delta = lamp.transform.position - dave.transform.position;
                    delta.y = 0f;
                    sb.AppendLine(lampName + " to DAVE d=" + delta.magnitude.ToString("F3"));
                }
            }

            string[] homes =
            {
                "David and Dori Retreat", "Robert Residence", "Sharon Hawaiian Residence",
                "Alan Harvey Residence", "John Harvey Residence", "Karen and Mike Ranch",
                "Denise Brooks Residence"
            };
            foreach (string homeName in homes)
            {
                var home = GameObject.Find(homeName);
                if (home != null)
                    sb.AppendLine(homeName + " pos=" + home.transform.position.ToString("F3")
                        + " yaw=" + home.transform.eulerAngles.y.ToString("F1")
                        + " fwd=" + home.transform.forward.ToString("F2"));
            }

            string[] palms =
            {
                "Sharon Palm A", "Sharon Palm B", "Sharon Tropical Tree",
                "Denise Palm A", "Denise Palm B"
            };
            foreach (string palmName in palms)
            {
                var palm = GameObject.Find(palmName);
                if (palm != null)
                    sb.AppendLine(palmName + " pos=" + palm.transform.position.ToString("F3")
                        + " scale=" + palm.transform.localScale.x.ToString("F2"));
            }

            var lll = GameObject.Find("Live Laugh Love Sign");
            var lllBack = GameObject.Find("Live Laugh Love Sign Back");
            if (lll != null)
                sb.AppendLine("Live Laugh Love Sign yaw=" + lll.transform.eulerAngles.y.ToString("F1") + " mesh=" + MeshName(lll));
            if (lllBack != null)
                sb.AppendLine("Live Laugh Love Sign Back yaw=" + lllBack.transform.eulerAngles.y.ToString("F1") + " mesh=" + MeshName(lllBack));

            foreach (var renderer in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (renderer == null)
                    continue;
                Vector3 size = renderer.bounds.size;
                float longest = Mathf.Max(size.x, size.z);
                float shortest = Mathf.Min(size.x, Mathf.Min(size.y, size.z));
                if (longest > 0.28f && shortest < 0.012f && size.y < 0.04f)
                    sb.AppendLine("thin " + renderer.gameObject.name + " size=" + size.ToString("F3") + " pos=" + renderer.bounds.center.ToString("F3"));
            }

            var patio = GameObject.Find("Denise Patio");
            if (patio != null)
            {
                foreach (var transform in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
                {
                    if (transform == null || transform.parent == null)
                        continue;
                    Vector3 delta = transform.position - patio.transform.position;
                    delta.y = 0f;
                    if (delta.magnitude < 0.28f && transform.childCount == 0)
                        sb.AppendLine("near patio: " + transform.name + " d=" + delta.magnitude.ToString("F3"));
                }
            }

            AuditStreetSignViews(sb);
            AuditLampSignClearance(sb);

            Directory.CreateDirectory("Logs");
            File.WriteAllText(ReportPath, sb.ToString());
        }

        static string MeshName(GameObject go)
        {
            var filter = go.GetComponent<MeshFilter>();
            return filter != null && filter.sharedMesh != null ? filter.sharedMesh.name : "none";
        }

        static void SlideSignsClearOfPorches()
        {
            string[][] pairs =
            {
                new[] { "DAVE & DORI", "David and Dori Retreat" },
                new[] { "ROBERT", "Robert Residence" },
                new[] { "SHARON", "Sharon Hawaiian Residence" },
                new[] { "ALAN HARVEY", "Alan Harvey Residence" },
                new[] { "JOHN HARVEY", "John Harvey Residence" },
                new[] { "KAREN & MIKE", "Karen and Mike Ranch" },
                new[] { "DENISE", "Denise Brooks Residence" }
            };

            var village = GameObject.Find("Village");
            if (village == null)
                return;

            foreach (string[] pair in pairs)
            {
                var sign = GameObject.Find(pair[0]);
                var home = GameObject.Find(pair[1]);
                if (sign == null || home == null)
                    continue;

                Transform plate = sign.transform.Find("Name Plate") ?? sign.transform;
                Vector3 toStreet = StreetDirection(sign.transform.position, sign.transform.forward);
                Vector3 look = plate.position;
                Vector3 eye = StreetEye(look, toStreet);
                Transform blocker = FirstStreetBlocker(eye, look, sign.transform);
                if (blocker == null)
                    continue;

                Vector3 right = home.transform.right;
                right.y = 0f;
                if (right.sqrMagnitude < 0.0001f)
                    right = Vector3.right;
                right.Normalize();

                Vector3 best = sign.transform.position;
                bool found = false;
                for (int i = 1; i <= 8 && !found; i++)
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Vector3 candidate = sign.transform.position + right * (0.05f * i * s) + toStreet * 0.018f;
                        Vector3 local = village.transform.InverseTransformPoint(candidate);
                        local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                        candidate = village.transform.TransformPoint(local);
                        Vector3 candidateLook = candidate + Vector3.up * 0.088f;
                        Vector3 candidateEye = StreetEye(candidateLook, toStreet);
                        if (FirstStreetBlocker(candidateEye, candidateLook, sign.transform) == null)
                        {
                            best = candidate;
                            found = true;
                            break;
                        }
                    }
                }

                if (!found)
                    best = sign.transform.position + toStreet * 0.03f;

                Vector3 seated = village.transform.InverseTransformPoint(best);
                seated.y = VillageMeshKit.SnowHeight(seated.x, seated.z);
                sign.transform.position = village.transform.TransformPoint(seated);
                sign.transform.rotation = Quaternion.LookRotation(toStreet, Vector3.up);
            }

            EnsureReadableSigns();
        }

        static void UnblockSignsFromStreet()
        {
            string[] signs =
            {
                "DAVE & DORI", "ROBERT", "SHARON", "ALAN HARVEY", "JOHN HARVEY", "KAREN & MIKE", "DENISE",
                "HARVEY Sign", "BROOKS Entrance", "MAGUIRE Sign", "Live Laugh Love Sign"
            };

            foreach (string signName in signs)
            {
                var sign = GameObject.Find(signName);
                if (sign == null)
                    continue;

                Transform plate = sign.transform.Find("Name Plate")
                    ?? sign.transform.Find("Board")
                    ?? sign.transform.Find("BROOKS Plaque")
                    ?? sign.transform;
                Vector3 toStreet = StreetDirection(sign.transform.position, sign.transform.forward);
                Vector3 look = plate.position;
                Vector3 eye = StreetEye(look, toStreet);

                for (int attempt = 0; attempt < 4; attempt++)
                {
                    Transform blocker = FirstStreetBlocker(eye, look, sign.transform);
                    if (blocker == null)
                        break;

                    Transform mover = MovableRoot(blocker);
                    if (mover == null)
                        break;

                    Vector3 side = Vector3.Cross(Vector3.up, toStreet).normalized;
                    if (Vector3.Dot(mover.position - sign.transform.position, side) < 0f)
                        side = -side;
                    mover.position += side * 0.10f;
                    SeatOnSnow(mover.gameObject, 0.03f);
                }
            }
        }

        static void AuditStreetSignViews(StringBuilder sb)
        {
            string[] signs =
            {
                "DAVE & DORI", "ROBERT", "SHARON", "ALAN HARVEY", "JOHN HARVEY", "KAREN & MIKE", "DENISE",
                "HARVEY Sign", "BROOKS Entrance", "MAGUIRE Sign", "Live Laugh Love Sign"
            };

            foreach (string signName in signs)
            {
                var sign = GameObject.Find(signName);
                if (sign == null)
                {
                    sb.AppendLine(signName + " streetView=MISSING");
                    continue;
                }

                Transform plate = sign.transform.Find("Name Plate")
                    ?? sign.transform.Find("Board")
                    ?? sign.transform.Find("BROOKS Plaque")
                    ?? sign.transform;
                Vector3 toStreet = StreetDirection(sign.transform.position, sign.transform.forward);
                sb.AppendLine(signName + " streetView=" + StreetSignView(plate, toStreet, sign.transform));
                Transform backPlate = sign.transform.Find("Name Plate Back")
                    ?? sign.transform.Find("Board Back")
                    ?? sign.transform.Find("BROOKS Plaque Back");
                if (backPlate != null)
                {
                    Transform rearHit = FirstPlateBlocker(
                        BackEye(backPlate), backPlate, sign.transform);
                    sb.AppendLine("  backView=" + (rearHit == null ? "clear" : "BLOCKED by=" + rearHit.name));
                }
                if (signName == "Live Laugh Love Sign")
                {
                    var back = GameObject.Find("Live Laugh Love Sign Back");
                    if (back != null)
                    {
                        Vector3 backEye = back.transform.position - toStreet * 0.16f;
                        backEye.y = StreetEye(back.transform.position, -toStreet).y;
                        Transform backHit = FirstPlateBlocker(backEye, back.transform, back.transform);
                        sb.AppendLine("Live Laugh Love Sign backView="
                            + (backHit == null ? "clear" : "BLOCKED by=" + backHit.name)
                            + " pos=" + sign.transform.position.ToString("F3"));
                    }
                }
            }
        }

        static void AuditLampSignClearance(StringBuilder sb)
        {
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            if (village == null || square == null)
                return;

            foreach (string lampName in StreetLampNames)
                AuditOneLamp(sb, lampName, village, square);
            foreach (string lampName in YardLampNames)
                AuditOneLamp(sb, lampName, village, square);
        }

        static void AuditOneLamp(StringBuilder sb, string lampName, GameObject village, GameObject square)
        {
            var lamp = GameObject.Find(lampName);
            if (lamp == null)
            {
                sb.AppendLine(lampName + " MISSING");
                return;
            }

            Vector3 local = village.transform.InverseTransformPoint(lamp.transform.position);
            string blocking = LampBlockingSign(lamp.transform, village, square);
            sb.AppendLine(lampName + " pos=" + lamp.transform.position.ToString("F3")
                + " r=" + new Vector2(local.x, local.z).magnitude.ToString("F3")
                + " ang=" + (Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg).ToString("F1")
                + " blocks=" + (blocking ?? "none"));
        }

        static string StreetSignView(Transform plate, Vector3 toStreet, Transform ignore = null)
        {
            Vector3 look = plate.position;
            Vector3 eye = StreetEye(look, toStreet);
            Vector3 delta = look - eye;
            float dist = delta.magnitude;
            if (dist < 0.02f)
                return "too-close";

            Transform blocker = FirstPlateBlocker(eye, plate, ignore != null ? ignore : plate);
            if (blocker == null)
                return "clear dist=" + dist.ToString("F3");
            return "BLOCKED by=" + blocker.name + " dist=" + dist.ToString("F3");
        }

        static Transform FirstStreetBlocker(Vector3 eye, Vector3 look, Transform ignore)
        {
            Vector3 delta = look - eye;
            float dist = delta.magnitude;
            if (dist < 0.02f)
                return null;

            Vector3 dir = delta / dist;
            float maxDist = dist - 0.010f;
            if (AddedSightColliders.Count > 0)
            {
                var hits = Physics.RaycastAll(eye, dir, maxDist, ~0, QueryTriggerInteraction.Ignore);
                Transform bestHit = null;
                float bestHitDist = maxDist;
                for (int i = 0; i < hits.Length; i++)
                {
                    Transform t = hits[i].transform;
                    if (t == null)
                        continue;
                    if (ignore != null && (t == ignore || t.IsChildOf(ignore) || ignore.IsChildOf(t)))
                        continue;
                    if (IsSignSurface(t))
                        continue;
                    var renderer = t.GetComponent<Renderer>();
                    if (renderer != null && IgnoreSightRenderer(renderer))
                        continue;
                    if (hits[i].distance < 0.02f || hits[i].distance >= bestHitDist)
                        continue;
                    bestHitDist = hits[i].distance;
                    bestHit = t;
                }

                return bestHit;
            }

            Transform best = null;
            float bestT = 1f;
            var renderers = SignSightRenderers ?? Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            foreach (var renderer in renderers)
            {
                if (renderer == null || !renderer.enabled)
                    continue;
                Transform t = renderer.transform;
                if (ignore != null && (t == ignore || t.IsChildOf(ignore) || ignore.IsChildOf(t)))
                    continue;
                if (IgnoreSightRenderer(renderer))
                    continue;

                Bounds bounds = renderer.bounds;
                if (!bounds.IntersectRay(new Ray(eye, dir), out float hitDist))
                    continue;
                if (hitDist < 0.02f || hitDist > maxDist)
                    continue;

                float tHit = hitDist / dist;
                if (tHit < bestT)
                {
                    bestT = tHit;
                    best = t;
                }
            }

            return best;
        }

        static Vector3 StreetEye(Vector3 look, Vector3 toStreet)
        {
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            Vector3 street = toStreet;
            street.y = 0f;
            if (street.sqrMagnitude < 0.0001f)
                street = Vector3.back;
            street.Normalize();

            Vector3 eye = look + street * 0.30f;
            if (square != null && village != null)
            {
                Vector3 radial = look - square.transform.position;
                radial.y = 0f;
                if (radial.sqrMagnitude > 0.0001f)
                {
                    radial.Normalize();
                    float scale = Mathf.Max(0.01f, village.transform.lossyScale.x);
                    float walkR = (VillageNeighborhoodBuild.StreetRadius - VillageNeighborhoodBuild.StreetWidth * 0.18f) * scale;
                    Vector3 walkEye = square.transform.position + radial * walkR;
                    Vector3 farEye = look + street * 0.30f;
                    float lookR = new Vector2(look.x - square.transform.position.x, look.z - square.transform.position.z).magnitude;
                    eye = lookR + 0.04f >= walkR ? walkEye : farEye;
                    Vector3 flatDelta = look - eye;
                    flatDelta.y = 0f;
                    if (flatDelta.magnitude < 0.14f)
                    {
                        Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;
                        eye = walkEye + tangent * 0.16f;
                    }
                }
            }

            if (village != null)
            {
                Vector3 local = village.transform.InverseTransformPoint(eye);
                local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                eye = village.transform.TransformPoint(local);
            }

            eye.y += 0.176f;
            return eye;
        }

        static bool IsSignSurface(Transform t)
        {
            while (t != null)
            {
                string n = t.name;
                if (n.Contains("Sign") || n.Contains("Name Plate") || n.Contains("Board") || n.Contains("Plaque")
                    || n == "DAVE & DORI" || n == "ROBERT" || n == "SHARON" || n == "ALAN HARVEY"
                    || n == "JOHN HARVEY" || n == "KAREN & MIKE" || n == "DENISE")
                    return true;
                t = t.parent;
            }

            return false;
        }

        static Transform MovableRoot(Transform hit)
        {
            Transform t = hit;
            while (t != null)
            {
                string n = t.name;
                if (n.Contains("Lamp") || n.Contains("Shrub") || n.Contains("Hedge") || n.Contains("Tree")
                    || n.Contains("Palm") || n.Contains("Evergreen") || n.Contains("Snowman") || n.Contains("Mailbox") || n.Contains("Gift")
                    || n.StartsWith("Loop Cane") || n.Contains("Fence") || n.Contains("Flag")
                    || n.Contains("Bench") || n.Contains("Sled") || n.Contains("Cane"))
                    return t;
                t = t.parent;
            }

            return null;
        }

        static void ReseatLoopAndSnow()
        {
            var village = GameObject.Find("Village");
            if (village == null)
                return;

            float[] caneAngles = { 8f, 48f, 96f, 142f, 188f, 236f, 278f, 322f };
            float caneRadius = VillageNeighborhoodBuild.StreetRadius + VillageNeighborhoodBuild.StreetWidth * 0.5f + 0.024f;
            for (int i = 0; i < caneAngles.Length; i++)
            {
                var cane = GameObject.Find("Loop Cane " + i);
                if (cane == null)
                    continue;
                float rad = caneAngles[i] * Mathf.Deg2Rad;
                float x = Mathf.Sin(rad) * caneRadius;
                float z = Mathf.Cos(rad) * caneRadius;
                float y = VillageMeshKit.FootprintY(x, z, 0.03f);
                cane.transform.position = village.transform.TransformPoint(new Vector3(x, y, z));
            }

            float[] driftAngles = { 8f, 42f, 78f, 112f, 148f, 188f, 222f, 258f, 292f, 328f };
            for (int i = 0; i < driftAngles.Length; i++)
            {
                var drift = GameObject.Find("Snow Drift " + i);
                if (drift == null)
                    continue;
                float rad = driftAngles[i] * Mathf.Deg2Rad;
                float radius = 1.04f + (i % 3) * 0.03f;
                float x = Mathf.Sin(rad) * radius;
                float z = Mathf.Cos(rad) * radius;
                float y = VillageMeshKit.FootprintY(x, z, 0.06f);
                drift.transform.position = village.transform.TransformPoint(new Vector3(x, y, z));
                float scale = 0.92f + (i % 2) * 0.12f;
                drift.transform.localScale = new Vector3(scale, scale * 0.42f, scale * 0.78f);
            }

            for (int i = 0; i < 7; i++)
            {
                var left = GameObject.Find("Stoop Snow " + i + " L");
                var right = GameObject.Find("Stoop Snow " + i + " R");
                if (left != null)
                    left.transform.localScale = new Vector3(0.52f, 0.22f, 0.40f);
                if (right != null)
                    right.transform.localScale = new Vector3(0.48f, 0.20f, 0.38f);
            }

            PlaceParkCane("Park Cane S", 0.00f, -0.43f);
            PlaceParkCane("Park Cane N", 0.00f, 0.43f);
            PlaceParkCane("Park Cane W", -0.43f, 0.00f);
            PlaceParkCane("Park Cane E", 0.43f, 0.00f);
        }

        static void PlaceParkCane(string name, float x, float z)
        {
            var cane = GameObject.Find(name);
            var village = GameObject.Find("Village");
            if (cane == null || village == null)
                return;

            float y = VillageMeshKit.FootprintY(x, z, 0.03f);
            cane.transform.position = village.transform.TransformPoint(new Vector3(x, y, z));
        }

        static void SeatDeniseYardSign()
        {
            var house = GameObject.Find("Denise Brooks Residence");
            if (house == null)
                return;

            Transform board = house.transform.Find("Live Laugh Love Sign");
            Transform back = house.transform.Find("Live Laugh Love Sign Back");
            Transform post = house.transform.Find("Live Laugh Love Post");
            if (board != null)
            {
                board.localPosition = new Vector3(-0.086f, 0.048f, -0.166f);
                board.localRotation = Quaternion.identity;
                board.localScale = new Vector3(0.090f, 0.022f, 1f);
                var filter = board.GetComponent<MeshFilter>();
                if (filter != null)
                    filter.sharedMesh = VillageLook.SignQuad(false);
            }

            if (back != null)
            {
                back.localPosition = new Vector3(-0.086f, 0.048f, -0.158f);
                back.localRotation = Quaternion.Euler(0f, 180f, 0f);
                back.localScale = new Vector3(0.090f, 0.022f, 1f);
                var filter = back.GetComponent<MeshFilter>();
                if (filter != null)
                    filter.sharedMesh = VillageLook.SignQuad(false);
            }

            NudgeAway("Loop Cane 4", "DENISE", 0.22f);
            ClearDeniseDoorCane(house);
            var yardSign = GameObject.Find("Live Laugh Love Sign");
            var cane = GameObject.Find("Loop Cane 4");
            if (yardSign != null && cane != null)
            {
                Vector3 delta = cane.transform.position - yardSign.transform.position;
                delta.y = 0f;
                if (delta.magnitude < 0.18f)
                {
                    Vector3 push = delta.sqrMagnitude > 0.0001f ? delta.normalized : yardSign.transform.right;
                    cane.transform.position = yardSign.transform.position + push * 0.20f;
                    SeatOnSnow(cane, 0.03f);
                }
            }

            if (post != null)
                post.localPosition = Vector3.zero;

            OrientDeniseYardSign();
        }

        static void OrientDeniseYardSign()
        {
            var house = GameObject.Find("Denise Brooks Residence");
            var board = GameObject.Find("Live Laugh Love Sign");
            var back = GameObject.Find("Live Laugh Love Sign Back");
            if (house == null || board == null)
                return;

            Vector3 toStreet = new Vector3(-house.transform.position.x, 0f, -house.transform.position.z);
            if (toStreet.sqrMagnitude < 0.0001f)
                toStreet = -house.transform.forward;
            toStreet.Normalize();

            var boardFilter = board.GetComponent<MeshFilter>();
            if (boardFilter != null)
                boardFilter.sharedMesh = VillageLook.SignQuad(false);
            FaceQuad(board.transform, toStreet);

            if (back == null)
                return;

            var backFilter = back.GetComponent<MeshFilter>();
            if (backFilter != null)
                backFilter.sharedMesh = VillageLook.SignQuad(false);
            FaceQuad(back.transform, -toStreet);
        }

        static void ClearDeniseDoorCane(GameObject house)
        {
            Vector3 outward = -house.transform.forward;
            outward.y = 0f;
            if (outward.sqrMagnitude < 0.0001f)
                outward = Vector3.back;
            outward.Normalize();

            foreach (var transform in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                if (transform == null || !transform.name.Contains("Cane"))
                    continue;
                if (transform.parent != null && transform.parent.name.Contains("Cane"))
                    continue;

                Vector3 toCane = transform.position - house.transform.position;
                toCane.y = 0f;
                float along = Vector3.Dot(toCane, outward);
                Vector3 lateral = toCane - outward * along;
                if (along < 0.02f || along > 0.48f || lateral.magnitude > 0.22f)
                    continue;

                Vector3 side = lateral.sqrMagnitude > 0.0001f ? lateral.normalized : house.transform.right;
                transform.position = house.transform.position + outward * Mathf.Max(along, 0.16f) + side * 0.28f;
                SeatOnSnow(transform.gameObject, 0.03f);
            }
        }

        static void KeepLoopDressingOnStreet()
        {
            var village = GameObject.Find("Village");
            if (village == null)
                return;

            float caneRadius = VillageNeighborhoodBuild.StreetRadius + VillageNeighborhoodBuild.StreetWidth * 0.5f + 0.024f;
            for (int i = 0; i < 8; i++)
            {
                var cane = GameObject.Find("Loop Cane " + i);
                if (cane == null)
                    continue;

                Vector3 local = village.transform.InverseTransformPoint(cane.transform.position);
                Vector3 flat = new Vector3(local.x, 0f, local.z);
                if (flat.sqrMagnitude < 0.0001f)
                    continue;

                if (flat.magnitude < VillageNeighborhoodBuild.StreetRadius + 0.02f)
                {
                    flat = flat.normalized * caneRadius;
                    local.x = flat.x;
                    local.z = flat.z;
                    local.y = VillageMeshKit.FootprintY(local.x, local.z, 0.03f);
                    cane.transform.position = village.transform.TransformPoint(local);
                }
            }
        }

        static void ClearWalkCorridors()
        {
            string[] homes =
            {
                "David and Dori Retreat", "Robert Residence", "Sharon Hawaiian Residence",
                "Alan Harvey Residence", "John Harvey Residence", "Karen and Mike Ranch",
                "Denise Brooks Residence"
            };

            foreach (var transform in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                if (transform == null)
                    continue;

                string n = transform.name;
                bool mover = n.StartsWith("Snow Drift") || n.StartsWith("Stoop Snow") || n.StartsWith("Loop Cane");
                if (!mover)
                    continue;
                if (transform.parent != null && (transform.parent.name.StartsWith("Snow") || transform.parent.name.StartsWith("Stoop") || transform.parent.name.StartsWith("Loop Cane")))
                    continue;

                foreach (string homeName in homes)
                {
                    var home = GameObject.Find(homeName);
                    if (home == null)
                        continue;

                    Vector3 outward = -home.transform.forward;
                    outward.y = 0f;
                    if (outward.sqrMagnitude < 0.0001f)
                        outward = Vector3.back;
                    outward.Normalize();

                    Vector3 toMover = transform.position - home.transform.position;
                    toMover.y = 0f;
                    float along = Vector3.Dot(toMover, outward);
                    Vector3 lateral = toMover - outward * along;
                    if (along < 0.08f || along > 0.78f || lateral.magnitude > 0.20f)
                        continue;

                    Vector3 side = lateral.sqrMagnitude > 0.0001f ? lateral.normalized : home.transform.right;
                    transform.position = home.transform.position + outward * along + side * 0.28f;
                    SeatOnSnow(transform.gameObject, 0.03f);
                }
            }
        }

        static void FaceYardSignBack(string objectName)
        {
            var go = GameObject.Find(objectName);
            if (go == null)
                return;
            var filter = go.GetComponent<MeshFilter>();
            if (filter != null)
                filter.sharedMesh = VillageLook.SignQuad(false);

            var house = GameObject.Find("Denise Brooks Residence");
            if (house != null)
            {
                Vector3 toHouse = house.transform.position - go.transform.position;
                toHouse.y = 0f;
                if (toHouse.sqrMagnitude > 0.0001f)
                {
                    FaceQuad(go.transform, toHouse.normalized);
                    return;
                }
            }

            var front = GameObject.Find("Live Laugh Love Sign");
            if (front != null)
                go.transform.rotation = front.transform.rotation * Quaternion.Euler(0f, 180f, 0f);
            else
                go.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        }

        static void FaceStreetAndBack(string objectName, string frontName, string backName)
        {
            var go = GameObject.Find(objectName);
            if (go == null)
                return;

            Vector3 toStreet = StreetDirection(go.transform.position, -go.transform.forward);

            Transform front = go.transform.Find(frontName);
            Transform back = go.transform.Find(backName);
            if (front == null && go.transform.parent != null)
                front = go.transform.parent.Find(frontName);
            if (back == null && go.transform.parent != null)
                back = go.transform.parent.Find(backName);

            if (front != null)
            {
                var filter = front.GetComponent<MeshFilter>();
                if (filter != null)
                    filter.sharedMesh = VillageLook.SignQuad(false);
                FaceQuad(front, toStreet);
            }

            if (back != null)
            {
                var filter = back.GetComponent<MeshFilter>();
                if (filter != null)
                    filter.sharedMesh = VillageLook.SignQuad(false);
                FaceQuad(back, -toStreet);
            }
        }

        static void FaceNamedQuad(string objectName, bool towardStreet)
        {
            var go = GameObject.Find(objectName);
            if (go == null)
                return;

            Vector3 toStreet = go.transform.position;
            toStreet.y = 0f;
            var square = GameObject.Find("Village Square");
            if (square != null)
            {
                toStreet = square.transform.position - go.transform.position;
                toStreet.y = 0f;
            }

            if (toStreet.sqrMagnitude < 0.0001f)
                toStreet = Vector3.back;
            toStreet.Normalize();
            FaceQuad(go.transform, towardStreet ? toStreet : -toStreet);
        }

        static Vector3 StreetDirection(Vector3 worldPos, Vector3 fallback)
        {
            Vector3 toStreet = fallback;
            toStreet.y = 0f;
            var square = GameObject.Find("Village Square");
            if (square != null)
            {
                toStreet = square.transform.position - worldPos;
                toStreet.y = 0f;
            }

            if (toStreet.sqrMagnitude < 0.0001f)
                toStreet = fallback;
            toStreet.y = 0f;
            if (toStreet.sqrMagnitude < 0.0001f)
                toStreet = Vector3.back;
            return toStreet.normalized;
        }

        static void FaceQuad(Transform plate, Vector3 visibleDir)
        {
            visibleDir.y = 0f;
            if (visibleDir.sqrMagnitude < 0.0001f)
                return;
            plate.rotation = Quaternion.LookRotation(-visibleDir.normalized, Vector3.up);
        }

        static void FaceStreetPlate(string objectName)
        {
            var go = GameObject.Find(objectName);
            if (go == null)
                return;
            var filter = go.GetComponent<MeshFilter>();
            if (filter != null)
                filter.sharedMesh = VillageLook.SignQuad(false);
            Vector3 toStreet = go.transform.position;
            toStreet.y = 0f;
            var square = GameObject.Find("Village Square");
            if (square != null)
            {
                toStreet = square.transform.position - go.transform.position;
                toStreet.y = 0f;
            }

            if (toStreet.sqrMagnitude < 0.0001f)
                toStreet = Vector3.back;
            FaceQuad(go.transform, toStreet.normalized);
        }

        static void PlantSignsOnCurbSightline()
        {
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            if (village == null || square == null)
                return;

            SignSightRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);

            string[][] homes =
            {
                new[] { "DAVE & DORI", "David and Dori Retreat" },
                new[] { "ROBERT", "Robert Residence" },
                new[] { "SHARON", "Sharon Hawaiian Residence" },
                new[] { "ALAN HARVEY", "Alan Harvey Residence" },
                new[] { "JOHN HARVEY", "John Harvey Residence" },
                new[] { "KAREN & MIKE", "Karen and Mike Ranch" },
                new[] { "DENISE", "Denise Brooks Residence" }
            };

            foreach (string[] pair in homes)
                PlantHomeSign(pair[0], pair[1], village, square);

            PlantStreetSign("HARVEY Sign", "Alan Harvey Residence", village, square, 0.10f);
            PlantStreetSign("BROOKS Entrance", "David and Dori Retreat", village, square, -0.08f);
            PlantStreetSign("MAGUIRE Sign", "Karen and Mike Ranch", village, square, -0.18f);
            PlantDeniseYardSign(village, square);
            EnsureReadableSigns();
            SignSightRenderers = null;
        }

        static void PlantHomeSign(string signName, string homeName, GameObject village, GameObject square)
        {
            var sign = GameObject.Find(signName);
            var home = GameObject.Find(homeName);
            if (sign == null || home == null)
                return;

            Vector3 homeFlat = home.transform.position;
            homeFlat.y = 0f;
            Vector3 squareFlat = square.transform.position;
            squareFlat.y = 0f;
            Vector3 radial = homeFlat - squareFlat;
            if (radial.sqrMagnitude < 0.0001f)
                radial = -home.transform.forward;
            radial.y = 0f;
            radial.Normalize();
            Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;

            float scale = Mathf.Max(0.01f, village.transform.lossyScale.x);
            float curb = (VillageNeighborhoodBuild.StreetRadius + VillageNeighborhoodBuild.StreetWidth * 0.5f) * scale + 0.034f;
            float maxR = curb + 0.024f;

            Vector3 best = sign.transform.position;
            int bestBlocked = 999;
            float bestScore = float.MaxValue;
            int[] sideOrder = { 0, 1, -1, 2, -2, 3, -3, 4, -4, 5, -5, 6, -6, 7, -7, 8, -8, 9, -9, 10, -10, 11, -11, 12, -12 };
            for (int ri = 0; ri < 7; ri++)
            {
                float radius = Mathf.Min(maxR, curb + ri * 0.012f);
                for (int oi = 0; oi < sideOrder.Length; oi++)
                {
                    int si = sideOrder[oi];
                    float side = si * 0.028f;
                    Vector3 candidate = squareFlat + radial * radius + tangent * side;
                    Vector3 local = village.transform.InverseTransformPoint(candidate);
                    local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                    candidate = village.transform.TransformPoint(local);
                    if (OverlapsOtherSign(signName, candidate, 0.20f))
                        continue;

                    sign.transform.position = candidate;
                    sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                    FacePlantedSign(sign);
                    int blocked = CountSignBlocks(sign);
                    float score = blocked * 10f + Mathf.Abs(side) * 0.35f + ri * 0.08f;
                    if (blocked < bestBlocked || (blocked == bestBlocked && score < bestScore))
                    {
                        bestBlocked = blocked;
                        bestScore = score;
                        best = candidate;
                    }

                    if (blocked == 0)
                    {
                        best = candidate;
                        bestBlocked = 0;
                        ri = 99;
                        break;
                    }
                }
            }

            sign.transform.position = best;
            sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
            FacePlantedSign(sign);
        }

        static void PlantStreetSign(string signName, string homeName, GameObject village, GameObject square, float preferredSide)
        {
            var sign = GameObject.Find(signName);
            var home = GameObject.Find(homeName);
            if (sign == null)
                return;

            Vector3 origin = home != null ? home.transform.position : sign.transform.position;
            Vector3 homeFlat = origin;
            homeFlat.y = 0f;
            Vector3 squareFlat = square.transform.position;
            squareFlat.y = 0f;
            Vector3 radial = homeFlat - squareFlat;
            radial.y = 0f;
            if (radial.sqrMagnitude < 0.0001f)
                radial = sign.transform.position - squareFlat;
            radial.Normalize();
            Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;

            float scale = Mathf.Max(0.01f, village.transform.lossyScale.x);
            float curb = (VillageNeighborhoodBuild.StreetRadius + VillageNeighborhoodBuild.StreetWidth * 0.5f) * scale + 0.040f;

            Vector3 best = sign.transform.position;
            int bestBlocked = 999;
            float bestScore = float.MaxValue;
            for (int ri = 0; ri < 5; ri++)
            {
                float radius = curb + ri * 0.012f;
                for (int si = -10; si <= 10; si++)
                {
                    float side = preferredSide + si * 0.026f;
                    Vector3 candidate = squareFlat + radial * radius + tangent * side;
                    Vector3 local = village.transform.InverseTransformPoint(candidate);
                    local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                    candidate = village.transform.TransformPoint(local);
                    if (OverlapsOtherSign(signName, candidate, 0.18f))
                        continue;
                    if (home != null)
                    {
                        Vector3 homeDelta = candidate - home.transform.position;
                        homeDelta.y = 0f;
                        if (homeDelta.magnitude > 0.46f)
                            continue;
                    }

                    sign.transform.position = candidate;
                    sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                    FacePlantedSign(sign);
                    int blocked = CountSignBlocks(sign);
                    float score = blocked * 10f + Mathf.Abs(side - preferredSide) * 0.4f + ri * 0.06f;
                    if (blocked < bestBlocked || (blocked == bestBlocked && score < bestScore))
                    {
                        bestBlocked = blocked;
                        bestScore = score;
                        best = candidate;
                    }

                    if (blocked == 0)
                    {
                        best = candidate;
                        ri = 99;
                        break;
                    }
                }
            }

            sign.transform.position = best;
            sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
            FacePlantedSign(sign);
        }

        static void ClearDeniseYardSign()
        {
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            if (village == null || square == null)
                return;

            SignSightRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            PlantDeniseYardSign(village, square);
            NudgeAway("Snowman Denise", "Live Laugh Love Sign", 0.58f);
            NudgeAway("Loop Lamp 5", "Live Laugh Love Sign", 0.26f);
            SweepBlockedSignProps();
            PlantDeniseYardSign(village, square);
            NudgeAway("Snowman Denise", "Live Laugh Love Sign", 0.58f);
            OrientDeniseYardSign();
            SignSightRenderers = null;
        }

        static void PlantDeniseYardSign(GameObject village, GameObject square)
        {
            var house = GameObject.Find("Denise Brooks Residence");
            var board = GameObject.Find("Live Laugh Love Sign");
            var back = GameObject.Find("Live Laugh Love Sign Back");
            var post = GameObject.Find("Live Laugh Love Post");
            if (house == null || board == null)
                return;

            board.transform.localScale = new Vector3(0.090f, 0.022f, 1f);
            if (back != null)
                back.transform.localScale = new Vector3(0.090f, 0.022f, 1f);

            Vector3 homeFlat = house.transform.position;
            homeFlat.y = 0f;
            Vector3 squareFlat = square.transform.position;
            squareFlat.y = 0f;
            Vector3 radial = homeFlat - squareFlat;
            radial.y = 0f;
            if (radial.sqrMagnitude < 0.0001f)
                radial = Vector3.back;
            radial.Normalize();
            Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;
            float scale = Mathf.Max(0.01f, village.transform.lossyScale.x);
            float curb = (VillageNeighborhoodBuild.StreetRadius + VillageNeighborhoodBuild.StreetWidth * 0.5f) * scale + 0.038f;
            float houseR = new Vector2(homeFlat.x - squareFlat.x, homeFlat.z - squareFlat.z).magnitude;
            float maxHouseward = houseR - 0.14f;

            Vector3 start = board.transform.position - Vector3.up * 0.048f;
            Vector3 best = start;
            Vector3 startFlat = start;
            startFlat.y = 0f;
            float startAlong = Vector3.Dot(startFlat - squareFlat, radial);
            int bestScore = startAlong > maxHouseward ? 999 : DeniseYardSignScore(board, back);
            bool foundClear = false;
            float[] radii =
            {
                curb, curb + 0.012f, curb + 0.024f, curb + 0.036f, curb + 0.048f
            };

            for (int ri = 0; ri < radii.Length && !foundClear; ri++)
            {
                float radius = radii[ri];
                for (int si = 1; si <= 16 && !foundClear; si++)
                {
                    for (int sideIndex = 0; sideIndex < 2 && !foundClear; sideIndex++)
                    {
                        float side = (sideIndex == 0 ? -1f : 1f) * si * 0.028f;
                        Vector3 candidate = squareFlat + radial * radius + tangent * side;
                        Vector3 local = village.transform.InverseTransformPoint(candidate);
                        local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                        candidate = village.transform.TransformPoint(local);
                        if (OverlapsOtherSign("Live Laugh Love Sign", candidate, 0.18f))
                            continue;
                        Vector3 candidateFlat = candidate;
                        candidateFlat.y = 0f;
                        float along = Vector3.Dot(candidateFlat - squareFlat, radial);
                        if (along > maxHouseward)
                            continue;
                        Vector3 toHouse = candidateFlat - homeFlat;
                        if (toHouse.magnitude > 0.46f)
                            continue;
                        if (Mathf.Abs(Vector3.Dot(candidateFlat - squareFlat, tangent)) > 0.28f)
                            continue;

                        MoveDeniseYardSign(board, back, post, candidate, -radial);
                        int score = DeniseYardSignScore(board, back);
                        if (score < bestScore)
                        {
                            bestScore = score;
                            best = candidate;
                        }

                        if (score == 0)
                        {
                            best = candidate;
                            foundClear = true;
                        }
                    }
                }
            }

            MoveDeniseYardSign(board, back, post, best, -radial);
        }

        static int DeniseYardSignScore(GameObject board, GameObject back)
        {
            int front = CountPlateViewBlocks(board.transform, board.transform);
            int rear = back != null ? CountBackPlateBlocks(back.transform, back.transform) : 0;
            int score = front * 8 + rear * 6;
            score += NearbyPropPenalty("Snowman Denise", board.transform.position, 0.54f);
            score += NearbyPropPenalty("Loop Lamp 5", board.transform.position, 0.24f);
            score += NearbyPropPenalty("DENISE", board.transform.position, 0.20f);
            return score;
        }

        static int NearbyPropPenalty(string propName, Vector3 signPos, float minDistance)
        {
            var prop = GameObject.Find(propName);
            if (prop == null)
                return 0;

            Vector3 delta = prop.transform.position - signPos;
            delta.y = 0f;
            return delta.magnitude < minDistance ? 10 : 0;
        }

        static void MoveDeniseYardSign(GameObject board, GameObject back, GameObject post, Vector3 world, Vector3 facing)
        {
            var house = GameObject.Find("Denise Brooks Residence");
            Vector3 boardPos = world + Vector3.up * 0.048f;
            if (house != null)
            {
                Vector3 boardLocal = house.transform.InverseTransformPoint(boardPos);
                Vector3 delta = boardLocal - new Vector3(-0.086f, 0.048f, -0.166f);
                board.transform.localPosition = new Vector3(-0.086f, 0.048f, -0.166f) + delta;
                if (back != null)
                    back.transform.localPosition = new Vector3(-0.086f, 0.048f, -0.158f) + delta;
                if (post != null)
                    post.transform.localPosition = delta;
            }
            else
            {
                board.transform.position = boardPos;
                if (back != null)
                    back.transform.position = boardPos - facing.normalized * 0.008f;
                if (post != null)
                    post.transform.position = world;
            }

            FaceQuad(board.transform, facing);
            if (back != null)
                FaceQuad(back.transform, -facing);
        }

        static void FacePlantedSign(GameObject sign)
        {
            if (sign == null)
                return;

            Vector3 toStreet = StreetDirection(sign.transform.position, sign.transform.forward);
            Transform plate = sign.transform.Find("Name Plate")
                ?? sign.transform.Find("Board")
                ?? sign.transform.Find("BROOKS Plaque");
            Transform back = sign.transform.Find("Name Plate Back")
                ?? sign.transform.Find("Board Back")
                ?? sign.transform.Find("BROOKS Plaque Back");

            float height = PlateHeight(sign.name);
            sign.transform.rotation = Quaternion.LookRotation(toStreet, Vector3.up);
            if (plate != null)
            {
                FaceQuad(plate, toStreet);
                plate.localPosition = new Vector3(0f, height, 0.0052f);
            }

            if (back != null)
            {
                FaceQuad(back, -toStreet);
                back.localPosition = new Vector3(0f, height, -0.0052f);
            }
        }

        static float PlateHeight(string signName)
        {
            if (signName == "HARVEY Sign" || signName == "BROOKS Entrance")
                return 0.070f;
            if (signName == "MAGUIRE Sign")
                return 0.068f;
            return 0.088f;
        }

        static bool OverlapsOtherSign(string selfName, Vector3 world, float minDist)
        {
            string[] names =
            {
                "DAVE & DORI", "ROBERT", "SHARON", "ALAN HARVEY", "JOHN HARVEY", "KAREN & MIKE", "DENISE",
                "HARVEY Sign", "BROOKS Entrance", "MAGUIRE Sign", "Live Laugh Love Sign"
            };

            foreach (string name in names)
            {
                if (name == selfName)
                    continue;
                var other = GameObject.Find(name);
                if (other == null)
                    continue;
                Vector3 delta = other.transform.position - world;
                delta.y = 0f;
                if (delta.magnitude < minDist)
                    return true;
            }

            return false;
        }

        static int CountSignBlocks(GameObject sign)
        {
            Transform plate = sign.transform.Find("Name Plate")
                ?? sign.transform.Find("Board")
                ?? sign.transform.Find("BROOKS Plaque")
                ?? sign.transform;
            Transform back = sign.transform.Find("Name Plate Back")
                ?? sign.transform.Find("Board Back")
                ?? sign.transform.Find("BROOKS Plaque Back");
            int blocked = CountFrontPlateBlocks(plate, sign.transform) * 8;
            if (back != null)
                blocked += CountBackPlateBlocks(back, sign.transform);
            return blocked;
        }

        static int CountPlateBlocks(Transform plate, Transform ignore)
        {
            return CountFrontPlateBlocks(plate, ignore);
        }

        static int CountFrontPlateBlocks(Transform plate, Transform ignore)
        {
            if (plate == null)
                return 4;

            Vector3 visible = StreetDirection(plate.position, -plate.forward);
            int blocked = 0;
            Vector3 side = Vector3.Cross(Vector3.up, visible).normalized;
            Vector3[] eyes =
            {
                StreetEye(plate.position, visible),
                StreetEye(plate.position, visible) + side * 0.14f,
                StreetEye(plate.position, visible) - side * 0.14f
            };

            var village = GameObject.Find("Village");
            for (int i = 0; i < eyes.Length; i++)
            {
                Vector3 eye = eyes[i];
                if (village != null)
                {
                    Vector3 local = village.transform.InverseTransformPoint(eye);
                    local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                    eye = village.transform.TransformPoint(local);
                    eye.y += 0.176f;
                }

                if (FirstPlateBlocker(eye, plate, ignore) != null)
                    blocked++;
            }

            return blocked;
        }

        static int CountBackPlateBlocks(Transform plate, Transform ignore)
        {
            if (plate == null)
                return 1;

            return FirstPlateBlocker(BackEye(plate), plate, ignore) != null ? 1 : 0;
        }

        static Vector3 BackEye(Transform plate)
        {
            Vector3 visible = -StreetDirection(plate.position, plate.forward);
            Vector3 backEye = plate.position + visible * 0.22f;
            var village = GameObject.Find("Village");
            if (village != null)
            {
                Vector3 local = village.transform.InverseTransformPoint(backEye);
                local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                backEye = village.transform.TransformPoint(local);
                backEye.y += 0.176f;
            }

            return backEye;
        }

        static Transform FirstPlateBlocker(Vector3 eye, Transform plate, Transform ignore)
        {
            PlateSampleAxes(plate, out Vector3 right, out Vector3 up, out float halfW, out float halfH);
            Vector3[] samples =
            {
                plate.position,
                plate.position + right * halfW,
                plate.position - right * halfW,
                plate.position + up * halfH,
                plate.position - up * halfH,
                plate.position + right * halfW * 0.72f + up * halfH,
                plate.position - right * halfW * 0.72f + up * halfH,
                plate.position + right * halfW * 0.72f - up * halfH,
                plate.position - right * halfW * 0.72f - up * halfH
            };

            Transform first = null;
            for (int i = 0; i < samples.Length; i++)
            {
                Transform hit = FirstStreetBlocker(eye, samples[i], ignore);
                if (hit != null)
                    return hit;
            }

            return first;
        }

        static void PlateSampleAxes(Transform plate, out Vector3 right, out Vector3 up, out float halfW, out float halfH)
        {
            right = plate != null ? plate.right : Vector3.right;
            up = plate != null ? plate.up : Vector3.up;
            float width = plate != null ? Mathf.Abs(plate.lossyScale.x) : 0.18f;
            float height = plate != null ? Mathf.Abs(plate.lossyScale.y) : 0.04f;
            halfW = Mathf.Max(0.018f, width * 0.42f);
            halfH = Mathf.Max(0.006f, height * 0.36f);
        }

        static void SweepBlockedSignProps()
        {
            SignSightRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            string[] signs =
            {
                "DAVE & DORI", "ROBERT", "SHARON", "ALAN HARVEY", "JOHN HARVEY", "KAREN & MIKE", "DENISE",
                "HARVEY Sign", "BROOKS Entrance", "MAGUIRE Sign", "Live Laugh Love Sign"
            };

            foreach (string signName in signs)
            {
                var sign = GameObject.Find(signName);
                if (sign == null)
                    continue;

                Transform plate = sign.transform.Find("Name Plate")
                    ?? sign.transform.Find("Board")
                    ?? sign.transform.Find("BROOKS Plaque")
                    ?? sign.transform;
                Vector3 toStreet = StreetDirection(sign.transform.position, sign.transform.forward);
                Vector3 eye = StreetEye(plate.position, toStreet);

                for (int attempt = 0; attempt < 8; attempt++)
                {
                    Transform blocker = FirstPlateBlocker(eye, plate, sign.transform);
                    if (blocker == null)
                        break;

                    Transform mover = MovableRoot(blocker);
                    if (mover == null)
                        break;

                    Vector3 side = Vector3.Cross(Vector3.up, toStreet).normalized;
                    if (Vector3.Dot(mover.position - sign.transform.position, side) < 0f)
                        side = -side;
                    mover.position += side * 0.12f + toStreet * 0.02f;
                    if (mover.name.Contains("Tree") || mover.name.Contains("Palm"))
                        SeatTree(mover);
                    else
                        SeatOnSnow(mover.gameObject, 0.03f);
                }
            }

            SignSightRenderers = null;
        }

        static void ClearSignForeground()
        {
            RestoreTexasFlagBesideRanch();
            ParkPathLampOffSign("Brooks Path Lamp", "David and Dori Retreat", "DAVE & DORI", 0.34f);
            ParkPathLampOffSign("Harvey Path Lamp", "Alan Harvey Residence", "ALAN HARVEY", -0.34f);
            ParkPathLampOffSign("Maguire Path Lamp", "Karen and Mike Ranch", "KAREN & MIKE", -0.38f);
            ParkPathLampOffSign("Denise Path Lamp", "Denise Brooks Residence", "DENISE", -0.36f);
            PlaceDeniseLettersAside();
            SweepBlockedSignProps();
            ClearLampsFromSignViews();
        }

        static void PullDeniseSignOutFromPorch()
        {
            var sign = GameObject.Find("DENISE");
            var home = GameObject.Find("Denise Brooks Residence");
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            if (sign == null || home == null || village == null || square == null)
                return;

            Vector3 homeFlat = home.transform.position;
            homeFlat.y = 0f;
            Vector3 squareFlat = square.transform.position;
            squareFlat.y = 0f;
            Vector3 radial = homeFlat - squareFlat;
            radial.y = 0f;
            if (radial.sqrMagnitude < 0.0001f)
                radial = Vector3.back;
            radial.Normalize();
            Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;
            float scale = Mathf.Max(0.01f, village.transform.lossyScale.x);
            float curb = (VillageNeighborhoodBuild.StreetRadius + VillageNeighborhoodBuild.StreetWidth * 0.5f) * scale + 0.020f;

            Vector3 candidate = squareFlat + radial * curb + tangent * -0.16f;
            Vector3 local = village.transform.InverseTransformPoint(candidate);
            local.y = VillageMeshKit.SnowHeight(local.x, local.z);
            candidate = village.transform.TransformPoint(local);
            sign.transform.position = candidate;
            sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
            FacePlantedSign(sign);
            LastTreeClear += "DENISE pulled to curb pos=" + sign.transform.position.ToString("F3") + "\n";
        }

        static void ClearTreeOffSign(string signName)
        {
            var sign = GameObject.Find(signName);
            if (sign == null)
                return;

            Transform plate = sign.transform.Find("Name Plate") ?? sign.transform;
            Vector3 toStreet = StreetDirection(sign.transform.position, sign.transform.forward);
            Vector3 side = Vector3.Cross(Vector3.up, toStreet).normalized;
            Transform nearest = null;
            float best = 0.22f;

            best = 0.42f;
            foreach (var root in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                if (root == null)
                    continue;
                string n = root.name;
                bool tree = n.StartsWith("Evergreen") || n.Contains("Palm") || n.Contains("Shrub") || n.Contains("Hedge");
                if (!tree)
                    continue;
                if (n.Contains("Contact") || n.Contains("Edge"))
                    continue;
                if (root.parent != null && (root.parent.name.Contains("Palm") || root.parent.name.Contains("Shrub")
                    || root.parent.name.StartsWith("Evergreen") || root.parent.name.Contains("Hedge")))
                    continue;

                Vector3 delta = root.position - plate.position;
                delta.y = 0f;
                float dist = delta.magnitude;
                if (dist < best)
                {
                    best = dist;
                    nearest = root;
                }
            }

            if (nearest == null)
            {
                LastTreeClear = "DENISE tree clear: none within 0.42\n";
                return;
            }

            LastTreeClear = "DENISE tree clear: " + nearest.name + " d=" + best.ToString("F3") + " pos=" + nearest.position.ToString("F3") + "\n";
            Vector3 away = nearest.position - sign.transform.position;
            away.y = 0f;
            if (away.sqrMagnitude < 0.0001f)
                away = side;
            away.Normalize();
            nearest.position += away * 0.28f + side * 0.10f;
            if (nearest.name.Contains("Shrub"))
                SeatOnSnow(nearest.gameObject, 0.03f);
            else
                SeatTree(nearest);
        }

        static void ForceOpenHomeSigns()
        {
            SignSightRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            PlaceHomeSignOnOpenCurb("DAVE & DORI", "David and Dori Retreat", 0.24f);
            PlaceHomeSignOnOpenCurb("ROBERT", "Robert Residence", -0.18f);
            PlaceHomeSignOnOpenCurb("SHARON", "Sharon Hawaiian Residence", 0.34f);
            PlaceHomeSignOnOpenCurb("ALAN HARVEY", "Alan Harvey Residence", -0.26f);
            PlaceHomeSignOnOpenCurb("JOHN HARVEY", "John Harvey Residence", -0.24f);
            PlaceHomeSignOnOpenCurb("KAREN & MIKE", "Karen and Mike Ranch", 0.22f);
            PlaceHomeSignOnOpenCurb("DENISE", "Denise Brooks Residence", -0.28f);
            NudgeAway("Denise Palm A", "DENISE", 0.28f);
            NudgeAway("Denise Palm B", "DENISE", 0.28f);
            NudgeAway("Ranch Shrub", "DENISE", 0.24f);
            SignSightRenderers = null;
        }

        static void PlaceHomeSignOnOpenCurb(string signName, string homeName, float side)
        {
            var sign = GameObject.Find(signName);
            var home = GameObject.Find(homeName);
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            if (sign == null || home == null || village == null || square == null)
                return;

            Vector3 homeFlat = home.transform.position;
            homeFlat.y = 0f;
            Vector3 squareFlat = square.transform.position;
            squareFlat.y = 0f;
            Vector3 radial = homeFlat - squareFlat;
            radial.y = 0f;
            if (radial.sqrMagnitude < 0.0001f)
                radial = -home.transform.forward;
            radial.Normalize();
            Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;
            float scale = Mathf.Max(0.01f, village.transform.lossyScale.x);
            float curb = (VillageNeighborhoodBuild.StreetRadius + VillageNeighborhoodBuild.StreetWidth * 0.5f) * scale + 0.028f;

            Vector3 best = sign.transform.position;
            int bestBlocked = 999;
            float[] sides = { side, -side, side + 0.08f, -side - 0.08f, side + 0.16f, -side - 0.16f, 0.12f, -0.12f };
            for (int i = 0; i < sides.Length; i++)
            {
                Vector3 candidate = squareFlat + radial * curb + tangent * sides[i];
                Vector3 local = village.transform.InverseTransformPoint(candidate);
                local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                candidate = village.transform.TransformPoint(local);
                if (OverlapsOtherSign(signName, candidate, 0.18f))
                    continue;

                sign.transform.position = candidate;
                sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                FacePlantedSign(sign);
                int blocked = CountSignBlocks(sign);
                if (blocked < bestBlocked)
                {
                    bestBlocked = blocked;
                    best = candidate;
                }

                if (blocked == 0)
                {
                    best = candidate;
                    break;
                }
            }

            sign.transform.position = best;
            sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
            FacePlantedSign(sign);
        }

        static void RestoreTexasFlagBesideRanch()
        {
            var flag = GameObject.Find("Texas Flag Pole");
            var ranch = GameObject.Find("Karen and Mike Ranch");
            var village = GameObject.Find("Village");
            if (flag == null || ranch == null || village == null)
                return;

            Vector3 outward = -ranch.transform.forward;
            outward.y = 0f;
            if (outward.sqrMagnitude < 0.0001f)
                outward = Vector3.right;
            outward.Normalize();
            Vector3 right = ranch.transform.right;
            right.y = 0f;
            right.Normalize();

            Vector3 world = ranch.transform.position + outward * 0.30f + right * 0.28f;
            Vector3 local = village.transform.InverseTransformPoint(world);
            local.y = VillageMeshKit.SnowHeight(local.x, local.z);
            flag.transform.position = village.transform.TransformPoint(local);
        }

        static void ParkPathLampOffSign(string lampName, string homeName, string signName, float side)
        {
            var lamp = GameObject.Find(lampName);
            var home = GameObject.Find(homeName);
            var sign = GameObject.Find(signName);
            var village = GameObject.Find("Village");
            if (lamp == null || home == null || village == null)
                return;

            Vector3 outward = -home.transform.forward;
            outward.y = 0f;
            if (outward.sqrMagnitude < 0.0001f)
                outward = Vector3.back;
            outward.Normalize();
            Vector3 right = home.transform.right;
            right.y = 0f;
            right.Normalize();

            if (sign != null)
            {
                float signSide = Vector3.Dot(sign.transform.position - home.transform.position, right);
                if (Mathf.Sign(side) == Mathf.Sign(signSide) && Mathf.Abs(signSide) > 0.04f)
                    side = -side;
            }

            Vector3 world = home.transform.position + outward * 0.02f + right * (Mathf.Sign(side) * 0.42f);
            Vector3 local = village.transform.InverseTransformPoint(world);
            local.y = VillageMeshKit.FootprintY(local.x, local.z, 0.04f);
            lamp.transform.position = village.transform.TransformPoint(local);
        }

        static readonly string[] SignViewNames =
        {
            "DAVE & DORI", "ROBERT", "SHARON", "ALAN HARVEY", "JOHN HARVEY", "KAREN & MIKE", "DENISE",
            "HARVEY Sign", "BROOKS Entrance", "MAGUIRE Sign", "Live Laugh Love Sign"
        };

        static readonly string[] StreetLampNames =
        {
            "Loop Lamp 0", "Loop Lamp 1", "Loop Lamp 2", "Loop Lamp 3", "Loop Lamp 4", "Loop Lamp 5", "Loop Lamp 6",
            "Road Lamp Brooks", "Road Lamp Harvey", "Road Lamp Maguire"
        };

        static readonly string[] YardLampNames =
        {
            "Brooks Path Lamp", "Harvey Path Lamp", "Maguire Path Lamp", "Denise Path Lamp",
            "Park Lamp W", "Park Lamp E", "Square Lamp SW", "Square Lamp SE", "Square Lamp NW", "Square Lamp NE"
        };

        static void ClearLampsFromSignViews()
        {
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            if (village == null || square == null)
                return;

            float[] gaps = SignGapAngles(village, square);
            for (int i = 0; i < StreetLampNames.Length; i++)
            {
                float angle = gaps[i % gaps.Length];
                if (i >= gaps.Length)
                    angle += 8f * (i / gaps.Length);
                PlaceStreetLampOnGap(StreetLampNames[i], angle, village);
            }

            for (int pass = 0; pass < 4; pass++)
            {
                bool moved = false;
                foreach (string lampName in StreetLampNames)
                    moved |= SlideLampOutOfSignViews(lampName, village, square, true);
                foreach (string lampName in YardLampNames)
                    moved |= SlideLampOutOfSignViews(lampName, village, square, false);
                if (!moved)
                    break;
            }
        }

        static float[] SignGapAngles(GameObject village, GameObject square)
        {
            var angles = new System.Collections.Generic.List<float>();
            foreach (string signName in SignViewNames)
            {
                var sign = GameObject.Find(signName);
                if (sign == null)
                    continue;
                Vector3 local = village.transform.InverseTransformPoint(sign.transform.position);
                angles.Add(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg);
            }

            if (angles.Count == 0)
                return new[] { 37f, 88f, 149f, 206f, 250f, 306f, 352f, 20f, 70f, 170f };

            angles.Sort();
            const float minClear = 16f;
            const float minGap = 30f;
            var safe = new System.Collections.Generic.List<float>();
            var wide = new System.Collections.Generic.List<Vector2>();
            for (int i = 0; i < angles.Count; i++)
            {
                float a = angles[i];
                float b = i + 1 < angles.Count ? angles[i + 1] : angles[0] + 360f;
                float width = b - a;
                if (width < minGap)
                    continue;
                wide.Add(new Vector2(a, b));
            }

            wide.Sort((left, right) => (right.y - right.x).CompareTo(left.y - left.x));
            foreach (Vector2 gap in wide)
            {
                float width = gap.y - gap.x;
                float usable = Mathf.Max(0f, width - minClear * 2f);
                int slots = Mathf.Max(1, Mathf.FloorToInt(usable / 18f));
                for (int slot = 0; slot < slots; slot++)
                {
                    float t = (slot + 0.5f) / slots;
                    safe.Add(Mathf.Repeat(gap.x + minClear + usable * t, 360f));
                }
            }

            if (safe.Count == 0)
            {
                for (int i = 0; i < angles.Count; i++)
                {
                    float a = angles[i];
                    float b = i + 1 < angles.Count ? angles[i + 1] : angles[0] + 360f;
                    safe.Add(Mathf.Repeat((a + b) * 0.5f, 360f));
                }
            }

            return safe.ToArray();
        }

        static void PlaceStreetLampOnGap(string lampName, float angleDeg, GameObject village)
        {
            var lamp = GameObject.Find(lampName);
            if (lamp == null || village == null)
                return;

            float rad = angleDeg * Mathf.Deg2Rad;
            float radius = VillageNeighborhoodBuild.StreetRadius - 0.168f;
            Vector3 local = new Vector3(Mathf.Sin(rad) * radius, 0f, Mathf.Cos(rad) * radius);
            local.y = VillageMeshKit.FootprintY(local.x, local.z, 0.04f);
            lamp.transform.position = village.transform.TransformPoint(local);
        }

        static bool SlideLampOutOfSignViews(string lampName, GameObject village, GameObject square, bool streetLamp)
        {
            var lamp = GameObject.Find(lampName);
            if (lamp == null)
                return false;

            bool moved = false;
            for (int attempt = 0; attempt < 14; attempt++)
            {
                string blockingSign = LampBlockingSign(lamp.transform, village, square);
                if (blockingSign == null)
                    return moved;

                var sign = GameObject.Find(blockingSign);
                if (sign == null)
                    return moved;

                Vector3 lampLocal = village.transform.InverseTransformPoint(lamp.transform.position);
                Vector3 signLocal = village.transform.InverseTransformPoint(sign.transform.position);
                float lampAngle = Mathf.Atan2(lampLocal.x, lampLocal.z) * Mathf.Rad2Deg;
                float signAngle = Mathf.Atan2(signLocal.x, signLocal.z) * Mathf.Rad2Deg;
                float delta = Mathf.DeltaAngle(signAngle, lampAngle);
                float step = streetLamp ? 14f : 10f;
                float nextAngle = lampAngle + (delta >= 0f ? step : -step);
                if (streetLamp)
                    PlaceStreetLampOnGap(lampName, nextAngle, village);
                else
                {
                    Vector3 side = Vector3.Cross(Vector3.up, sign.transform.position - square.transform.position).normalized;
                    if (Vector3.Dot(lamp.transform.position - sign.transform.position, side) < 0f)
                        side = -side;
                    lamp.transform.position += side * 0.08f;
                    SeatOnSnow(lamp, 0.03f);
                    Vector3 yardLocal = village.transform.InverseTransformPoint(lamp.transform.position);
                    float yardR = new Vector2(yardLocal.x, yardLocal.z).magnitude;
                    if (yardR > 1.05f || yardR < 0.28f)
                    {
                        yardLocal.x *= Mathf.Clamp(yardR, 0.36f, 0.96f) / Mathf.Max(0.001f, yardR);
                        yardLocal.z *= Mathf.Clamp(yardR, 0.36f, 0.96f) / Mathf.Max(0.001f, yardR);
                        yardLocal.y = VillageMeshKit.FootprintY(yardLocal.x, yardLocal.z, 0.04f);
                        lamp.transform.position = village.transform.TransformPoint(yardLocal);
                    }
                }

                moved = true;
            }

            return moved;
        }

        static bool LampBlockingSignName(string lampName, string signName, GameObject village, GameObject square)
        {
            var lamp = GameObject.Find(lampName);
            if (lamp == null)
                return false;

            return LampBlockingSign(lamp.transform, village, square) == signName;
        }

        static string LampBlockingSign(Transform lamp, GameObject village, GameObject square)
        {
            foreach (string signName in SignViewNames)
            {
                var sign = GameObject.Find(signName);
                if (sign == null)
                    continue;

                Transform plate = sign.transform.Find("Name Plate")
                    ?? sign.transform.Find("Board")
                    ?? sign.transform.Find("BROOKS Plaque")
                    ?? sign.transform;
                Vector3 toStreet = StreetDirection(sign.transform.position, sign.transform.forward);
                Vector3 eye = StreetEye(plate.position, toStreet);
                Vector3 lampPos = lamp.position;
                lampPos.y = plate.position.y;

                Vector3 toPlate = plate.position - eye;
                toPlate.y = 0f;
                Vector3 toLamp = lampPos - eye;
                toLamp.y = 0f;
                float plateDist = toPlate.magnitude;
                if (plateDist < 0.02f)
                    continue;

                float along = Vector3.Dot(toLamp, toPlate.normalized);
                Vector3 lateral = toLamp - toPlate.normalized * along;
                bool inFrontOfPlate = along > -0.04f && along < plateDist + 0.10f && lateral.magnitude < 0.18f;
                bool besideCamera = toLamp.magnitude < 0.22f;
                Vector3 lampLocal = village.transform.InverseTransformPoint(lamp.position);
                Vector3 signLocal = village.transform.InverseTransformPoint(sign.transform.position);
                float angleDelta = Mathf.Abs(Mathf.DeltaAngle(
                    Mathf.Atan2(lampLocal.x, lampLocal.z) * Mathf.Rad2Deg,
                    Mathf.Atan2(signLocal.x, signLocal.z) * Mathf.Rad2Deg));
                Vector3 lampFlat = lamp.position;
                lampFlat.y = 0f;
                Vector3 signFlat = sign.transform.position;
                signFlat.y = 0f;
                bool nearSignAngle = angleDelta < 11f && Vector3.Distance(lampFlat, signFlat) < 0.52f;
                if (inFrontOfPlate || besideCamera || nearSignAngle)
                    return signName;
            }

            return null;
        }

        static void OpenSignViews()
        {
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            if (village == null || square == null)
                return;

            SignSightRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            SeparateStreetLamps();
            PullParkLampOffCurb("Square Lamp NE", village);

            foreach (string signName in SignViewNames)
                OpenOneSignView(signName, village, square);

            SweepBlockedSignProps();
            ClearTreeOffSign("DENISE");
            NudgeAway("Snowman John", "JOHN HARVEY", 0.28f);
            NudgeAway("Snowman Alan", "ALAN HARVEY", 0.26f);
            NudgeAway("Snowman Alan", "HARVEY Sign", 0.26f);
            NudgeAway("Snowman David", "DAVE & DORI", 0.26f);
            NudgeAway("Snowman David", "BROOKS Entrance", 0.26f);
            NudgeAway("Denise Hedge A", "DENISE", 0.30f);
            NudgeAway("Denise Hedge B", "DENISE", 0.30f);
            NudgeAway("Denise Palm A", "DENISE", 0.32f);
            NudgeAway("Denise Palm B", "DENISE", 0.32f);

            foreach (string signName in SignViewNames)
                OpenOneSignView(signName, village, square);

            SignSightRenderers = null;
        }

        static void SeparateStreetLamps()
        {
            var village = GameObject.Find("Village");
            if (village == null)
                return;

            for (int pass = 0; pass < 6; pass++)
            {
                for (int i = 0; i < StreetLampNames.Length; i++)
                {
                    var a = GameObject.Find(StreetLampNames[i]);
                    if (a == null)
                        continue;
                    Vector3 aLocal = village.transform.InverseTransformPoint(a.transform.position);
                    float aAng = Mathf.Atan2(aLocal.x, aLocal.z) * Mathf.Rad2Deg;
                    for (int j = i + 1; j < StreetLampNames.Length; j++)
                    {
                        var b = GameObject.Find(StreetLampNames[j]);
                        if (b == null)
                            continue;
                        Vector3 bLocal = village.transform.InverseTransformPoint(b.transform.position);
                        float bAng = Mathf.Atan2(bLocal.x, bLocal.z) * Mathf.Rad2Deg;
                        if (Mathf.Abs(Mathf.DeltaAngle(aAng, bAng)) >= 12f)
                            continue;
                        PlaceStreetLampOnGap(StreetLampNames[j], bAng + 14f, village);
                    }
                }
            }
        }

        static void PullParkLampOffCurb(string lampName, GameObject village)
        {
            var lamp = GameObject.Find(lampName);
            if (lamp == null || village == null)
                return;

            Vector3 local = village.transform.InverseTransformPoint(lamp.transform.position);
            float radius = new Vector2(local.x, local.z).magnitude;
            if (radius < 0.56f)
                return;

            float angle = Mathf.Atan2(local.x, local.z);
            local.x = Mathf.Sin(angle) * 0.40f;
            local.z = Mathf.Cos(angle) * 0.40f;
            local.y = VillageMeshKit.FootprintY(local.x, local.z, 0.04f);
            lamp.transform.position = village.transform.TransformPoint(local);
        }

        static void OpenOneSignView(string signName, GameObject village, GameObject square)
        {
            if (signName == "Live Laugh Love Sign")
            {
                PlantDeniseYardSign(village, square);
                return;
            }

            var sign = GameObject.Find(signName);
            if (sign == null)
                return;

            Transform plate = sign.transform.Find("Name Plate")
                ?? sign.transform.Find("Board")
                ?? sign.transform.Find("BROOKS Plaque")
                ?? sign.transform;
            if (PlateViewClear(plate, sign.transform))
                return;

            Vector3 squareFlat = square.transform.position;
            squareFlat.y = 0f;
            Vector3 radial = HomeRadial(signName, squareFlat, sign.transform.position);
            Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;
            float scale = Mathf.Max(0.01f, village.transform.lossyScale.x);
            float curb = (VillageNeighborhoodBuild.StreetRadius + VillageNeighborhoodBuild.StreetWidth * 0.5f) * scale + 0.030f;

            Vector3 best = sign.transform.position;
            int bestBlocked = CountPlateViewBlocks(plate, sign.transform);
            float bestScore = float.MaxValue;
            for (int ri = 0; ri < 4; ri++)
            {
                float radius = curb + ri * 0.014f;
                for (int si = -12; si <= 12; si++)
                {
                    Vector3 candidate = squareFlat + radial * radius + tangent * (si * 0.026f);
                    Vector3 local = village.transform.InverseTransformPoint(candidate);
                    local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                    candidate = village.transform.TransformPoint(local);
                    if (OverlapsOtherSign(signName, candidate, 0.18f))
                        continue;

                    sign.transform.position = candidate;
                    sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                    FacePlantedSign(sign);
                    int blocked = CountPlateViewBlocks(plate, sign.transform);
                    float score = blocked * 10f + Mathf.Abs(si) * 0.2f + ri * 0.05f;
                    if (blocked < bestBlocked || (blocked == bestBlocked && score < bestScore))
                    {
                        bestBlocked = blocked;
                        bestScore = score;
                        best = candidate;
                    }

                    if (blocked == 0)
                    {
                        best = candidate;
                        ri = 99;
                        break;
                    }
                }
            }

            sign.transform.position = best;
            sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
            FacePlantedSign(sign);
        }

        static bool PlateViewClear(Transform plate, Transform ignore)
        {
            return CountPlateViewBlocks(plate, ignore) == 0;
        }

        static int CountPlateViewBlocks(Transform plate, Transform ignore)
        {
            if (plate == null)
                return 4;

            Vector3 visible = StreetDirection(plate.position, -plate.forward);
            Vector3 side = Vector3.Cross(Vector3.up, visible).normalized;
            Vector3 eye = StreetEye(plate.position, visible);
            int blocked = 0;
            Vector3[] eyes = { eye, eye + side * 0.10f, eye - side * 0.10f, eye + side * 0.18f, eye - side * 0.18f };
            for (int i = 0; i < eyes.Length; i++)
            {
                if (FirstPlateBlocker(eyes[i], plate, ignore) != null)
                    blocked++;
            }

            if (ignore != null && ignore.name == "SHARON" && SignBehindHomePorch(ignore.gameObject, plate))
                blocked += 4;

            return blocked;
        }

        static bool SignBehindHomePorch(GameObject sign, Transform plate)
        {
            if (sign == null)
                return false;

            string homeName = HomeNameForSign(sign.name);
            var home = string.IsNullOrEmpty(homeName) ? null : GameObject.Find(homeName);
            var square = GameObject.Find("Village Square");
            if (home == null || square == null)
                return false;

            Vector3 squareFlat = square.transform.position;
            squareFlat.y = 0f;
            float porchR = HomeStreetFrontRadius(home, squareFlat, plate != null ? plate.position.y - 0.04f : sign.transform.position.y + 0.04f);
            if (porchR >= float.MaxValue * 0.5f)
                return false;

            Vector3 signFlat = (plate != null ? plate.position : sign.transform.position);
            signFlat.y = 0f;
            float signR = Vector3.Distance(signFlat, squareFlat);
            Vector3 homeFlat = home.transform.position;
            homeFlat.y = 0f;
            Vector3 radial = homeFlat - squareFlat;
            radial.y = 0f;
            if (radial.sqrMagnitude < 0.0001f)
                radial = Vector3.forward;
            radial.Normalize();
            Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;
            float halfWidth = HomePorchHalfWidth(home, squareFlat, radial, plate != null ? plate.position.y - 0.04f : sign.transform.position.y + 0.04f);
            float lateral = Mathf.Abs(Vector3.Dot(signFlat - homeFlat, tangent));
            if (lateral > halfWidth + 0.08f)
                return false;

            return signR > porchR - 0.016f;
        }

        static string HomeNameForSign(string signName)
        {
            if (signName == "DAVE & DORI" || signName == "BROOKS Entrance")
                return "David and Dori Retreat";
            if (signName == "ROBERT")
                return "Robert Residence";
            if (signName == "SHARON")
                return "Sharon Hawaiian Residence";
            if (signName == "ALAN HARVEY" || signName == "HARVEY Sign")
                return "Alan Harvey Residence";
            if (signName == "JOHN HARVEY")
                return "John Harvey Residence";
            if (signName == "KAREN & MIKE" || signName == "MAGUIRE Sign")
                return "Karen and Mike Ranch";
            if (signName == "DENISE" || signName == "Live Laugh Love Sign")
                return "Denise Brooks Residence";
            return null;
        }

        static bool IsPorchStructure(Renderer renderer)
        {
            if (renderer == null)
                return false;

            string n = renderer.gameObject.name;
            if (n.Contains("Palm") || n.Contains("Leaf") || n.Contains("Flower") || n.Contains("Garland")
                || n.Contains("Snow") || n.Contains("Tree") || n.Contains("Shrub") || n.Contains("Light")
                || n.Contains("Book") || n.Contains("Rug") || n.Contains("Glass") || n.Contains("Wreath")
                || n.Contains("Lantern") || n.Contains("Ornament"))
                return false;

            return n.Contains("Post") || n.Contains("Fascia") || n.Contains("Roof") || n.Contains("Deck")
                || n.Contains("Soffit") || n.Contains("Porch") || n.Contains("Lanai") || n.Contains("Rail")
                || n.Contains("Column") || n.Contains("Koa") || n.Contains("Timber") || n.Contains("Stone")
                || n.Contains("Wall") || n.Contains("Trim");
        }

        static float HomeStreetFrontRadius(GameObject home, Vector3 squareFlat, float minY)
        {
            Vector3 homeFlat = home.transform.position;
            homeFlat.y = 0f;
            Vector3 toStreet = squareFlat - homeFlat;
            toStreet.y = 0f;
            if (toStreet.sqrMagnitude < 0.0001f)
                return float.MaxValue;
            toStreet.Normalize();

            float homeR = Vector3.Distance(homeFlat, squareFlat);
            float streetReach = 0f;
            foreach (var renderer in home.GetComponentsInChildren<Renderer>())
            {
                if (renderer == null || !renderer.enabled)
                    continue;
                if (!IsPorchStructure(renderer))
                    continue;
                if (renderer.bounds.max.y < minY)
                    continue;

                Vector3 center = renderer.bounds.center;
                center.y = 0f;
                if (Vector3.Distance(center, homeFlat) > 1.15f)
                    continue;

                Vector3[] corners = OrientedWorldCorners(renderer);
                for (int i = 0; i < corners.Length; i++)
                {
                    Vector3 flat = corners[i];
                    flat.y = 0f;
                    float reach = Vector3.Dot(flat - homeFlat, toStreet);
                    if (reach > streetReach)
                        streetReach = reach;
                }
            }

            return homeR - streetReach;
        }

        static Vector3[] OrientedWorldCorners(Renderer renderer)
        {
            var filter = renderer.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null)
            {
                Bounds bounds = renderer.bounds;
                return new[]
                {
                    new Vector3(bounds.min.x, bounds.min.y, bounds.min.z),
                    new Vector3(bounds.min.x, bounds.min.y, bounds.max.z),
                    new Vector3(bounds.min.x, bounds.max.y, bounds.min.z),
                    new Vector3(bounds.min.x, bounds.max.y, bounds.max.z),
                    new Vector3(bounds.max.x, bounds.min.y, bounds.min.z),
                    new Vector3(bounds.max.x, bounds.min.y, bounds.max.z),
                    new Vector3(bounds.max.x, bounds.max.y, bounds.min.z),
                    new Vector3(bounds.max.x, bounds.max.y, bounds.max.z)
                };
            }

            Bounds local = filter.sharedMesh.bounds;
            Matrix4x4 matrix = renderer.transform.localToWorldMatrix;
            Vector3[] corners = new Vector3[8];
            int index = 0;
            for (int ix = -1; ix <= 1; ix += 2)
            {
                for (int iy = -1; iy <= 1; iy += 2)
                {
                    for (int iz = -1; iz <= 1; iz += 2)
                    {
                        Vector3 localCorner = local.center + Vector3.Scale(local.extents, new Vector3(ix, iy, iz));
                        corners[index++] = matrix.MultiplyPoint3x4(localCorner);
                    }
                }
            }

            return corners;
        }

        static float HomePorchHalfWidth(GameObject home, Vector3 squareFlat, Vector3 radial, float minY)
        {
            Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;
            Vector3 homeFlat = home.transform.position;
            homeFlat.y = 0f;
            float half = 0.12f;
            foreach (var renderer in home.GetComponentsInChildren<Renderer>())
            {
                if (renderer == null || !renderer.enabled)
                    continue;
                if (!IsPorchStructure(renderer))
                    continue;
                if (renderer.bounds.max.y < minY)
                    continue;

                Vector3 center = renderer.bounds.center;
                center.y = 0f;
                if (Vector3.Distance(center, homeFlat) > 1.15f)
                    continue;

                Vector3[] corners = OrientedWorldCorners(renderer);
                for (int i = 0; i < corners.Length; i++)
                {
                    Vector3 flat = corners[i];
                    flat.y = 0f;
                    float lateral = Mathf.Abs(Vector3.Dot(flat - homeFlat, tangent));
                    if (lateral > half)
                        half = lateral;
                }
            }

            return half;
        }

        static void PullHomeSignsInFrontOfPorches()
        {
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            if (village == null || square == null)
                return;

            SignSightRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            float scale = Mathf.Max(0.01f, village.transform.lossyScale.x);
            float outerCurb = (VillageNeighborhoodBuild.StreetRadius + VillageNeighborhoodBuild.StreetWidth * 0.5f) * scale;
            float walkR = (VillageNeighborhoodBuild.StreetRadius - VillageNeighborhoodBuild.StreetWidth * 0.12f) * scale;
            Vector3 squareFlat = square.transform.position;
            squareFlat.y = 0f;

            string[] homes =
            {
                "SHARON"
            };

            foreach (string signName in homes)
            {
                var sign = GameObject.Find(signName);
                if (sign == null)
                    continue;

                Transform plate = sign.transform.Find("Name Plate") ?? sign.transform;
                Transform backPlate = sign.transform.Find("Name Plate Back");
                int startBack = backPlate != null ? CountBackPlateBlocks(backPlate, sign.transform) : 0;
                if (!SignBehindHomePorch(sign, plate) && CountPlateViewBlocks(plate, sign.transform) == 0 && startBack == 0)
                    continue;

                string homeName = HomeNameForSign(signName);
                var home = string.IsNullOrEmpty(homeName) ? null : GameObject.Find(homeName);
                if (home == null)
                    continue;

                Vector3 radial = HomeRadial(signName, squareFlat, sign.transform.position);
                Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;
                float minY = plate.position.y - 0.04f;
                float porchR = HomeStreetFrontRadius(home, squareFlat, minY);
                float halfWidth = HomePorchHalfWidth(home, squareFlat, radial, minY);
                float curbR = outerCurb - 0.006f;
                float clearR = Mathf.Min(curbR, porchR - 0.034f);
                if (clearR < walkR - 0.02f)
                    clearR = Mathf.Max(walkR - 0.02f, porchR - 0.034f);

                float[] sides =
                {
                    0f,
                    -(halfWidth + 0.12f), halfWidth + 0.12f,
                    -(halfWidth + 0.18f), halfWidth + 0.18f,
                    -(halfWidth + 0.26f), halfWidth + 0.26f,
                    -0.22f, 0.22f, -0.34f, 0.34f
                };
                if (signName == "SHARON")
                {
                    sides = new[]
                    {
                        -(halfWidth + 0.12f), halfWidth + 0.12f,
                        -(halfWidth + 0.18f), halfWidth + 0.18f,
                        -(halfWidth + 0.26f), halfWidth + 0.26f,
                        -0.34f, 0.34f, -0.46f, 0.46f, 0f
                    };
                }

                Vector3 best = sign.transform.position;
                int bestBlocked = CountPlateViewBlocks(plate, sign.transform) + (SignBehindHomePorch(sign, plate) ? 8 : 0);
                float bestScore = float.MaxValue;
                bool foundClear = false;
                float[] radii = { curbR, Mathf.Min(curbR, porchR - 0.028f), clearR, Mathf.Max(walkR + 0.02f, porchR - 0.040f), 0.54f, 0.50f, 0.46f };

                for (int ri = 0; ri < radii.Length && !foundClear; ri++)
                {
                    float radius = radii[ri];
                    for (int i = 0; i < sides.Length; i++)
                    {
                        Vector3 candidate = squareFlat + radial * radius + tangent * sides[i];
                        Vector3 local = village.transform.InverseTransformPoint(candidate);
                        local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                        candidate = village.transform.TransformPoint(local);
                        if (OverlapsOtherSign(signName, candidate, 0.16f))
                        {
                            LastTreeClear += signName + " skip overlap side=" + sides[i].ToString("F2") + " r=" + radius.ToString("F3") + "\n";
                            continue;
                        }

                        sign.transform.position = candidate;
                        sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                        FacePlantedSign(sign);
                        bool behind = SignBehindHomePorch(sign, plate);
                        int blocked = CountPlateViewBlocks(plate, sign.transform);
                        int backBlocked = backPlate != null ? CountBackPlateBlocks(backPlate, sign.transform) : 0;
                        Vector3 visible = StreetDirection(plate.position, -plate.forward);
                        Transform frontHit = FirstPlateBlocker(StreetEye(plate.position, visible), plate, sign.transform);
                        Vector3 backVisible = -StreetDirection(backPlate != null ? backPlate.position : plate.position, plate.forward);
                        Vector3 backEye = (backPlate != null ? backPlate.position : plate.position) + backVisible * 0.12f;
                        Transform backHit = backPlate != null ? FirstPlateBlocker(backEye, backPlate, sign.transform) : null;
                        LastTreeClear += signName + " try side=" + sides[i].ToString("F2")
                            + " r=" + radius.ToString("F3")
                            + " behind=" + behind
                            + " front=" + blocked
                            + " back=" + backBlocked
                            + " frontBy=" + (frontHit != null ? frontHit.name : "none")
                            + " backBy=" + (backHit != null ? backHit.name : "none") + "\n";
                        float score = blocked * 12f + backBlocked * 10f + (behind ? 40f : 0f) + Mathf.Abs(sides[i]) * 0.20f + ri * 0.8f;
                        if (score < bestScore)
                        {
                            bestScore = score;
                            bestBlocked = blocked;
                            best = candidate;
                        }

                        if (!behind && blocked == 0 && backBlocked == 0)
                        {
                            best = candidate;
                            foundClear = true;
                            break;
                        }
                    }
                }

                sign.transform.position = best;
                sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                FacePlantedSign(sign);
                Vector3 endBackVisible = -StreetDirection(backPlate != null ? backPlate.position : plate.position, plate.forward);
                Vector3 endBackEye = (backPlate != null ? backPlate.position : plate.position) + endBackVisible * 0.12f;
                Transform endBackHit = backPlate != null ? FirstPlateBlocker(endBackEye, backPlate, sign.transform) : null;
                LastTreeClear += signName + " porchPull porchR=" + porchR.ToString("F3")
                    + " halfW=" + halfWidth.ToString("F3")
                    + " behind=" + SignBehindHomePorch(sign, plate)
                    + " blocked=" + CountPlateViewBlocks(plate, sign.transform)
                    + " back=" + (backPlate != null ? CountBackPlateBlocks(backPlate, sign.transform) : 0)
                    + " backBy=" + (endBackHit != null ? endBackHit.name : "none")
                    + " pos=" + sign.transform.position.ToString("F3") + "\n";
            }

            SignSightRenderers = null;
        }

        static void PullBlockedBackSignsTowardStreet(string signName)
        {
            var sign = GameObject.Find(signName);
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            if (sign == null || village == null || square == null)
                return;

            Transform plate = sign.transform.Find("Name Plate") ?? sign.transform;
            Transform back = sign.transform.Find("Name Plate Back");
            if (back == null || CountBackPlateBlocks(back, sign.transform) == 0)
                return;

            Vector3 original = sign.transform.position;
            Vector3 squareFlat = square.transform.position;
            squareFlat.y = 0f;
            Vector3 radial = sign.transform.position - squareFlat;
            radial.y = 0f;
            if (radial.sqrMagnitude < 0.0001f)
                return;
            float radius = radial.magnitude;
            radial.Normalize();
            Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;
            Vector3 best = original;
            int bestBack = CountBackPlateBlocks(back, sign.transform);

            for (int ri = 1; ri <= 8; ri++)
            {
                for (int si = -6; si <= 6; si++)
                {
                    Vector3 candidate = squareFlat + radial * (radius - ri * 0.016f) + tangent * (si * 0.028f);
                    Vector3 local = village.transform.InverseTransformPoint(candidate);
                    local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                    candidate = village.transform.TransformPoint(local);
                    if (OverlapsOtherSign(signName, candidate, 0.16f))
                        continue;

                    sign.transform.position = candidate;
                    sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                    FacePlantedSign(sign);
                    if (CountPlateViewBlocks(plate, sign.transform) > 0)
                        continue;
                    int rear = CountBackPlateBlocks(back, sign.transform);
                    if (rear < bestBack)
                    {
                        bestBack = rear;
                        best = candidate;
                    }

                    if (rear == 0)
                    {
                        LastTreeClear += signName + " streetPull pos=" + candidate.ToString("F3") + "\n";
                        return;
                    }
                }
            }

            sign.transform.position = best;
            sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
            FacePlantedSign(sign);
            LastTreeClear += signName + " streetPull back=" + bestBack + " pos=" + best.ToString("F3") + "\n";
        }

        static void OpenSignBackViews()
        {
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            if (village == null || square == null)
                return;

            SignSightRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            float scale = Mathf.Max(0.01f, village.transform.lossyScale.x);
            float outerCurb = (VillageNeighborhoodBuild.StreetRadius + VillageNeighborhoodBuild.StreetWidth * 0.5f) * scale;
            Vector3 squareFlat = square.transform.position;
            squareFlat.y = 0f;

            string[] signs =
            {
                "DAVE & DORI", "ROBERT", "SHARON", "ALAN HARVEY", "JOHN HARVEY", "KAREN & MIKE", "DENISE",
                "HARVEY Sign", "BROOKS Entrance", "MAGUIRE Sign"
            };

            foreach (string signName in signs)
            {
                var sign = GameObject.Find(signName);
                if (sign == null)
                    continue;

                Transform plate = sign.transform.Find("Name Plate")
                    ?? sign.transform.Find("Board")
                    ?? sign.transform.Find("BROOKS Plaque")
                    ?? sign.transform;
                Transform back = sign.transform.Find("Name Plate Back")
                    ?? sign.transform.Find("Board Back")
                    ?? sign.transform.Find("BROOKS Plaque Back");
                if (back == null)
                    continue;

                Vector3 original = sign.transform.position;
                Quaternion originalRot = sign.transform.rotation;
                int startFront = CountPlateViewBlocks(plate, sign.transform);
                int startBack = CountBackPlateBlocks(back, sign.transform);
                if (startFront == 0 && startBack == 0)
                    continue;

                Vector3 radial = HomeRadial(signName, squareFlat, sign.transform.position);
                if (signName == "HARVEY Sign" || signName == "BROOKS Entrance" || signName == "MAGUIRE Sign")
                {
                    Vector3 fromSquare = sign.transform.position - squareFlat;
                    fromSquare.y = 0f;
                    if (fromSquare.sqrMagnitude > 0.0001f)
                        radial = fromSquare.normalized;
                }

                Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;
                Vector3 best = sign.transform.position;
                int bestScore = startFront * 20 + startBack * 16;
                bool found = false;
                for (int ri = 0; ri < 12 && !found; ri++)
                {
                    float radius = outerCurb + 0.010f - ri * 0.012f;
                    for (int si = 0; si <= 10 && !found; si++)
                    {
                        int sideCount = si == 0 ? 1 : 2;
                        for (int sideIndex = 0; sideIndex < sideCount; sideIndex++)
                        {
                            float side = si == 0 ? 0f : (sideIndex == 0 ? -1f : 1f) * si * 0.022f;
                            Vector3 candidate = squareFlat + radial * radius + tangent * side;
                            Vector3 local = village.transform.InverseTransformPoint(candidate);
                            local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                            candidate = village.transform.TransformPoint(local);
                            Vector3 fromSquare = candidate - squareFlat;
                            fromSquare.y = 0f;
                            if (fromSquare.magnitude > outerCurb + 0.028f)
                                continue;
                            if (OverlapsOtherSign(signName, candidate, 0.16f))
                                continue;
                            if (!SignStaysOnHomeLot(signName, candidate))
                                continue;

                            sign.transform.position = candidate;
                            sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                            FacePlantedSign(sign);
                            int front = CountPlateViewBlocks(plate, sign.transform);
                            int rear = CountBackPlateBlocks(back, sign.transform);
                            if (startFront == 0 && front > 0)
                                continue;
                            int score = front * 20 + rear * 16 + si + ri;
                            if (score < bestScore)
                            {
                                bestScore = score;
                                best = candidate;
                            }

                            if (front == 0 && rear == 0)
                            {
                                best = candidate;
                                found = true;
                                break;
                            }
                        }
                    }
                }

                sign.transform.position = best;
                sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                FacePlantedSign(sign);
                if (startFront == 0 && CountPlateViewBlocks(plate, sign.transform) > 0)
                {
                    sign.transform.SetPositionAndRotation(original, originalRot);
                    FacePlantedSign(sign);
                }

                ClearTreeOffSign(signName);
                LastTreeClear += signName + " backOpen front=" + CountPlateViewBlocks(plate, sign.transform)
                    + " back=" + CountBackPlateBlocks(back, sign.transform)
                    + " pos=" + sign.transform.position.ToString("F3") + "\n";
            }

            SignSightRenderers = null;
        }

        static void PullHomeSignsStreetwardForBacks()
        {
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            if (village == null || square == null)
                return;

            SignSightRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            float scale = Mathf.Max(0.01f, village.transform.lossyScale.x);
            float streetR = VillageNeighborhoodBuild.StreetRadius * scale;
            float outerCurb = (VillageNeighborhoodBuild.StreetRadius + VillageNeighborhoodBuild.StreetWidth * 0.5f) * scale;
            float minR = streetR + 0.018f;
            Vector3 squareFlat = square.transform.position;
            squareFlat.y = 0f;

            string[] homes =
            {
                "DAVE & DORI", "ROBERT", "SHARON", "ALAN HARVEY", "JOHN HARVEY", "KAREN & MIKE", "DENISE",
                "HARVEY Sign", "BROOKS Entrance", "MAGUIRE Sign"
            };

            foreach (string signName in homes)
            {
                var sign = GameObject.Find(signName);
                if (sign == null)
                    continue;

                Transform plate = sign.transform.Find("Name Plate")
                    ?? sign.transform.Find("Board")
                    ?? sign.transform.Find("BROOKS Plaque")
                    ?? sign.transform;
                Transform back = sign.transform.Find("Name Plate Back")
                    ?? sign.transform.Find("Board Back")
                    ?? sign.transform.Find("BROOKS Plaque Back");
                if (back == null)
                    continue;

                int startFront = CountPlateViewBlocks(plate, sign.transform);
                int startBack = CountBackPlateBlocks(back, sign.transform);
                if (startFront == 0 && startBack == 0)
                    continue;

                Vector3 original = sign.transform.position;
                Quaternion originalRot = sign.transform.rotation;
                Vector3 radial = HomeRadial(signName, squareFlat, sign.transform.position);
                if (signName == "HARVEY Sign" || signName == "BROOKS Entrance" || signName == "MAGUIRE Sign")
                {
                    Vector3 fromSquare = sign.transform.position - squareFlat;
                    fromSquare.y = 0f;
                    if (fromSquare.sqrMagnitude > 0.0001f)
                        radial = fromSquare.normalized;
                }

                Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;
                Vector3 best = original;
                int bestScore = startFront * 20 + startBack * 16;
                bool found = false;
                for (int ri = 0; ri < 10 && !found; ri++)
                {
                    float radius = Mathf.Lerp(outerCurb - 0.004f, minR, ri / 9f);
                    for (int si = 0; si <= 8 && !found; si++)
                    {
                        int sideCount = si == 0 ? 1 : 2;
                        for (int sideIndex = 0; sideIndex < sideCount; sideIndex++)
                        {
                            float side = si == 0 ? 0f : (sideIndex == 0 ? -1f : 1f) * si * 0.022f;
                            Vector3 candidate = squareFlat + radial * radius + tangent * side;
                            Vector3 local = village.transform.InverseTransformPoint(candidate);
                            local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                            candidate = village.transform.TransformPoint(local);
                            if (OverlapsOtherSign(signName, candidate, 0.16f))
                                continue;
                            if (!SignStaysOnHomeLot(signName, candidate))
                                continue;

                            sign.transform.position = candidate;
                            sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                            FacePlantedSign(sign);
                            int front = CountPlateViewBlocks(plate, sign.transform);
                            int rear = CountBackPlateBlocks(back, sign.transform);
                            if (startFront == 0 && front > 0)
                                continue;

                            int score = front * 20 + rear * 16 + si + ri;
                            if (score < bestScore)
                            {
                                bestScore = score;
                                best = candidate;
                            }

                            if (front == 0 && rear == 0)
                            {
                                best = candidate;
                                found = true;
                                break;
                            }
                        }
                    }
                }

                sign.transform.position = best;
                sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                FacePlantedSign(sign);
                if (startFront == 0 && CountPlateViewBlocks(plate, sign.transform) > 0)
                {
                    sign.transform.SetPositionAndRotation(original, originalRot);
                    FacePlantedSign(sign);
                }

                LastTreeClear += signName + " streetBack front=" + CountPlateViewBlocks(plate, sign.transform)
                    + " back=" + CountBackPlateBlocks(back, sign.transform)
                    + " pos=" + sign.transform.position.ToString("F3") + "\n";
            }

            SignSightRenderers = null;
        }

        static bool SignStaysOnHomeLot(string signName, Vector3 candidate)
        {
            string homeName = HomeNameForSign(signName);
            if (string.IsNullOrEmpty(homeName))
                return true;

            var home = GameObject.Find(homeName);
            if (home == null)
                return true;

            Vector3 toHome = candidate - home.transform.position;
            toHome.y = 0f;
            float maxDist = signName == "SHARON" || signName == "ROBERT" || signName == "DENISE" ? 0.46f : 0.58f;
            if (toHome.magnitude > maxDist)
                return false;

            var square = GameObject.Find("Village Square");
            if (square == null)
                return true;

            Vector3 squareFlat = square.transform.position;
            squareFlat.y = 0f;
            Vector3 radial = home.transform.position - squareFlat;
            radial.y = 0f;
            if (radial.sqrMagnitude < 0.0001f)
                return true;
            radial.Normalize();
            Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;
            Vector3 fromSquare = candidate - squareFlat;
            fromSquare.y = 0f;
            float lateral = Mathf.Abs(Vector3.Dot(fromSquare, tangent));
            float maxLateral = signName == "DENISE" || signName == "SHARON" ? 0.20f : 0.28f;
            return lateral <= maxLateral;
        }

        static void RestoreSquareLamps()
        {
            PlaceAlongLot("Square Lamp SW", 208f, 0.40f, 0f, 1.00f);
            PlaceAlongLot("Square Lamp SE", 152f, 0.40f, 0f, 1.00f);
            PlaceAlongLot("Square Lamp NW", 332f, 0.40f, 0f, 1.00f);
            PlaceAlongLot("Square Lamp NE", 28f, 0.40f, 0f, 1.00f);
        }

        static void ReseatHomeSignOnLot(string signName, float preferredSide)
        {
            var sign = GameObject.Find(signName);
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            if (sign == null || village == null || square == null)
                return;

            Transform plate = sign.transform.Find("Name Plate") ?? sign.transform;
            SignSightRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            Vector3 squareFlat = square.transform.position;
            squareFlat.y = 0f;
            Vector3 radial = HomeRadial(signName, squareFlat, sign.transform.position);
            Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;
            float scale = Mathf.Max(0.01f, village.transform.lossyScale.x);
            float plantR = (VillageNeighborhoodBuild.StreetRadius + VillageNeighborhoodBuild.StreetWidth * 0.5f) * scale - 0.010f;
            Vector3 original = sign.transform.position;
            Quaternion originalRot = sign.transform.rotation;
            int originalBlocked = CountPlateViewBlocks(plate, sign.transform);
            Vector3 best = original;
            int bestBlocked = originalBlocked;
            float[] sides =
            {
                preferredSide, -preferredSide, preferredSide + 0.08f, preferredSide - 0.08f,
                0.10f, -0.10f, 0.16f, -0.16f, 0.00f
            };

            for (int ri = 0; ri < 5; ri++)
            {
                float radius = plantR - ri * 0.012f;
                for (int i = 0; i < sides.Length; i++)
                {
                    Vector3 candidate = squareFlat + radial * radius + tangent * sides[i];
                    Vector3 local = village.transform.InverseTransformPoint(candidate);
                    local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                    candidate = village.transform.TransformPoint(local);
                    if (!SignStaysOnHomeLot(signName, candidate) || OverlapsOtherSign(signName, candidate, 0.16f))
                        continue;

                    sign.transform.position = candidate;
                    sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                    FacePlantedSign(sign);
                    int blocked = CountPlateViewBlocks(plate, sign.transform);
                    if (blocked < bestBlocked)
                    {
                        bestBlocked = blocked;
                        best = candidate;
                    }

                    if (blocked == 0)
                    {
                        best = candidate;
                        ri = 99;
                        break;
                    }
                }
            }

            sign.transform.position = best;
            sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
            FacePlantedSign(sign);
            if (SignStaysOnHomeLot(signName, original) && originalBlocked < bestBlocked)
            {
                sign.transform.SetPositionAndRotation(original, originalRot);
                FacePlantedSign(sign);
            }

            LastTreeClear += signName + " reseat blocked=" + CountPlateViewBlocks(plate, sign.transform)
                + " pos=" + sign.transform.position.ToString("F3") + "\n";
            SignSightRenderers = null;
        }

        static void ClearSnowmanOffYardSign()
        {
            var snowman = GameObject.Find("Snowman Denise");
            var board = GameObject.Find("Live Laugh Love Sign");
            var village = GameObject.Find("Village");
            if (snowman == null || board == null || village == null)
                return;

            SignSightRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            Vector3 toStreet = StreetDirection(board.transform.position, board.transform.forward);
            Vector3 side = Vector3.Cross(Vector3.up, toStreet).normalized;
            Vector3 original = snowman.transform.position;
            Vector3 best = original;
            int bestBlocked = CountPlateViewBlocks(board.transform, board.transform);
            float[] offsets = { 0.42f, -0.42f, 0.50f, -0.50f, 0.58f, -0.58f, 0.34f, -0.34f };
            for (int i = 0; i < offsets.Length; i++)
            {
                Vector3 candidate = board.transform.position + side * offsets[i] - toStreet * 0.06f;
                Vector3 local = village.transform.InverseTransformPoint(candidate);
                local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                candidate = village.transform.TransformPoint(local);
                snowman.transform.position = candidate;
                SeatOnSnow(snowman, 0.03f);
                int blocked = CountPlateViewBlocks(board.transform, board.transform);
                Vector3 delta = snowman.transform.position - board.transform.position;
                delta.y = 0f;
                if (delta.magnitude < 0.36f)
                    blocked += 4;
                if (blocked < bestBlocked)
                {
                    bestBlocked = blocked;
                    best = snowman.transform.position;
                }

                if (blocked == 0)
                {
                    best = snowman.transform.position;
                    break;
                }
            }

            snowman.transform.position = best;
            SeatOnSnow(snowman, 0.03f);
            LastTreeClear += "Snowman Denise clear blocked=" + CountPlateViewBlocks(board.transform, board.transform)
                + " pos=" + snowman.transform.position.ToString("F3") + "\n";
            SignSightRenderers = null;
        }

        static void ContainVillageLamps()
        {
            var village = GameObject.Find("Village");
            if (village == null)
                return;

            string[] lamps =
            {
                "Brooks Path Lamp", "Harvey Path Lamp", "Maguire Path Lamp", "Denise Path Lamp",
                "Park Lamp W", "Park Lamp E", "Square Lamp SW", "Square Lamp SE", "Square Lamp NW", "Square Lamp NE"
            };

            bool restore = false;
            foreach (string lampName in lamps)
            {
                var lamp = GameObject.Find(lampName);
                if (lamp == null)
                    continue;

                Vector3 local = village.transform.InverseTransformPoint(lamp.transform.position);
                float radius = new Vector2(local.x, local.z).magnitude;
                if (radius > 1.12f || radius < 0.28f)
                    restore = true;
            }

            if (!restore)
                return;

            PlaceLampBesideHome("Brooks Path Lamp", "David and Dori Retreat", 0.38f, 0.04f);
            PlaceLampBesideHome("Harvey Path Lamp", "Alan Harvey Residence", -0.36f, 0.04f);
            PlaceLampBesideHome("Maguire Path Lamp", "Karen and Mike Ranch", -0.56f, 0.10f);
            PlaceLampBesideHome("Denise Path Lamp", "Denise Brooks Residence", -0.40f, 0.02f);
            PlaceAlongLot("Park Lamp W", 300f, 0.36f, 0f, 0.96f);
            PlaceAlongLot("Park Lamp E", 70f, 0.36f, 0f, 0.96f);
            PlaceAlongLot("Square Lamp SW", 208f, 0.40f, 0f, 1.00f);
            PlaceAlongLot("Square Lamp SE", 152f, 0.40f, 0f, 1.00f);
            PlaceAlongLot("Square Lamp NW", 332f, 0.40f, 0f, 1.00f);
            PlaceAlongLot("Square Lamp NE", 28f, 0.40f, 0f, 1.00f);
        }

        static void SeatHomeSignsOnOpenWalk()
        {
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            if (village == null || square == null)
                return;

            SignSightRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            float scale = Mathf.Max(0.01f, village.transform.lossyScale.x);
            float outerCurb = (VillageNeighborhoodBuild.StreetRadius + VillageNeighborhoodBuild.StreetWidth * 0.5f) * scale;
            float plantR = outerCurb - 0.006f;
            Vector3 squareFlat = square.transform.position;
            squareFlat.y = 0f;

            string[] homes =
            {
                "DAVE & DORI", "ROBERT", "SHARON", "ALAN HARVEY", "JOHN HARVEY", "KAREN & MIKE", "DENISE"
            };

            foreach (string signName in homes)
            {
                var sign = GameObject.Find(signName);
                if (sign == null)
                    continue;

                Transform plate = sign.transform.Find("Name Plate") ?? sign.transform;
                Vector3 radial = HomeRadial(signName, squareFlat, sign.transform.position);
                Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;
                Vector3 best = squareFlat + radial * plantR;
                Vector3 localBest = village.transform.InverseTransformPoint(best);
                localBest.y = VillageMeshKit.SnowHeight(localBest.x, localBest.z);
                best = village.transform.TransformPoint(localBest);

                int bestBlocked = 999;
                float bestScore = float.MaxValue;
                bool foundClear = false;
                for (int ri = 0; ri < 5 && !foundClear; ri++)
                {
                    float radius = plantR - ri * 0.012f;
                    for (int si = 0; si <= 16 && !foundClear; si++)
                    {
                        int sideCount = si == 0 ? 1 : 2;
                        for (int sideIndex = 0; sideIndex < sideCount; sideIndex++)
                        {
                            float side = si == 0 ? 0f : (sideIndex == 0 ? -1f : 1f) * si * 0.022f;
                            Vector3 candidate = squareFlat + radial * radius + tangent * side;
                            Vector3 local = village.transform.InverseTransformPoint(candidate);
                            local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                            candidate = village.transform.TransformPoint(local);
                            if (OverlapsOtherSign(signName, candidate, 0.17f))
                                continue;

                            sign.transform.position = candidate;
                            sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                            FacePlantedSign(sign);
                            int blocked = CountPlateViewBlocks(plate, sign.transform);
                            float score = blocked * 12f + si * 0.25f + ri * 0.08f;
                            if (blocked < bestBlocked || (blocked == bestBlocked && score < bestScore))
                            {
                                bestBlocked = blocked;
                                bestScore = score;
                                best = candidate;
                            }

                            if (blocked == 0)
                            {
                                best = candidate;
                                foundClear = true;
                                break;
                            }
                        }
                    }
                }

                sign.transform.position = best;
                sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                FacePlantedSign(sign);
                if (CountPlateViewBlocks(plate, sign.transform) > 0)
                    ForceSignBesidePorch(signName, sign, plate, village, squareFlat, radial, tangent, plantR);

                LastTreeClear += signName + " walkSeat blocked=" + CountPlateViewBlocks(plate, sign.transform)
                    + " pos=" + sign.transform.position.ToString("F3") + "\n";
            }

            SignSightRenderers = null;
        }

        static void UnblockSharonStreetSign()
        {
            var sign = GameObject.Find("SHARON");
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            if (sign == null || village == null || square == null)
                return;

            Transform plate = sign.transform.Find("Name Plate") ?? sign.transform;
            SignSightRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            bool lampBlocks = LampBlockingSignName("Road Lamp Harvey", "SHARON", village, square)
                || LampBlockingSignName("Loop Lamp 3", "SHARON", village, square);
            if (CountPlateViewBlocks(plate, sign.transform) == 0 && !lampBlocks)
            {
                SignSightRenderers = null;
                return;
            }

            SlideLampOutOfSignViews("Road Lamp Harvey", village, square, true);
            SlideLampOutOfSignViews("Loop Lamp 3", village, square, true);

            Vector3 squareFlat = square.transform.position;
            squareFlat.y = 0f;
            Vector3 radial = HomeRadial("SHARON", squareFlat, sign.transform.position);
            Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;
            float scale = Mathf.Max(0.01f, village.transform.lossyScale.x);
            float plantR = (VillageNeighborhoodBuild.StreetRadius + VillageNeighborhoodBuild.StreetWidth * 0.5f) * scale - 0.006f;
            Vector3 original = sign.transform.position;
            Quaternion originalRot = sign.transform.rotation;
            Vector3 best = original;
            int startBlocked = CountPlateViewBlocks(plate, sign.transform);
            int bestBlocked = startBlocked;
            float[] sides = { 0.12f, -0.12f, 0.18f, -0.18f, 0.24f, -0.24f, 0.30f, -0.30f };
            var sharonHome = GameObject.Find("Sharon Hawaiian Residence");
            var alanHome = GameObject.Find("Alan Harvey Residence");
            for (int ri = 0; ri < 4; ri++)
            {
                float radius = plantR - ri * 0.010f;
                for (int i = 0; i < sides.Length; i++)
                {
                    Vector3 candidate = squareFlat + radial * radius + tangent * sides[i];
                    Vector3 local = village.transform.InverseTransformPoint(candidate);
                    local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                    candidate = village.transform.TransformPoint(local);
                    Vector3 fromSquare = candidate - squareFlat;
                    fromSquare.y = 0f;
                    if (fromSquare.magnitude > plantR + 0.030f)
                        continue;
                    if (sharonHome != null)
                    {
                        Vector3 toSharon = candidate - sharonHome.transform.position;
                        toSharon.y = 0f;
                        if (toSharon.magnitude > 0.62f)
                            continue;
                        if (alanHome != null)
                        {
                            Vector3 toAlan = candidate - alanHome.transform.position;
                            toAlan.y = 0f;
                            if (toAlan.magnitude + 0.04f < toSharon.magnitude)
                                continue;
                        }
                    }
                    if (OverlapsOtherSign("SHARON", candidate, 0.16f))
                        continue;

                    sign.transform.position = candidate;
                    sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                    FacePlantedSign(sign);
                    int blocked = CountPlateViewBlocks(plate, sign.transform);
                    if (blocked < bestBlocked)
                    {
                        bestBlocked = blocked;
                        best = candidate;
                    }

                    if (blocked == 0)
                    {
                        best = candidate;
                        bestBlocked = 0;
                        ri = 99;
                        break;
                    }
                }
            }

            if (bestBlocked < startBlocked)
            {
                sign.transform.position = best;
                sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                FacePlantedSign(sign);
            }
            else
            {
                sign.transform.SetPositionAndRotation(original, originalRot);
                FacePlantedSign(sign);
            }

            LastTreeClear += "SHARON unblock blocked=" + CountPlateViewBlocks(plate, sign.transform)
                + " pos=" + sign.transform.position.ToString("F3") + "\n";
            SignSightRenderers = null;
        }

        static void ForceSignBesidePorch(string signName, GameObject sign, Transform plate, GameObject village, Vector3 squareFlat, Vector3 radial, Vector3 tangent, float plantR)
        {
            float[] sides = { -0.34f, 0.34f, -0.42f, 0.42f, -0.26f, 0.26f, -0.50f, 0.50f };
            if (signName == "DAVE & DORI")
                sides = new[] { -0.34f, -0.42f, -0.26f, 0.34f, 0.42f, -0.50f, 0.50f };
            else if (signName == "ALAN HARVEY")
                sides = new[] { -0.18f, -0.26f, 0.18f, -0.34f, 0.26f, 0.34f };
            else if (signName == "SHARON")
                sides = new[] { 0.16f, -0.16f, 0.22f, -0.22f, 0.28f, -0.28f, 0.34f, -0.34f };

            Vector3 best = sign.transform.position;
            int bestBlocked = CountPlateViewBlocks(plate, sign.transform);
            for (int ri = 0; ri < 4; ri++)
            {
                float radius = plantR - ri * 0.012f;
                for (int i = 0; i < sides.Length; i++)
                {
                    Vector3 candidate = squareFlat + radial * radius + tangent * sides[i];
                    Vector3 local = village.transform.InverseTransformPoint(candidate);
                    local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                    candidate = village.transform.TransformPoint(local);
                    if (OverlapsOtherSign(signName, candidate, 0.15f))
                        continue;

                    sign.transform.position = candidate;
                    sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                    FacePlantedSign(sign);
                    int blocked = CountPlateViewBlocks(plate, sign.transform);
                    if (blocked < bestBlocked)
                    {
                        bestBlocked = blocked;
                        best = candidate;
                    }

                    if (blocked == 0)
                    {
                        best = candidate;
                        ri = 99;
                        break;
                    }
                }
            }

            sign.transform.position = best;
            sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
            FacePlantedSign(sign);
        }

        static void PullSignsClearOfPorches()
        {
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            if (village == null || square == null)
                return;

            SignSightRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            float scale = Mathf.Max(0.01f, village.transform.lossyScale.x);
            float outerCurb = (VillageNeighborhoodBuild.StreetRadius + VillageNeighborhoodBuild.StreetWidth * 0.5f) * scale;
            float minR = outerCurb - 0.016f;
            float maxR = outerCurb + 0.048f;
            Vector3 squareFlat = square.transform.position;
            squareFlat.y = 0f;

            foreach (string signName in SignViewNames)
            {
                if (signName == "Live Laugh Love Sign")
                {
                    PlantDeniseYardSign(village, square);
                    continue;
                }

                var sign = GameObject.Find(signName);
                if (sign == null)
                    continue;

                Transform plate = sign.transform.Find("Name Plate")
                    ?? sign.transform.Find("Board")
                    ?? sign.transform.Find("BROOKS Plaque")
                    ?? sign.transform;
                Transform back = sign.transform.Find("Name Plate Back")
                    ?? sign.transform.Find("Board Back")
                    ?? sign.transform.Find("BROOKS Plaque Back");

                int startFront = CountPlateViewBlocks(plate, sign.transform);
                int startBack = back != null ? CountBackPlateBlocks(back, sign.transform) : 0;
                if (startFront == 0 && startBack == 0)
                    continue;

                Vector3 radial = HomeRadial(signName, squareFlat, sign.transform.position);
                Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;

                Vector3 best = sign.transform.position;
                int bestScore = startFront * 12 + startBack * 4;
                float bestMove = 0f;
                for (int ri = 0; ri < 8; ri++)
                {
                    float radius = Mathf.Lerp(minR, maxR, ri / 7f);
                    for (int si = -6; si <= 6; si++)
                    {
                        Vector3 candidate = squareFlat + radial * radius + tangent * (si * 0.022f);
                        Vector3 local = village.transform.InverseTransformPoint(candidate);
                        local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                        candidate = village.transform.TransformPoint(local);
                        if (OverlapsOtherSign(signName, candidate, 0.17f))
                            continue;

                        sign.transform.position = candidate;
                        sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                        FacePlantedSign(sign);
                        int front = CountPlateViewBlocks(plate, sign.transform);
                        int rear = back != null ? CountBackPlateBlocks(back, sign.transform) : 0;
                        float move = Vector3.Distance(
                            new Vector3(candidate.x, 0f, candidate.z),
                            new Vector3(best.x, 0f, best.z));
                        int score = front * 12 + rear * 4;
                        if (score < bestScore || (score == bestScore && (radius < Vector3.Distance(new Vector3(best.x, 0f, best.z), squareFlat) - 0.004f || move < bestMove)))
                        {
                            bestScore = score;
                            bestMove = move;
                            best = candidate;
                        }

                        if (front == 0 && rear == 0)
                        {
                            best = candidate;
                            ri = 99;
                            break;
                        }
                    }
                }

                sign.transform.position = best;
                sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                FacePlantedSign(sign);
            }

            SignSightRenderers = null;
        }

        static Vector3 HomeRadial(string signName, Vector3 squareFlat, Vector3 fallback)
        {
            string homeName = null;
            if (signName == "DAVE & DORI" || signName == "BROOKS Entrance")
                homeName = "David and Dori Retreat";
            else if (signName == "ROBERT")
                homeName = "Robert Residence";
            else if (signName == "SHARON")
                homeName = "Sharon Hawaiian Residence";
            else if (signName == "ALAN HARVEY" || signName == "HARVEY Sign")
                homeName = "Alan Harvey Residence";
            else if (signName == "JOHN HARVEY")
                homeName = "John Harvey Residence";
            else if (signName == "KAREN & MIKE" || signName == "MAGUIRE Sign")
                homeName = "Karen and Mike Ranch";
            else if (signName == "DENISE" || signName == "Live Laugh Love Sign")
                homeName = "Denise Brooks Residence";

            Vector3 origin = fallback;
            var home = string.IsNullOrEmpty(homeName) ? null : GameObject.Find(homeName);
            if (home != null)
                origin = home.transform.position;

            Vector3 radial = origin - squareFlat;
            radial.y = 0f;
            if (radial.sqrMagnitude < 0.0001f)
                radial = Vector3.forward;
            return radial.normalized;
        }

        static void PullHomeSignsClearOfEaves()
        {
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            if (village == null || square == null)
                return;

            SignSightRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            string[] homes =
            {
                "DAVE & DORI", "ROBERT", "SHARON", "ALAN HARVEY", "JOHN HARVEY", "KAREN & MIKE", "DENISE"
            };

            float scale = Mathf.Max(0.01f, village.transform.lossyScale.x);
            float curb = (VillageNeighborhoodBuild.StreetRadius + VillageNeighborhoodBuild.StreetWidth * 0.5f) * scale + 0.016f;
            Vector3 squareFlat = square.transform.position;
            squareFlat.y = 0f;

            foreach (string signName in homes)
            {
                var sign = GameObject.Find(signName);
                if (sign == null)
                    continue;

                Transform plate = sign.transform.Find("Name Plate") ?? sign.transform;
                if (CountPlateViewBlocks(plate, sign.transform) == 0)
                    continue;

                Vector3 radial = sign.transform.position - squareFlat;
                radial.y = 0f;
                if (radial.sqrMagnitude < 0.0001f)
                    radial = Vector3.forward;
                radial.Normalize();
                Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;

                Vector3 best = sign.transform.position;
                int bestBlocked = CountPlateViewBlocks(plate, sign.transform);
                for (int ri = 0; ri < 5; ri++)
                {
                    float radius = curb + ri * 0.010f;
                    for (int si = -10; si <= 10; si++)
                    {
                        Vector3 candidate = squareFlat + radial * radius + tangent * (si * 0.024f);
                        Vector3 local = village.transform.InverseTransformPoint(candidate);
                        local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                        candidate = village.transform.TransformPoint(local);
                        if (OverlapsOtherSign(signName, candidate, 0.16f))
                            continue;

                        sign.transform.position = candidate;
                        sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                        FacePlantedSign(sign);
                        int blocked = CountPlateViewBlocks(plate, sign.transform);
                        if (blocked < bestBlocked)
                        {
                            bestBlocked = blocked;
                            best = candidate;
                        }

                        if (blocked == 0)
                        {
                            best = candidate;
                            ri = 99;
                            break;
                        }
                    }
                }

                sign.transform.position = best;
                sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                FacePlantedSign(sign);
            }

            SignSightRenderers = null;
        }

        static void SeatBlockedSignsOnOpenCurb()
        {
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            if (village == null || square == null)
                return;

            SignSightRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            SeatSignOnOpenCurb("BROOKS Entrance", village, square, -0.22f);
            SeatSignOnOpenCurb("DAVE & DORI", village, square, 0.20f);
            SeatSignOnOpenCurb("HARVEY Sign", village, square, 0.24f);
            SeatSignOnOpenCurb("ALAN HARVEY", village, square, -0.22f);
            SeatSignOnOpenCurb("JOHN HARVEY", village, square, -0.26f);
            SeatSignOnOpenCurb("SHARON", village, square, 0.28f);
            SeatSignOnOpenCurb("MAGUIRE Sign", village, square, -0.20f);
            NudgeAway("Snowman John", "JOHN HARVEY", 0.32f);
            NudgeAway("Road Lamp Harvey", "MAGUIRE Sign", 0.28f);
            ClearLampsFromSignViews();
            SignSightRenderers = null;
        }

        static void SeatSignOnOpenCurb(string signName, GameObject village, GameObject square, float preferredSide)
        {
            var sign = GameObject.Find(signName);
            if (sign == null)
                return;

            Transform plate = sign.transform.Find("Name Plate")
                ?? sign.transform.Find("Board")
                ?? sign.transform.Find("BROOKS Plaque")
                ?? sign.transform;
            Vector3 squareFlat = square.transform.position;
            squareFlat.y = 0f;
            Vector3 radial = sign.transform.position - squareFlat;
            radial.y = 0f;
            if (radial.sqrMagnitude < 0.0001f)
                radial = Vector3.forward;
            radial.Normalize();
            Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;
            float scale = Mathf.Max(0.01f, village.transform.lossyScale.x);
            float curb = (VillageNeighborhoodBuild.StreetRadius + VillageNeighborhoodBuild.StreetWidth * 0.5f) * scale + 0.018f;

            Vector3 best = sign.transform.position;
            int bestBlocked = CountPlateViewBlocks(plate, sign.transform);
            float[] sides =
            {
                preferredSide, -preferredSide, preferredSide + 0.10f, preferredSide - 0.10f,
                preferredSide + 0.18f, preferredSide - 0.18f, 0.12f, -0.12f, 0.30f, -0.30f, 0.38f, -0.38f
            };

            for (int ri = 0; ri < 3; ri++)
            {
                float radius = curb + ri * 0.012f;
                for (int i = 0; i < sides.Length; i++)
                {
                    Vector3 candidate = squareFlat + radial * radius + tangent * sides[i];
                    Vector3 local = village.transform.InverseTransformPoint(candidate);
                    local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                    candidate = village.transform.TransformPoint(local);
                    if (OverlapsOtherSign(signName, candidate, 0.16f))
                        continue;

                    sign.transform.position = candidate;
                    sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                    FacePlantedSign(sign);
                    int blocked = CountPlateViewBlocks(plate, sign.transform);
                    if (blocked < bestBlocked)
                    {
                        bestBlocked = blocked;
                        best = candidate;
                    }

                    if (blocked == 0)
                    {
                        best = candidate;
                        ri = 99;
                        break;
                    }
                }
            }

            sign.transform.position = best;
            sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
            FacePlantedSign(sign);
        }

        static void PlaceDeniseLettersAside()
        {
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            if (village == null || square == null)
                return;

            PlantDeniseYardSign(village, square);
        }

        static void SeatHomeSignsInYards()
        {
            SeatSignInYard("DAVE & DORI", "David and Dori Retreat", 0.22f, 0.16f);
            SeatSignInYard("ROBERT", "Robert Residence", 0.22f, 0.00f);
            SeatSignInYard("SHARON", "Sharon Hawaiian Residence", 0.26f, 0.30f);
            SeatSignInYard("ALAN HARVEY", "Alan Harvey Residence", 0.22f, 0.22f);
            SeatSignInYard("JOHN HARVEY", "John Harvey Residence", 0.22f, -0.16f);
            SeatSignInYard("KAREN & MIKE", "Karen and Mike Ranch", 0.22f, 0.12f);
            SeatSignInYard("DENISE", "Denise Brooks Residence", 0.22f, 0.18f);
        }

        static void RestoreMaguireStreetSign()
        {
            var sign = GameObject.Find("MAGUIRE Sign");
            var ranch = GameObject.Find("Karen and Mike Ranch");
            var village = GameObject.Find("Village");
            var square = GameObject.Find("Village Square");
            LastTreeClear += "MAGUIRE restore enter sign=" + (sign != null)
                + " ranch=" + (ranch != null)
                + " village=" + (village != null)
                + " square=" + (square != null) + "\n";
            if (sign == null || ranch == null || village == null || square == null)
                return;

            SignSightRenderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            Vector3 squareFlat = square.transform.position;
            squareFlat.y = 0f;
            Vector3 ranchFlat = ranch.transform.position;
            ranchFlat.y = 0f;
            Vector3 radial = ranchFlat - squareFlat;
            radial.y = 0f;
            if (radial.sqrMagnitude < 0.0001f)
                radial = Vector3.right;
            radial.Normalize();
            Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;
            float scale = Mathf.Max(0.01f, village.transform.lossyScale.x);
            float curb = (VillageNeighborhoodBuild.StreetRadius + VillageNeighborhoodBuild.StreetWidth * 0.5f) * scale + 0.018f;

            Vector3 fallback = squareFlat + radial * curb + tangent * -0.24f;
            Vector3 fallbackLocal = village.transform.InverseTransformPoint(fallback);
            fallbackLocal.y = VillageMeshKit.SnowHeight(fallbackLocal.x, fallbackLocal.z);
            fallback = village.transform.TransformPoint(fallbackLocal);
            Vector3 best = fallback;
            int bestBlocked = 999;
            float bestScore = float.MaxValue;
            float[] sides = { -0.24f, -0.18f, -0.30f, -0.12f, -0.36f, 0.18f, 0.24f, -0.08f, 0.12f };
            LastTreeClear += "MAGUIRE restore ranch=" + ranch.transform.position.ToString("F3")
                + " square=" + square.transform.position.ToString("F3")
                + " radial=" + radial.ToString("F2")
                + " curb=" + curb.ToString("F3")
                + " fallback=" + fallback.ToString("F3") + "\n";
            for (int ri = 0; ri < 5; ri++)
            {
                float radius = curb + ri * 0.012f;
                for (int i = 0; i < sides.Length; i++)
                {
                    Vector3 candidate = squareFlat + radial * radius + tangent * sides[i];
                    Vector3 local = village.transform.InverseTransformPoint(candidate);
                    local.y = VillageMeshKit.SnowHeight(local.x, local.z);
                    candidate = village.transform.TransformPoint(local);
                    Vector3 fromRanch = candidate - ranchFlat;
                    fromRanch.y = 0f;
                    if (fromRanch.magnitude > 0.42f)
                        continue;
                    Vector3 spoke = candidate - squareFlat;
                    spoke.y = 0f;
                    if (spoke.sqrMagnitude < 0.0001f || Vector3.Dot(spoke.normalized, radial) < 0.94f)
                        continue;
                    if (OverlapsOtherSign("MAGUIRE Sign", candidate, 0.16f))
                        continue;

                    sign.transform.position = candidate;
                    sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                    FacePlantedSign(sign);
                    Transform plate = sign.transform.Find("Board") ?? sign.transform;
                    Transform backPlate = sign.transform.Find("Board Back");
                    int blocked = CountPlateViewBlocks(plate, sign.transform);
                    int rear = backPlate != null ? CountBackPlateBlocks(backPlate, sign.transform) : 0;
                    float score = blocked * 10f + rear * 8f + fromRanch.magnitude + Mathf.Abs(sides[i] + 0.24f) * 0.35f + ri * 0.04f;
                    if (score < bestScore)
                    {
                        bestScore = score;
                        bestBlocked = blocked;
                        best = candidate;
                    }

                    if (blocked == 0 && rear == 0)
                    {
                        best = candidate;
                        bestBlocked = 0;
                        ri = 99;
                        break;
                    }
                }
            }

            Vector3 bestFromRanch = best - ranchFlat;
            bestFromRanch.y = 0f;
            if (bestFromRanch.magnitude > 0.42f)
            {
                best = fallback;
                bestBlocked = 999;
            }

            sign.transform.position = best;
            sign.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
            FacePlantedSign(sign);
            PlaceLampBesideHome("Maguire Path Lamp", "Karen and Mike Ranch", -0.56f, 0.10f);
            NudgeAway("Maguire Path Lamp", "MAGUIRE Sign", 0.34f);
            NudgeAway("Snowman Maguire", "MAGUIRE Sign", 0.28f);
            LastTreeClear += "MAGUIRE restore best=" + best.ToString("F3")
                + " placed=" + sign.transform.position.ToString("F3")
                + " blocked=" + bestBlocked + "\n";
            SignSightRenderers = null;
        }

        static void SeatSignInYard(string signName, string homeName, float front, float side)
        {
            var sign = GameObject.Find(signName);
            var home = GameObject.Find(homeName);
            var village = GameObject.Find("Village");
            if (sign == null || home == null || village == null)
                return;

            Vector3 outward = -home.transform.forward;
            outward.y = 0f;
            if (outward.sqrMagnitude < 0.0001f)
                outward = Vector3.back;
            outward.Normalize();

            float standOff = YardStandOff(home, outward, front, 0.036f);
            Vector3 world = home.transform.position + outward * standOff + home.transform.right * side;
            Vector3 local = village.transform.InverseTransformPoint(world);
            local.y = VillageMeshKit.SnowHeight(local.x, local.z);
            sign.transform.position = village.transform.TransformPoint(local);
            sign.transform.rotation = Quaternion.LookRotation(outward, Vector3.up);
        }

        static float HomeFrontExtent(GameObject home, Vector3 outward)
        {
            var renderers = home.GetComponentsInChildren<Renderer>();
            if (renderers == null || renderers.Length == 0)
                return 0.22f;

            float extent = 0.16f;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null || renderers[i].name.Contains("Contact"))
                    continue;
                if (renderers[i].bounds.size.magnitude > 1.35f)
                    continue;

                Vector3 delta = renderers[i].bounds.center - home.transform.position;
                delta.y = 0f;
                if (delta.magnitude > 0.62f)
                    continue;

                Vector3 c = renderers[i].bounds.center;
                Vector3 e = renderers[i].bounds.extents;
                for (int x = -1; x <= 1; x += 2)
                for (int y = -1; y <= 1; y += 2)
                for (int z = -1; z <= 1; z += 2)
                {
                    Vector3 corner = c + new Vector3(e.x * x, e.y * y, e.z * z);
                    extent = Mathf.Max(extent, Vector3.Dot(corner - home.transform.position, outward));
                }
            }

            return Mathf.Clamp(extent, 0.16f, 0.42f);
        }

        static float YardStandOff(GameObject home, Vector3 outward, float preferred, float clearance)
        {
            float extent = HomeFrontExtent(home, outward);
            var square = GameObject.Find("Village Square");
            var village = GameObject.Find("Village");
            float desired = Mathf.Max(preferred, extent + clearance);
            if (square == null || village == null)
                return desired;

            Vector3 toSquare = square.transform.position - home.transform.position;
            toSquare.y = 0f;
            float houseRadius = toSquare.magnitude;
            float streetKeepOut = (VillageNeighborhoodBuild.StreetRadius + VillageNeighborhoodBuild.StreetWidth * 0.5f) * village.transform.lossyScale.x + 0.012f;
            float maxStand = Mathf.Max(0.16f, houseRadius - streetKeepOut);
            return Mathf.Clamp(desired, 0.16f, maxStand);
        }

        static void SeatMaguireSign()
        {
            var sign = GameObject.Find("MAGUIRE Sign");
            var ranch = GameObject.Find("Karen and Mike Ranch");
            var village = GameObject.Find("Village");
            if (sign == null || ranch == null || village == null)
                return;

            Vector3 outward = -ranch.transform.forward;
            outward.y = 0f;
            if (outward.sqrMagnitude < 0.0001f)
                outward = Vector3.right;
            outward.Normalize();
            Vector3 right = ranch.transform.right;
            right.y = 0f;
            right.Normalize();

            float standOff = YardStandOff(ranch, outward, 0.54f, 0.08f);
            Vector3 world = ranch.transform.position + outward * standOff - right * 0.24f;
            Vector3 local = village.transform.InverseTransformPoint(world);
            local.y = VillageMeshKit.SnowHeight(local.x, local.z);
            sign.transform.position = village.transform.TransformPoint(local);
            sign.transform.rotation = Quaternion.LookRotation(outward, Vector3.up);
        }

        static void SyncMaguireBackPlate()
        {
            var sign = GameObject.Find("MAGUIRE Sign");
            if (sign == null)
                return;

            Transform plate = sign.transform.Find("Board");
            Transform back = sign.transform.Find("Board Back");
            if (plate == null || back == null)
                return;

            var filter = back.GetComponent<MeshFilter>();
            if (filter != null)
                filter.sharedMesh = VillageLook.SignQuad(false);
            back.localRotation = Quaternion.identity;
        }

        static void ClearSignSightlines()
        {
            string[] signs =
            {
                "DAVE & DORI", "ROBERT", "SHARON", "ALAN HARVEY", "JOHN HARVEY", "KAREN & MIKE", "DENISE",
                "HARVEY Sign", "BROOKS Entrance", "MAGUIRE Sign"
            };

            foreach (var transform in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                if (transform == null)
                    continue;

                string n = transform.name;
                bool mover = n.Contains("Lamp") || n.StartsWith("Loop Cane") || n.Contains("Path Lamp")
                    || n.Contains("Shrub") || n.Contains("Hedge") || n.Contains("Tree") || n.Contains("Palm")
                    || n.Contains("Snowman") || n.Contains("Mailbox") || n.Contains("Gift") || n.Contains("Fence");
                if (!mover)
                    continue;
                if (transform.parent != null && (transform.parent.name.Contains("Lamp") || transform.parent.name.Contains("Tree")
                    || transform.parent.name.Contains("Shrub") || transform.parent.name.Contains("Palm")
                    || transform.parent.name.Contains("Snowman") || transform.parent.name.Contains("Mailbox")
                    || transform.parent.name.Contains("Gift") || transform.parent.name.Contains("Fence")))
                    continue;
                if (n == "Communal Christmas Tree" || n == "Cowboy Christmas Tree")
                    continue;

                foreach (string signName in signs)
                {
                    var sign = GameObject.Find(signName);
                    if (sign == null)
                        continue;

                    Vector3 toMover = transform.position - sign.transform.position;
                    toMover.y = 0f;
                    Transform front = sign.transform.Find("Name Plate")
                        ?? sign.transform.Find("Board")
                        ?? sign.transform.Find("BROOKS Plaque");
                    Vector3 view = front != null ? -front.forward : sign.transform.forward;
                    view.y = 0f;
                    if (view.sqrMagnitude < 0.0001f)
                        continue;
                    view.Normalize();

                    float along = Vector3.Dot(toMover, view);
                    Vector3 lateral = toMover - view * along;
                    float reach = n.Contains("Tree") || n.Contains("Palm") ? 0.92f : 0.68f;
                    float width = n.Contains("Tree") || n.Contains("Palm") ? 0.26f : 0.20f;
                    if (along < -0.06f || along > reach || lateral.magnitude > width)
                        continue;

                    Vector3 side = lateral.sqrMagnitude > 0.0001f ? lateral.normalized : sign.transform.right;
                    float clear = n.Contains("Tree") || n.Contains("Palm") ? 0.32f : 0.24f;
                    transform.position += side * (clear - lateral.magnitude + 0.03f);
                    if (n.Contains("Tree") || n.Contains("Palm"))
                        SeatTree(transform);
                    else
                        SeatOnSnow(transform.gameObject, 0.03f);
                }
            }
        }

        static void ShiftLoopLampsOffEntrances()
        {
            string[] homes =
            {
                "David and Dori Retreat", "Robert Residence", "Sharon Hawaiian Residence",
                "Alan Harvey Residence", "John Harvey Residence", "Karen and Mike Ranch",
                "Denise Brooks Residence"
            };

            var village = GameObject.Find("Village");
            if (village == null)
                return;

            for (int i = 0; i < 8; i++)
            {
                var lamp = GameObject.Find("Loop Lamp " + i);
                if (lamp == null)
                    continue;

                foreach (string homeName in homes)
                {
                    var home = GameObject.Find(homeName);
                    if (home == null)
                        continue;

                    Vector3 outward = -home.transform.forward;
                    outward.y = 0f;
                    outward.Normalize();
                    Vector3 door = home.transform.position + outward * 0.18f;
                    Vector3 delta = lamp.transform.position - door;
                    delta.y = 0f;
                    if (delta.magnitude > 0.16f)
                        continue;

                    Vector3 tangent = Vector3.Cross(Vector3.up, village.transform.InverseTransformPoint(lamp.transform.position));
                    tangent.y = 0f;
                    if (tangent.sqrMagnitude < 0.0001f)
                        tangent = home.transform.right;
                    tangent.Normalize();
                    lamp.transform.position += tangent * 0.12f;
                    SeatOnSnow(lamp, 0.03f);
                }
            }
        }

        static void SeatPalmsBesideHomes()
        {
            SeatPalmBesideHome("Sharon Palm A", "Sharon Hawaiian Residence", -0.36f, 0.12f, 0.56f);
            SeatPalmBesideHome("Sharon Palm B", "Sharon Hawaiian Residence", 0.36f, 0.14f, 0.52f);
            SeatPalmBesideHome("Sharon Tropical Tree", "Sharon Hawaiian Residence", -0.38f, 0.10f, 0.56f);
            SeatPalmBesideHome("Denise Palm A", "Denise Brooks Residence", -0.36f, 0.12f, 0.56f);
            SeatPalmBesideHome("Denise Palm B", "Denise Brooks Residence", 0.36f, 0.14f, 0.54f);
        }

        static void SeatPalmBesideHome(string palmName, string homeName, float side, float back, float scale)
        {
            var palm = GameObject.Find(palmName);
            var home = GameObject.Find(homeName);
            var village = GameObject.Find("Village");
            if (palm == null || home == null || village == null)
                return;

            Vector3 world = home.transform.position + home.transform.right * side + home.transform.forward * back;
            Vector3 local = village.transform.InverseTransformPoint(world);
            local.y = VillageMeshKit.FootprintY(local.x, local.z, 0.06f);
            palm.transform.position = village.transform.TransformPoint(local);
            palm.transform.rotation = home.transform.rotation * Quaternion.Euler(0f, side < 0f ? -18f : 16f, 0f);
            palm.transform.localScale = Vector3.one * scale;
        }

        static void ClearHomeFrontCorridors()
        {
            string[] homes =
            {
                "David and Dori Retreat", "Robert Residence", "Sharon Hawaiian Residence",
                "Alan Harvey Residence", "John Harvey Residence", "Karen and Mike Ranch",
                "Denise Brooks Residence"
            };

            foreach (string homeName in homes)
            {
                var home = GameObject.Find(homeName);
                if (home == null)
                    continue;

                Vector3 outward = -home.transform.forward;
                outward.y = 0f;
                if (outward.sqrMagnitude < 0.0001f)
                    outward = Vector3.back;
                outward.Normalize();

                foreach (Transform tree in CollectTrees())
                {
                    Vector3 toTree = tree.position - home.transform.position;
                    toTree.y = 0f;
                    float along = Vector3.Dot(toTree, outward);
                    Vector3 lateral = toTree - outward * along;
                    if (along < -0.04f || along > 1.20f || lateral.magnitude > 0.58f)
                        continue;

                    Vector3 side = lateral.sqrMagnitude > 0.0001f ? lateral.normalized : home.transform.right;
                    tree.position = home.transform.position + outward * Mathf.Clamp(along, 0.08f, 0.42f) + side * 0.72f;
                    SeatTree(tree);
                }

                foreach (Transform palm in CollectPalms())
                {
                    Vector3 toPalm = palm.position - home.transform.position;
                    toPalm.y = 0f;
                    float along = Vector3.Dot(toPalm, outward);
                    Vector3 lateral = toPalm - outward * along;
                    if (along < -0.04f || along > 0.88f || lateral.magnitude > 0.30f)
                        continue;

                    Vector3 side = lateral.sqrMagnitude > 0.0001f ? lateral.normalized : home.transform.right;
                    palm.position = home.transform.position + home.transform.right * (Vector3.Dot(side, home.transform.right) < 0f ? -0.28f : 0.28f)
                        + home.transform.forward * 0.10f;
                    SeatOnSnow(palm.gameObject, 0.04f);
                }
            }
        }

        static void ClearPatioShrubs()
        {
            var patio = GameObject.Find("Denise Patio");
            var denise = GameObject.Find("Denise Brooks Residence");
            if (patio == null || denise == null)
                return;

            foreach (var transform in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                if (transform == null)
                    continue;
                string n = transform.name;
                if (!n.Contains("Shrub") && !n.Contains("Hedge") && !n.Contains("Palm"))
                    continue;
                if (n == "VillageShrub" && transform.GetComponent<MeshFilter>() != null)
                    continue;
                if (transform.parent != null && (transform.parent.name.Contains("Shrub") || transform.parent.name.Contains("Hedge") || transform.parent.name.Contains("Palm")))
                    continue;

                Vector3 delta = transform.position - patio.transform.position;
                delta.y = 0f;
                if (delta.magnitude > 0.42f)
                    continue;

                Vector3 push = delta.sqrMagnitude > 0.0001f ? delta.normalized : denise.transform.right;
                transform.position = patio.transform.position + push * 0.48f;
                SeatOnSnow(transform.gameObject, 0.03f);
            }
        }

        static void SeparateSignsFromClutter()
        {
            string[] signs =
            {
                "DAVE & DORI", "ROBERT", "SHARON", "ALAN HARVEY", "JOHN HARVEY", "KAREN & MIKE", "DENISE",
                "HARVEY Sign", "BROOKS Entrance", "MAGUIRE Sign"
            };

            foreach (var transform in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                if (transform == null)
                    continue;
                string n = transform.name;
                bool mover = n.Contains("Lamp") || n.StartsWith("Loop Cane") || n.StartsWith("Snow Drift")
                    || n.StartsWith("Stoop Snow") || (n.Contains("Shrub") && !(n == "VillageShrub" && transform.GetComponent<MeshFilter>() != null))
                    || n.Contains("Snowman")
                    || n.Contains("Mailbox") || n.Contains("Gift");
                if (!mover)
                    continue;
                if (transform.parent != null && (transform.parent.name.Contains("Lamp") || transform.parent.name.Contains("Cane")
                    || transform.parent.name.Contains("Shrub") || transform.parent.name.Contains("Snow")))
                    continue;

                foreach (string signName in signs)
                {
                    var sign = GameObject.Find(signName);
                    if (sign == null)
                        continue;

                    Vector3 delta = transform.position - sign.transform.position;
                    delta.y = 0f;
                    float min = n.Contains("Lamp") || n.Contains("Snowman") ? 0.22f : 0.18f;
                    if (delta.magnitude >= min)
                        continue;

                    Vector3 push = delta.sqrMagnitude > 0.0001f ? delta.normalized : sign.transform.right;
                    transform.position = sign.transform.position + push * (min + 0.02f);
                    SeatOnSnow(transform.gameObject, 0.03f);
                }
            }
        }

        static void ClearFrontSightlines()
        {
            NudgePropBesideHome("Maguire Path Lamp", "Karen and Mike Ranch", -0.56f, 0.10f);
            NudgePropBesideHome("Snowman Maguire", "Karen and Mike Ranch", 0.34f, 0.22f);
            NudgePropBesideHome("Snowman John", "John Harvey Residence", 0.32f, 0.16f);
            NudgePropBesideHome("Snowman Alan", "Alan Harvey Residence", -0.30f, 0.16f);
            NudgePropBesideHome("Loop Lamp 2", "Karen and Mike Ranch", -0.48f, 0.28f);
        }

        static void NudgePropBesideHome(string propName, string homeName, float side, float front)
        {
            var prop = GameObject.Find(propName);
            var home = GameObject.Find(homeName);
            if (prop == null || home == null)
                return;

            Vector3 outward = -home.transform.forward;
            outward.y = 0f;
            if (outward.sqrMagnitude < 0.0001f)
                outward = Vector3.back;
            outward.Normalize();

            PlaceLampBesideHome(propName, homeName, side, front);
        }

        static void ClearPatioTrees()
        {
            var patio = GameObject.Find("Denise Patio");
            var denise = GameObject.Find("Denise Brooks Residence");
            if (patio == null || denise == null)
                return;

            foreach (Transform tree in CollectTrees())
            {
                Vector3 delta = tree.position - patio.transform.position;
                delta.y = 0f;
                if (delta.magnitude > 0.62f)
                    continue;

                Vector3 push = delta.sqrMagnitude > 0.0001f ? delta.normalized : denise.transform.right;
                tree.position = patio.transform.position + push * 0.66f;
                SeatTree(tree);
            }

            string[] palms = { "Denise Palm A", "Denise Palm B" };
            foreach (string palmName in palms)
            {
                var palm = GameObject.Find(palmName);
                if (palm == null)
                    continue;

                Vector3 delta = palm.transform.position - patio.transform.position;
                delta.y = 0f;
                if (delta.magnitude > 0.58f)
                    continue;

                Vector3 push = delta.sqrMagnitude > 0.0001f ? delta.normalized : denise.transform.right;
                palm.transform.position = patio.transform.position + push * 0.64f;
                SeatOnSnow(palm, 0.04f);
            }
        }

        static void SoftenWindowGlow()
        {
            SoftenEmission("Assets/Materials/Village/VillageWarmWindow.mat", new Color(1.42f, 0.82f, 0.30f));
            SoftenEmission("Assets/Materials/Village/VillageHarveyWindow.mat", new Color(1.36f, 0.76f, 0.28f));
            SoftenEmission("Assets/Materials/Village/VillageRanchWindow.mat", new Color(1.32f, 0.74f, 0.26f));
            SoftenEmission("Assets/Materials/Village/DeniseWarmWindow.mat", new Color(0.78f, 0.46f, 0.18f));
            SoftenEmission("Assets/Materials/Village/VillageCoolWindow.mat", new Color(0.42f, 0.72f, 1.12f));
            SoftenEmission("Assets/Materials/Village/VillageLantern.mat", new Color(1.18f, 0.74f, 0.30f));

            var denise = GameObject.Find("Denise Brooks Residence");
            if (denise == null)
                return;

            foreach (var light in denise.GetComponentsInChildren<Light>(true))
            {
                if (light.type != LightType.Point)
                    continue;

                bool interior = light.name.Contains("Interior");
                bool patio = light.name.Contains("Patio") || light.name.Contains("Porch") || light.name.Contains("Yard");
                float cap = interior ? 0.36f : patio ? 0.48f : 0.40f;
                float range = interior ? 0.056f : patio ? 0.09f : 0.08f;
                light.intensity = Mathf.Min(light.intensity, cap);
                light.range = Mathf.Min(Mathf.Max(light.range, range * 0.8f), range);
            }
        }

        static void LightMaguirePorch()
        {
            var ranch = GameObject.Find("Karen and Mike Ranch");
            if (ranch == null)
                return;

            Transform existing = ranch.transform.Find("Porch Fill Light");
            Light light;
            if (existing == null)
            {
                var go = new GameObject("Porch Fill Light");
                go.transform.SetParent(ranch.transform, false);
                go.transform.localPosition = new Vector3(0.00f, 0.046f, -0.092f);
                light = go.AddComponent<Light>();
            }
            else
            {
                light = existing.GetComponent<Light>();
                if (light == null)
                    light = existing.gameObject.AddComponent<Light>();
            }

            light.type = LightType.Point;
            light.color = new Color(1f, 0.82f, 0.56f);
            light.intensity = 0.92f;
            light.range = 0.18f;
            light.shadows = LightShadows.None;
            light.renderMode = LightRenderMode.ForcePixel;

            Transform extra = ranch.transform.Find("Porch Fill Light B");
            Light fillB;
            if (extra == null)
            {
                var goB = new GameObject("Porch Fill Light B");
                goB.transform.SetParent(ranch.transform, false);
                goB.transform.localPosition = new Vector3(0.04f, 0.038f, -0.118f);
                fillB = goB.AddComponent<Light>();
            }
            else
            {
                fillB = extra.GetComponent<Light>();
                if (fillB == null)
                    fillB = extra.gameObject.AddComponent<Light>();
            }

            fillB.type = LightType.Point;
            fillB.color = new Color(1f, 0.78f, 0.50f);
            fillB.intensity = 1.18f;
            fillB.range = 0.22f;
            fillB.shadows = LightShadows.None;
            fillB.renderMode = LightRenderMode.ForcePixel;

            light.intensity = 0.62f;
            light.range = 0.18f;
            light.transform.localPosition = new Vector3(0.00f, 0.034f, -0.100f);
            fillB.intensity = 0.48f;
            fillB.range = 0.16f;
            fillB.transform.localPosition = new Vector3(0.05f, 0.030f, -0.112f);

            Transform spotT = ranch.transform.Find("Porch Spot");
            Light spot;
            if (spotT == null)
            {
                var goS = new GameObject("Porch Spot");
                goS.transform.SetParent(ranch.transform, false);
                goS.transform.localPosition = new Vector3(0.00f, 0.078f, -0.086f);
                goS.transform.localRotation = Quaternion.Euler(78f, 0f, 0f);
                spot = goS.AddComponent<Light>();
            }
            else
            {
                spot = spotT.GetComponent<Light>();
                if (spot == null)
                    spot = spotT.gameObject.AddComponent<Light>();
                spotT.localPosition = new Vector3(0.00f, 0.078f, -0.086f);
                spotT.localRotation = Quaternion.Euler(78f, 0f, 0f);
            }

            spot.type = LightType.Spot;
            spot.color = new Color(1f, 0.80f, 0.52f);
            spot.intensity = 0.72f;
            spot.range = 0.22f;
            spot.spotAngle = 84f;
            spot.innerSpotAngle = 48f;
            spot.shadows = LightShadows.None;
            spot.renderMode = LightRenderMode.ForcePixel;
        }

        static void LightSharonLanai()
        {
            var sharon = GameObject.Find("Sharon Hawaiian Residence");
            if (sharon == null)
                return;

            foreach (var light in sharon.GetComponentsInChildren<Light>(true))
            {
                if (light.name.Contains("Lanai") || light.name.Contains("Library") || light.name.Contains("Desk") || light.name.Contains("Interior"))
                {
                    light.enabled = true;
                    light.range = Mathf.Clamp(light.range, 0.12f, light.type == LightType.Spot ? 0.22f : 0.18f);
                    light.intensity = Mathf.Clamp(light.intensity, 0.42f, light.type == LightType.Spot ? 0.78f : 0.62f);
                    if (light.shadows != LightShadows.None)
                        light.shadowStrength = Mathf.Min(light.shadowStrength, 0.28f);
                }
            }

            Transform fillT = sharon.transform.Find("Lanai Fill Light");
            Light fill;
            if (fillT == null)
            {
                var go = new GameObject("Lanai Fill Light");
                go.transform.SetParent(sharon.transform, false);
                go.transform.localPosition = new Vector3(0.00f, 0.042f, -0.028f);
                fill = go.AddComponent<Light>();
            }
            else
            {
                fill = fillT.GetComponent<Light>();
                if (fill == null)
                    fill = fillT.gameObject.AddComponent<Light>();
            }

            fill.type = LightType.Point;
            fill.color = new Color(1f, 0.78f, 0.50f);
            fill.intensity = 0.52f;
            fill.range = 0.16f;
            fill.shadows = LightShadows.None;
            fill.renderMode = LightRenderMode.ForcePixel;
        }

        static void SoftenEmission(string path, Color emission)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
                return;
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emission);
            EditorUtility.SetDirty(mat);
        }

        static void MirrorBackPlate(string objectName, string childName)
        {
            var go = GameObject.Find(objectName);
            if (go == null)
                return;

            Transform back = go.transform.Find(childName);
            if (back == null && go.transform.parent != null)
                back = go.transform.parent.Find(childName);
            MirrorNamedBack(back);
        }

        static void MirrorNamedBack(string name)
        {
            var go = GameObject.Find(name);
            if (go != null)
                MirrorNamedBack(go.transform);
        }

        static void MirrorNamedBack(Transform back)
        {
            if (back == null)
                return;
            var filter = back.GetComponent<MeshFilter>();
            if (filter != null)
                filter.sharedMesh = VillageLook.SignQuad(false);
            back.localRotation = Quaternion.Euler(0f, 180f, 0f);
        }

        static void FaceHouseSidePlate(string objectName, string childName)
        {
            var go = GameObject.Find(objectName);
            if (go == null)
                return;

            Transform back = go.transform.Find(childName);
            if (back == null)
                return;

            var filter = back.GetComponent<MeshFilter>();
            if (filter != null)
                filter.sharedMesh = VillageLook.SignQuad(false);
            back.localRotation = Quaternion.identity;
        }

        static void PlaceLampBesideHome(string lampName, string homeName, float side, float front)
        {
            var lamp = GameObject.Find(lampName);
            var home = GameObject.Find(homeName);
            var village = GameObject.Find("Village");
            if (lamp == null || home == null || village == null)
                return;

            Vector3 outward = -home.transform.forward;
            outward.y = 0f;
            if (outward.sqrMagnitude < 0.0001f)
                outward = Vector3.back;
            outward.Normalize();
            Vector3 right = home.transform.right;
            right.y = 0f;
            right.Normalize();

            Vector3 world = home.transform.position + outward * front + right * side;
            Vector3 local = village.transform.InverseTransformPoint(world);
            local.y = VillageMeshKit.FootprintY(local.x, local.z, 0.04f);
            lamp.transform.position = village.transform.TransformPoint(local);
            lamp.transform.rotation = home.transform.rotation;
        }

        static void PlaceAlongLot(string name, float angleDeg, float radius, float yaw, float scale)
        {
            var go = GameObject.Find(name);
            var village = GameObject.Find("Village");
            if (go == null || village == null)
                return;

            float rad = angleDeg * Mathf.Deg2Rad;
            float x = Mathf.Sin(rad) * radius;
            float z = Mathf.Cos(rad) * radius;
            float y = VillageMeshKit.FootprintY(x, z, 0.06f);
            go.transform.position = village.transform.TransformPoint(new Vector3(x, y, z));
            go.transform.rotation = village.transform.rotation * Quaternion.Euler(0f, yaw, 0f);
            if (scale > 0f)
                go.transform.localScale = Vector3.one * scale;
        }

        static void SeatOnSnow(GameObject go, float radius)
        {
            var village = GameObject.Find("Village");
            if (go == null || village == null)
                return;

            Vector3 local = village.transform.InverseTransformPoint(go.transform.position);
            local.y = VillageMeshKit.FootprintY(local.x, local.z, radius);
            go.transform.position = village.transform.TransformPoint(local);
        }

        static void SeatTree(Transform tree)
        {
            var interior = GameObject.Find("Interior");
            if (tree == null || interior == null)
                return;

            Vector3 local = interior.transform.InverseTransformPoint(tree.position);
            float radius = Mathf.Sqrt(local.x * local.x + local.z * local.z);
            const float maxRadius = 1.14f;
            const float minRadius = 0.92f;
            if (radius > maxRadius)
            {
                float scale = maxRadius / radius;
                local.x *= scale;
                local.z *= scale;
            }
            else if (radius < minRadius && radius > 0.0001f)
            {
                float scale = minRadius / radius;
                local.x *= scale;
                local.z *= scale;
            }

            local.y = VillageMeshKit.SnowHeight(local.x, local.z);
            tree.position = interior.transform.TransformPoint(local);
        }

        static void SeparateStackedTrees()
        {
            var trees = CollectTrees();
            var interior = GameObject.Find("Interior");
            if (interior == null)
                return;

            for (int i = 0; i < trees.Count; i++)
            {
                if (trees[i] == null)
                    continue;
                for (int j = i + 1; j < trees.Count; j++)
                {
                    if (trees[j] == null)
                        continue;
                    Vector3 delta = trees[j].position - trees[i].position;
                    delta.y = 0f;
                    if (delta.magnitude >= 0.16f)
                        continue;

                    Vector3 push = delta.sqrMagnitude > 0.0001f ? delta.normalized : Vector3.right;
                    trees[j].position += push * (0.18f - delta.magnitude);
                    SeatTree(trees[j]);
                }

                SeatTree(trees[i]);
            }
        }

        static void PushLampOffSign(string lampName, string signName, float minDistance)
        {
            var lamp = GameObject.Find(lampName);
            var sign = GameObject.Find(signName);
            if (lamp == null || sign == null)
                return;

            Vector3 delta = lamp.transform.position - sign.transform.position;
            delta.y = 0f;
            if (delta.magnitude >= minDistance)
                return;

            Vector3 side = sign.transform.right;
            side.y = 0f;
            if (side.sqrMagnitude < 0.0001f)
                side = Vector3.right;
            side.Normalize();
            if (Vector3.Dot(delta, side) < 0f)
                side = -side;
            lamp.transform.position = sign.transform.position + side * minDistance;
            SeatOnSnow(lamp, 0.03f);
        }

        static void NudgeAway(string moverName, string anchorName, float minDistance)
        {
            var mover = GameObject.Find(moverName);
            var anchor = GameObject.Find(anchorName);
            if (mover == null || anchor == null)
                return;

            Vector3 delta = mover.transform.position - anchor.transform.position;
            delta.y = 0f;
            if (delta.magnitude >= minDistance)
                return;

            Vector3 push = delta.sqrMagnitude > 0.0001f ? delta.normalized : Vector3.right;
            mover.transform.position += push * (minDistance - delta.magnitude + 0.01f);
            SeatOnSnow(mover, 0.03f);
        }

        static void EnsureBackBoard(string objectName, Material mat, float width, float height, float y, bool marker = false)
        {
            var go = GameObject.Find(objectName);
            if (go == null || mat == null)
                return;

            Transform parent = marker ? go.transform.parent : go.transform;
            if (parent == null)
                parent = go.transform;

            if (parent.Find("Board Back") != null || parent.Find("BROOKS Plaque Back") != null)
                return;

            string backName = objectName + " Back";
            Transform existing = parent.Find(backName);
            if (existing != null)
                Object.DestroyImmediate(existing.gameObject);

            var back = new GameObject(backName);
            back.transform.SetParent(parent, false);
            if (marker)
            {
                back.transform.localPosition = go.transform.localPosition + new Vector3(0f, 0f, 0.008f);
                back.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                back.transform.localScale = go.transform.localScale;
            }
            else
            {
                back.transform.localPosition = new Vector3(0f, y, 0.005f);
                back.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                back.transform.localScale = new Vector3(width, height, 1f);
            }

            back.AddComponent<MeshFilter>().sharedMesh = VillageLook.SignQuad(false);
            back.AddComponent<MeshRenderer>().sharedMaterial = mat;
        }

        static void CullSign(string materialName)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Village/" + materialName + ".mat");
            if (mat == null)
                return;
            mat.SetFloat("_Cull", 2f);
            mat.doubleSidedGI = false;
            EditorUtility.SetDirty(mat);
        }

        static void PlaceShrubIfMissing(Transform parent, string name, float x, float z, float yaw, float scale)
        {
            if (GameObject.Find(name) != null)
            {
                SeatOnSnow(GameObject.Find(name), 0.03f);
                return;
            }

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Village/VillageShrub.prefab");
            if (prefab == null)
                return;

            float y = VillageMeshKit.FootprintY(x, z, 0.04f);
            var shrub = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            shrub.name = name;
            shrub.transform.SetParent(parent, false);
            shrub.transform.localPosition = new Vector3(x, y, z);
            shrub.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            shrub.transform.localScale = Vector3.one * scale;
        }

        static void AddShadow(Transform parent, GameObject target, Material mat, Mesh disc, float sx, float sz)
        {
            if (target == null)
                return;

            var village = GameObject.Find("Village");
            if (village == null)
                return;

            Vector3 world = target.transform.position;
            var renderers = target.GetComponentsInChildren<Renderer>();
            if (renderers != null && renderers.Length > 0)
            {
                Bounds bounds = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++)
                    bounds.Encapsulate(renderers[i].bounds);
                world = new Vector3(bounds.center.x, target.transform.position.y, bounds.center.z);
            }

            Vector3 local = village.transform.InverseTransformPoint(world);
            local.y = VillageMeshKit.SnowHeight(local.x, local.z) + 0.0015f;
            var go = new GameObject(target.name + " Contact");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = local;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = new Vector3(sx, 1f, sz);
            go.AddComponent<MeshFilter>().sharedMesh = disc;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = mat;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        static Material ContactShadowMaterial()
        {
            const string path = "Assets/Materials/Village/ContactShadow.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (mat == null)
            {
                mat = new Material(shader) { name = "ContactShadow" };
                AssetDatabase.CreateAsset(mat, path);
            }

            mat.shader = shader;
            mat.SetColor("_BaseColor", new Color(0.05f, 0.07f, 0.11f, 0.70f));
            mat.SetTexture("_BaseMap", ContactShadowTexture());
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_Cull", 2f);
            mat.SetFloat("_ZWrite", 0f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            mat.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = 3000;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        static Texture2D ContactShadowTexture()
        {
            const string path = "Assets/Textures/Village/ContactShadow.png";
            var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (existing != null)
                return existing;

            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (x + 0.5f) / size * 2f - 1f;
                    float v = (y + 0.5f) / size * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v);
                    float a = Mathf.Clamp01(1f - r);
                    a = a * a * (3f - 2f * a);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }

            tex.Apply();
            System.IO.Directory.CreateDirectory("Assets/Textures/Village");
            System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.sRGBTexture = false;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static Mesh ContactDisc()
        {
            const string path = "Assets/Meshes/Village/ContactDisc.asset";
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh != null)
                return mesh;

            const int segs = 24;
            var verts = new Vector3[segs + 1];
            var norms = new Vector3[segs + 1];
            var uvs = new Vector2[segs + 1];
            var tris = new int[segs * 3];
            verts[0] = Vector3.zero;
            norms[0] = Vector3.up;
            uvs[0] = new Vector2(0.5f, 0.5f);
            for (int i = 0; i < segs; i++)
            {
                float a = i / (float)segs * Mathf.PI * 2f;
                verts[i + 1] = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                norms[i + 1] = Vector3.up;
                uvs[i + 1] = new Vector2(Mathf.Cos(a) * 0.5f + 0.5f, Mathf.Sin(a) * 0.5f + 0.5f);
                tris[i * 3] = 0;
                tris[i * 3 + 1] = i + 1;
                tris[i * 3 + 2] = i + 1 == segs ? 1 : i + 2;
            }

            mesh = new Mesh { name = "ContactDisc" };
            mesh.vertices = verts;
            mesh.normals = norms;
            mesh.uv = uvs;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        static List<Transform> CollectTrees()
        {
            var roots = new List<Transform>();
            var landscape = GameObject.Find("Landscape Trees");
            var edge = GameObject.Find("Village Edge Trees");
            if (landscape != null)
            {
                foreach (Transform child in landscape.transform)
                    roots.Add(child);
            }

            if (edge != null)
            {
                foreach (Transform child in edge.transform)
                    roots.Add(child);
            }

            return roots;
        }

        static List<Transform> CollectPalms()
        {
            var roots = new List<Transform>();
            string[] named =
            {
                "Sharon Palm A", "Sharon Palm B", "Sharon Tropical Tree",
                "Denise Palm A", "Denise Palm B"
            };
            foreach (string name in named)
            {
                var go = GameObject.Find(name);
                if (go != null)
                    roots.Add(go.transform);
            }

            return roots;
        }
    }
}
