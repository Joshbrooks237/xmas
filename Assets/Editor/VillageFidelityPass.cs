using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Raises village geometry, materials, lighting, and home name signs above
    /// the earlier low-poly pass without rebuilding Sharon's pavilion.
    /// </summary>
    public static class VillageFidelityPass
    {
        const string ScenePath = "Assets/Scenes/SnowGlobe.unity";

        public static void Apply()
        {
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            var palette = VillageLook.CreatePalette();
            UpgradeMaterials();
            UpgradeSnowTerrain();
            VillageArchitecture.RebuildFamilyHomes(palette);
            RebuildDenise(palette);
            RebuildEvergreenAssets();
            RebuildVillageProps(palette);
            VillageNeighborhoodBuild.RebuildStreets();
            DressHomes(palette);
            RebuildMaguireYard(palette);
            PlaceHomeNames(palette);
            VillageNeighborhoodBuild.RestoreAndContainTrees();
            ClearHomeFronts();
            KeepTreesInsideGlobe();
            UpgradeLighting();
            UpgradeUrp();

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
            AssetDatabase.SaveAssets();
        }

        static void UpgradeMaterials()
        {
            Texture2D needle = SaveOrReplaceTex("EvergreenNeedle", () => NeedleAlbedo(512), () => NeedleNormal(512));
            Texture2D bark = SaveOrReplaceTex("BarkGrain", () => BarkAlbedo(512), () => BarkNormal(512));
            Texture2D shingle = SaveOrReplaceTex("RoofShingle", () => ShingleAlbedo(512), () => ShingleNormal(512));
            Texture2D timber = SaveOrReplaceTex("TimberFine", () => TimberAlbedo(512), () => TimberNormal(512));
            Texture2D stone = SaveOrReplaceTex("StoneFine", () => StoneAlbedo(512), () => StoneNormal(512));

            BindLit("Assets/Materials/Evergreen.mat", new Color(0.46f, 0.66f, 0.40f), 0f, 0.18f, needle, 0.28f);
            BindLit("Assets/Materials/Bark.mat", new Color(0.92f, 0.80f, 0.66f), 0.02f, 0.18f, bark, 0.36f);
            BindLit("Assets/Materials/Village/VillageShingle.mat", new Color(0.94f, 0.84f, 0.74f), 0.04f, 0.20f, shingle, 0.28f);
            BindLit("Assets/Materials/Village/VillageTimber.mat", new Color(1.00f, 0.92f, 0.80f), 0.03f, 0.30f, timber, 0.22f);
            BindLit("Assets/Materials/Village/VillageCedar.mat", new Color(1.00f, 0.88f, 0.72f), 0.03f, 0.28f, timber, 0.20f);
            BindLit("Assets/Materials/Village/VillageStone.mat", new Color(0.96f, 0.93f, 0.86f), 0.04f, 0.24f, stone, 0.24f);
            BindLit("Assets/Materials/Village/VillageShrub.mat", new Color(0.62f, 0.80f, 0.52f), 0.02f, 0.20f, needle, 0.26f);
            BindLit("Assets/Materials/Village/VillageDarkTimber.mat", new Color(0.50f, 0.34f, 0.20f), 0.04f, 0.26f, timber, 0.18f);
            RestoreSnowMaterial();
            BindLit("Assets/Materials/Village/DeniseRoof.mat", new Color(0.90f, 0.62f, 0.48f), 0.06f, 0.26f, shingle, 0.32f);
            BindLit("Assets/Materials/Village/DeniseStucco.mat", new Color(0.94f, 0.90f, 0.82f), 0.02f, 0.32f, stone, 0.16f);
            BindLit("Assets/Materials/Village/DeniseStuccoWarm.mat", new Color(0.96f, 0.88f, 0.74f), 0.02f, 0.30f, stone, 0.14f);
            SetTiling("Assets/Materials/Evergreen.mat", 2.4f);
            SetTiling("Assets/Materials/Bark.mat", 1.8f);
            SetTiling("Assets/Materials/Village/VillageTimber.mat", 1.6f);
            SetTiling("Assets/Materials/Village/VillageCedar.mat", 1.6f);
            SetTiling("Assets/Materials/Village/VillageStone.mat", 1.4f);
            SetTiling("Assets/Materials/Village/VillageShingle.mat", 2.2f);

            Texture2D brick = VillageLook.BrickPathTexture();
            BindLit("Assets/Materials/Village/VillageStreet.mat", new Color(0.92f, 0.78f, 0.68f), 0.03f, 0.30f, brick, 0.18f);
            BindLit("Assets/Materials/Village/VillageSidewalk.mat", new Color(0.90f, 0.86f, 0.78f), 0.03f, 0.28f, stone, 0.16f);
            SetTiling("Assets/Materials/Village/VillageStreet.mat", 1.8f);
            Tune("Assets/Materials/Village/VillagePath.mat", 0.03f, 0.20f);
            Tune("Assets/Materials/AntiqueGold.mat", 1f, 0.78f);
            Tune("Assets/Materials/Walnut.mat", 0.08f, 0.46f);
            Tune("Assets/Materials/Marble.mat", 0.16f, 0.74f);
        }

        static void RebuildEvergreenAssets()
        {
            Mesh foliageMesh = CreateFirFoliage(0.62f, 0.20f, 10, 48, false);
            foliageMesh.name = "EvergreenFoliage";
            Mesh snowMesh = CreateFirFoliage(0.62f, 0.20f, 10, 48, true);
            snowMesh.name = "EvergreenSnowCap";
            Mesh trunkMesh = CreateTaperedTrunk(0.028f, 0.012f, 0.22f, 20);
            trunkMesh.name = "EvergreenTrunk";

            Mesh foliage = SnowGlobeAssetFactory.SaveMesh(foliageMesh, "EvergreenFoliage");
            Mesh snowCap = SnowGlobeAssetFactory.SaveMesh(snowMesh, "EvergreenSnowCap");
            Mesh trunk = SnowGlobeAssetFactory.SaveMesh(trunkMesh, "EvergreenTrunk");
            foliage.name = "EvergreenFoliage";
            snowCap.name = "EvergreenSnowCap";
            trunk.name = "EvergreenTrunk";
            EditorUtility.SetDirty(foliage);
            EditorUtility.SetDirty(snowCap);
            EditorUtility.SetDirty(trunk);

            Material evergreen = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Evergreen.mat");
            Material snow = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Snow.mat");
            Material bark = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Bark.mat");

            const string prefabPath = "Assets/Prefabs/EvergreenTree.prefab";
            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                ApplyEvergreenHierarchy(root, foliage, snowCap, trunk, evergreen, snow, bark);
                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }

            RefreshSceneEvergreens(foliage, snowCap, trunk, evergreen, snow, bark);
        }

        static void ApplyEvergreenHierarchy(GameObject root, Mesh foliage, Mesh snowCap, Mesh trunk, Material evergreen, Material snow, Material bark)
        {
            Transform trunkT = root.transform.Find("Trunk");
            if (trunkT != null)
            {
                trunkT.localPosition = Vector3.zero;
                trunkT.localRotation = Quaternion.identity;
                trunkT.localScale = Vector3.one;
                var filter = trunkT.GetComponent<MeshFilter>();
                if (filter != null)
                    filter.sharedMesh = trunk;
                var renderer = trunkT.GetComponent<MeshRenderer>();
                if (renderer != null)
                    renderer.sharedMaterial = bark;
            }

            Transform foliageT = root.transform.Find("Foliage0");
            if (foliageT == null)
            {
                var foliageGo = new GameObject("Foliage0");
                foliageGo.transform.SetParent(root.transform, false);
                foliageGo.AddComponent<MeshFilter>();
                foliageGo.AddComponent<MeshRenderer>();
                foliageT = foliageGo.transform;
            }

            foliageT.localPosition = Vector3.zero;
            foliageT.localRotation = Quaternion.identity;
            foliageT.localScale = Vector3.one;
            foliageT.GetComponent<MeshFilter>().sharedMesh = foliage;
            foliageT.GetComponent<MeshRenderer>().sharedMaterial = evergreen;
            foliageT.gameObject.SetActive(true);

            Transform capT = foliageT.Find("SnowCap0");
            if (capT == null)
            {
                var cap = new GameObject("SnowCap0");
                cap.transform.SetParent(foliageT, false);
                cap.AddComponent<MeshFilter>();
                cap.AddComponent<MeshRenderer>();
                capT = cap.transform;
            }

            capT.localPosition = Vector3.zero;
            capT.localRotation = Quaternion.identity;
            capT.localScale = Vector3.one;
            capT.GetComponent<MeshFilter>().sharedMesh = snowCap;
            capT.GetComponent<MeshRenderer>().sharedMaterial = snow;
            capT.gameObject.SetActive(true);

            for (int i = 1; i < 8; i++)
            {
                Transform extra = root.transform.Find("Foliage" + i);
                if (extra != null)
                    extra.gameObject.SetActive(false);
            }
        }

        static void RefreshSceneEvergreens(Mesh foliage, Mesh snowCap, Mesh trunk, Material evergreen, Material snow, Material bark)
        {
            foreach (Transform tree in CollectVillageTrees())
                ApplyEvergreenHierarchy(tree.gameObject, foliage, snowCap, trunk, evergreen, snow, bark);
        }

        static void RebuildVillageProps(VillageLook.Palette p)
        {
            ReplacePrefabContents("Assets/Prefabs/Village/CommunalChristmasTree.prefab", BuildCommunalTree(p));
            ReplacePrefabContents("Assets/Prefabs/Village/VillageShrub.prefab", BuildShrub(p));
            ReplacePrefabContents("Assets/Prefabs/Village/CowboyChristmasTree.prefab", BuildCowboyTree(p));
            ReplacePrefabContents("Assets/Prefabs/Village/VillageStreetLamp.prefab", BuildStreetLamp(p));
            ReplacePrefabContents("Assets/Prefabs/Village/VillageFence.prefab", BuildFence(p));
        }

        static void ReplacePrefabContents(string path, GameObject built)
        {
            GameObject contents = PrefabUtility.LoadPrefabContents(path);
            try
            {
                for (int i = contents.transform.childCount - 1; i >= 0; i--)
                    Object.DestroyImmediate(contents.transform.GetChild(i).gameObject);

                for (int i = built.transform.childCount - 1; i >= 0; i--)
                    built.transform.GetChild(i).SetParent(contents.transform, false);

                PrefabUtility.SaveAsPrefabAsset(contents, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(contents);
                Object.DestroyImmediate(built);
            }
        }

        static GameObject BuildCommunalTree(VillageLook.Palette p)
        {
            var root = new GameObject("CommunalChristmasTree");
            var foliage = new GameObject("Foliage");
            foliage.transform.SetParent(root.transform, false);
            foliage.AddComponent<MeshFilter>().sharedMesh = VillageLook.SaveVillageMesh(CreateFirFoliage(0.50f, 0.175f, 11, 48, false), "CommunalFirFoliage");
            foliage.AddComponent<MeshRenderer>().sharedMaterial = p.Evergreen;

            var snow = new GameObject("Snow");
            snow.transform.SetParent(root.transform, false);
            snow.AddComponent<MeshFilter>().sharedMesh = VillageLook.SaveVillageMesh(CreateFirFoliage(0.50f, 0.175f, 11, 48, true), "CommunalFirSnow");
            snow.AddComponent<MeshRenderer>().sharedMaterial = p.Snow;

            var trunk = new GameObject("Trunk");
            trunk.transform.SetParent(root.transform, false);
            trunk.AddComponent<MeshFilter>().sharedMesh = VillageLook.SaveVillageMesh(CreateTaperedTrunk(0.020f, 0.010f, 0.16f, 18), "CommunalFirTrunk");
            trunk.AddComponent<MeshRenderer>().sharedMaterial = p.Bark;

            var b = new VillageMeshBaker();
            b.Star(p.OrnamentGold, new Vector3(0f, 0.512f, 0f), 0.028f, 0.012f, 0.006f);
            for (int i = 0; i < 42; i++)
            {
                float a = i / 42f * Mathf.PI * 2f + 0.18f;
                int ring = i % 8;
                float y = 0.078f + ring * 0.046f;
                float r = 0.128f - ring * 0.012f;
                Material mat = i % 3 == 0 ? p.OrnamentGold : (i % 3 == 1 ? p.OrnamentRed : p.Lantern);
                b.Sphere(mat, new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r), 0.0076f, 16, 12);
            }

            b.Torus(p.Garland, new Vector3(0f, 0.118f, 0f), 0.108f, 0.0055f, Vector3.up);
            b.Torus(p.Garland, new Vector3(0f, 0.214f, 0f), 0.078f, 0.005f, Vector3.up);
            b.Torus(p.Garland, new Vector3(0f, 0.312f, 0f), 0.050f, 0.0045f, Vector3.up);
            b.Apply(root, "CommunalTree");
            return root;
        }

        static GameObject BuildShrub(VillageLook.Palette p)
        {
            var root = new GameObject("VillageShrub");
            var foliage = new GameObject("Foliage");
            foliage.transform.SetParent(root.transform, false);
            foliage.AddComponent<MeshFilter>().sharedMesh = VillageLook.SaveVillageMesh(CreateFirFoliage(0.052f, 0.026f, 5, 28, false), "ShrubFirFoliage");
            foliage.AddComponent<MeshRenderer>().sharedMaterial = p.Shrub;

            var snow = new GameObject("Snow");
            snow.transform.SetParent(root.transform, false);
            snow.AddComponent<MeshFilter>().sharedMesh = VillageLook.SaveVillageMesh(CreateFirFoliage(0.052f, 0.026f, 5, 28, true), "ShrubFirSnow");
            snow.AddComponent<MeshRenderer>().sharedMaterial = p.Snow;
            return root;
        }

        static GameObject BuildCowboyTree(VillageLook.Palette p)
        {
            var root = new GameObject("CowboyChristmasTree");
            var foliage = new GameObject("Foliage");
            foliage.transform.SetParent(root.transform, false);
            foliage.AddComponent<MeshFilter>().sharedMesh = VillageLook.SaveVillageMesh(CreateFirFoliage(0.24f, 0.078f, 8, 36, false), "CowboyFirFoliage");
            foliage.AddComponent<MeshRenderer>().sharedMaterial = p.Evergreen;

            var snow = new GameObject("Snow");
            snow.transform.SetParent(root.transform, false);
            snow.AddComponent<MeshFilter>().sharedMesh = VillageLook.SaveVillageMesh(CreateFirFoliage(0.24f, 0.078f, 8, 36, true), "CowboyFirSnow");
            snow.AddComponent<MeshRenderer>().sharedMaterial = p.Snow;

            var b = new VillageMeshBaker();
            b.Cylinder(p.Bark, Vector3.zero, 0.010f, 0.050f, 16);
            b.Star(p.Bronze, new Vector3(0f, 0.246f, 0f), 0.016f, 0.007f, 0.004f);
            b.Sphere(p.TexasRed, new Vector3(0.030f, 0.080f, 0.018f), 0.007f, 12, 8);
            b.Sphere(p.OrnamentGold, new Vector3(-0.026f, 0.112f, -0.014f), 0.006f, 12, 8);
            b.Box(p.Leather, new Vector3(0.018f, 0.070f, -0.022f), new Vector3(0.010f, 0.012f, 0.006f));
            b.Torus(p.Bronze, new Vector3(-0.016f, 0.096f, 0.020f), 0.008f, 0.002f, Vector3.up);
            b.Cylinder(p.Leather, new Vector3(0.022f, 0.128f, 0.016f), 0.014f, 0.003f, 14);
            b.Cylinder(p.Leather, new Vector3(0.022f, 0.131f, 0.016f), 0.008f, 0.009f, 12);
            b.Box(p.Leather, new Vector3(-0.020f, 0.078f, -0.018f), new Vector3(0.008f, 0.014f, 0.005f));
            b.Box(p.Leather, new Vector3(-0.012f, 0.078f, -0.018f), new Vector3(0.008f, 0.014f, 0.005f));
            b.Apply(root, "CowboyTree");
            return root;
        }

        static GameObject BuildStreetLamp(VillageLook.Palette p)
        {
            var root = new GameObject("VillageStreetLamp");
            var b = new VillageMeshBaker();
            b.Cylinder(p.DarkTimber, Vector3.zero, 0.0042f, 0.078f, 16);
            b.Cylinder(p.Bronze, new Vector3(0f, 0.074f, 0f), 0.006f, 0.008f, 14);
            b.Box(p.DarkTimber, new Vector3(0f, 0.084f, 0f), new Vector3(0.016f, 0.005f, 0.016f));
            b.Sphere(p.Lantern, new Vector3(0f, 0.092f, 0f), 0.0085f, 16, 12);
            b.Box(p.Snow, new Vector3(0f, 0.086f, 0f), new Vector3(0.018f, 0.003f, 0.018f));
            b.Apply(root, "StreetLamp");
            return root;
        }

        static GameObject BuildFence(VillageLook.Palette p)
        {
            var root = new GameObject("VillageFence");
            var b = new VillageMeshBaker();
            b.Cylinder(p.DarkTimber, new Vector3(-0.040f, 0f, 0f), 0.004f, 0.036f, 12);
            b.Cylinder(p.DarkTimber, new Vector3(0.040f, 0f, 0f), 0.004f, 0.036f, 12);
            b.Box(p.Timber, new Vector3(0f, 0.026f, 0f), new Vector3(0.084f, 0.005f, 0.005f));
            b.Box(p.Timber, new Vector3(0f, 0.014f, 0f), new Vector3(0.084f, 0.005f, 0.005f));
            b.Box(p.Snow, new Vector3(0f, 0.030f, 0f), new Vector3(0.080f, 0.003f, 0.006f));
            b.Apply(root, "Fence");
            return root;
        }

        static void DressHomes(VillageLook.Palette p)
        {
            DressHome("David and Dori Retreat", p, 0.186f, 0.136f, 0.128f, p.DarkTimber);
            DressHome("Robert Residence", p, 0.210f, 0.140f, 0.132f, p.Steel);
            DressHome("Alan Harvey Residence", p, 0.168f, 0.128f, 0.108f, p.WhiteTrim);
            DressHome("John Harvey Residence", p, 0.192f, 0.140f, 0.100f, p.WhiteTrim);
            DressHome("Karen and Mike Ranch", p, 0.280f, 0.148f, 0.096f, p.DarkTimber);
        }

        static void DressHome(string homeName, VillageLook.Palette p, float w, float d, float wallTop, Material trim)
        {
            var homeGo = GameObject.Find(homeName);
            if (homeGo == null)
                return;

            var existing = homeGo.transform.Find("Fidelity Dress");
            if (existing != null)
                Object.DestroyImmediate(existing.gameObject);

            var dress = new GameObject("Fidelity Dress");
            dress.transform.SetParent(homeGo.transform, false);
            var b = new VillageMeshBaker();
            float hw = w * 0.5f;
            float hd = d * 0.5f;
            CornerPost(b, trim, new Vector3(-hw, 0.012f, -hd), wallTop);
            CornerPost(b, trim, new Vector3(hw, 0.012f, -hd), wallTop);
            CornerPost(b, trim, new Vector3(-hw, 0.012f, hd), wallTop);
            CornerPost(b, trim, new Vector3(hw, 0.012f, hd), wallTop);
            b.Box(trim, new Vector3(0f, wallTop + 0.004f, -hd - 0.008f), new Vector3(w + 0.018f, 0.006f, 0.008f));
            b.Box(trim, new Vector3(0f, wallTop + 0.004f, hd + 0.008f), new Vector3(w + 0.018f, 0.006f, 0.008f));
            b.Apply(dress, homeName.Replace(" ", "") + "Fidelity");
        }

        static void CornerPost(VillageMeshBaker b, Material mat, Vector3 basePos, float height)
        {
            b.Box(mat, basePos + new Vector3(0f, height * 0.5f, 0f), new Vector3(0.008f, height, 0.008f));
        }

        static void RebuildMaguireYard(VillageLook.Palette p)
        {
            var ranch = GameObject.Find("Karen and Mike Ranch");
            var territory = GameObject.Find("Maguire Territory");
            var village = GameObject.Find("Village");
            if (ranch == null || territory == null || village == null)
                return;

            DestroyNamed("Texas Flag");
            DestroyNamed("Texas Flag Pole");
            DestroyNamed("MAGUIRE Sign");

            Vector3 outward = -ranch.transform.forward;
            outward.y = 0f;
            if (outward.sqrMagnitude < 0.0001f)
                outward = Vector3.right;
            outward.Normalize();
            Vector3 right = ranch.transform.right;
            right.y = 0f;
            right.Normalize();

            Vector3 flagWorld = ranch.transform.position + outward * 0.26f + right * 0.30f;
            Vector3 flagLocal = village.transform.InverseTransformPoint(flagWorld);
            float fy = VillageMeshKit.SnowHeight(flagLocal.x, flagLocal.z);

            var poleRoot = new GameObject("Texas Flag Pole");
            poleRoot.transform.SetParent(territory.transform, false);
            poleRoot.transform.localPosition = new Vector3(flagLocal.x, fy, flagLocal.z);
            Vector3 localOut = village.transform.InverseTransformDirection(outward);
            localOut.y = 0f;
            if (localOut.sqrMagnitude < 0.0001f)
                localOut = Vector3.right;
            localOut.Normalize();
            poleRoot.transform.localRotation = Quaternion.LookRotation(localOut, Vector3.up);
            var poleBake = new VillageMeshBaker();
            poleBake.Cylinder(p.Stone, Vector3.zero, 0.018f, 0.014f, 16);
            poleBake.Cylinder(p.Chrome, new Vector3(0f, 0.012f, 0f), 0.0038f, 0.210f, 16);
            poleBake.Sphere(p.OrnamentGold, new Vector3(0f, 0.226f, 0f), 0.0085f, 16, 12);
            poleBake.Cylinder(p.OrnamentGold, new Vector3(0f, 0.210f, 0f), 0.0055f, 0.007f, 12);
            poleBake.Apply(poleRoot, "TexasPole");

            var flag = new GameObject("Texas Flag");
            flag.transform.SetParent(poleRoot.transform, false);
            flag.transform.localPosition = new Vector3(0.005f, 0.186f, 0.002f);
            flag.transform.localRotation = Quaternion.identity;
            flag.AddComponent<MeshFilter>().sharedMesh = VillageLook.CreateWavedFlagMesh("TexasFlagCloth", 0.128f, 0.082f, 20, 12);
            var flagRenderer = flag.AddComponent<MeshRenderer>();
            flagRenderer.sharedMaterial = p.FlagTexas;
            flagRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            Vector3 signWorld = ranch.transform.position + outward * 0.22f - right * 0.16f;
            Vector3 signLocal = village.transform.InverseTransformPoint(signWorld);
            float sy = VillageMeshKit.SnowHeight(signLocal.x, signLocal.z);
            var sign = new GameObject("MAGUIRE Sign");
            sign.transform.SetParent(territory.transform, false);
            sign.transform.localPosition = new Vector3(signLocal.x, sy, signLocal.z);
            sign.transform.localRotation = Quaternion.LookRotation(localOut, Vector3.up);

            var b = new VillageMeshBaker();
            b.Box(p.Stone, new Vector3(-0.062f, 0.010f, 0f), new Vector3(0.022f, 0.020f, 0.022f));
            b.Box(p.Stone, new Vector3(0.062f, 0.010f, 0f), new Vector3(0.022f, 0.020f, 0.022f));
            b.Cylinder(p.DarkTimber, new Vector3(-0.062f, 0.016f, 0f), 0.006f, 0.078f, 14);
            b.Cylinder(p.DarkTimber, new Vector3(0.062f, 0.016f, 0f), 0.006f, 0.078f, 14);
            b.Box(p.DarkTimber, new Vector3(0f, 0.096f, 0f), new Vector3(0.148f, 0.010f, 0.012f));
            b.Box(p.OrnamentGold, new Vector3(0f, 0.096f, -0.007f), new Vector3(0.140f, 0.004f, 0.003f));
            b.Sphere(p.Lantern, new Vector3(-0.062f, 0.100f, -0.010f), 0.007f, 12, 8);
            b.Sphere(p.Lantern, new Vector3(0.062f, 0.100f, -0.010f), 0.007f, 12, 8);
            b.Star(p.OrnamentGold, new Vector3(0f, 0.112f, -0.004f), 0.010f, 0.004f, 0.003f);
            b.Box(p.Snow, new Vector3(0f, 0.102f, 0f), new Vector3(0.150f, 0.004f, 0.014f));
            b.Apply(sign, "MaguireGate");

            Mesh quad = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Meshes/Village/VillageQuad.asset");
            var board = new GameObject("Board");
            board.transform.SetParent(sign.transform, false);
            board.transform.localPosition = new Vector3(0f, 0.068f, 0.006f);
            board.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            board.transform.localScale = new Vector3(0.128f, 0.036f, 1f);
            board.AddComponent<MeshFilter>().sharedMesh = quad;
            board.AddComponent<MeshRenderer>().sharedMaterial = p.SignMaguire;
            var back = new GameObject("Board Back");
            back.transform.SetParent(sign.transform, false);
            back.transform.localPosition = new Vector3(0f, 0.068f, -0.006f);
            back.transform.localRotation = Quaternion.identity;
            back.transform.localScale = new Vector3(0.128f, 0.036f, 1f);
            back.AddComponent<MeshFilter>().sharedMesh = quad;
            back.AddComponent<MeshRenderer>().sharedMaterial = p.SignMaguire;
        }

        static void DestroyNamed(string name)
        {
            var go = GameObject.Find(name);
            if (go != null)
                Object.DestroyImmediate(go);
        }

        static void PlaceHomeNames(VillageLook.Palette p)
        {
            var village = GameObject.Find("Village");
            if (village == null)
                return;

            var existing = village.transform.Find("Home Names");
            if (existing != null)
                Object.DestroyImmediate(existing.gameObject);

            var root = new GameObject("Home Names");
            root.transform.SetParent(village.transform, false);

            PlaceName(root.transform, p, "David and Dori Retreat", "DAVID & DORI", new Color(0.16f, 0.12f, 0.08f), new Color(0.90f, 0.76f, 0.40f), 0.24f, 0.00f);
            PlaceName(root.transform, p, "Robert Residence", "ROBERT", new Color(0.18f, 0.20f, 0.24f), new Color(0.92f, 0.93f, 0.95f), 0.24f, 0.00f);
            PlaceName(root.transform, p, "Sharon Hawaiian Residence", "SHARON", new Color(0.10f, 0.28f, 0.24f), new Color(0.94f, 0.90f, 0.72f), 0.24f, 0.00f);
            PlaceName(root.transform, p, "Alan Harvey Residence", "ALAN HARVEY", new Color(0.42f, 0.16f, 0.05f), new Color(0.96f, 0.90f, 0.78f), 0.24f, 0.00f);
            PlaceName(root.transform, p, "John Harvey Residence", "JOHN HARVEY", new Color(0.42f, 0.16f, 0.05f), new Color(0.96f, 0.90f, 0.78f), 0.24f, 0.00f);
            PlaceName(root.transform, p, "Karen and Mike Ranch", "KAREN & MIKE", new Color(0.22f, 0.12f, 0.06f), new Color(0.90f, 0.78f, 0.42f), 0.24f, 0.10f);
            PlaceName(root.transform, p, "Denise Brooks Residence", "DENISE", new Color(0.46f, 0.22f, 0.14f), new Color(0.96f, 0.90f, 0.78f), 0.32f, 0.18f);
        }

        static void PlaceName(Transform parent, VillageLook.Palette p, string homeName, string label, Color plate, Color ink, float front, float side)
        {
            var home = GameObject.Find(homeName);
            var village = GameObject.Find("Village");
            if (home == null || village == null)
                return;

            Vector3 outward = -home.transform.forward;
            outward.y = 0f;
            if (outward.sqrMagnitude < 0.0001f)
                outward = Vector3.back;
            outward.Normalize();

            Vector3 world = home.transform.position + outward * front + home.transform.right * side;
            Vector3 local = village.transform.InverseTransformPoint(world);
            local.y = VillageMeshKit.SnowHeight(local.x, local.z);
            world = village.transform.TransformPoint(local);

            var sign = new GameObject(label);
            sign.transform.SetParent(parent, true);
            sign.transform.position = world;
            sign.transform.rotation = Quaternion.LookRotation(outward, Vector3.up);

            Material signMat = VillageLook.CreateHomeSign(label, plate, ink);
            var b = new VillageMeshBaker();
            b.Cylinder(p.DarkTimber, new Vector3(-0.078f, 0f, 0f), 0.0052f, 0.070f, 16);
            b.Cylinder(p.DarkTimber, new Vector3(0.078f, 0f, 0f), 0.0052f, 0.070f, 16);
            b.Box(p.DarkTimber, new Vector3(0f, 0.080f, 0f), new Vector3(0.204f, 0.056f, 0.008f));
            b.Box(p.OrnamentGold, new Vector3(0f, 0.080f, 0.0046f), new Vector3(0.198f, 0.050f, 0.002f));
            b.Box(p.Snow, new Vector3(0f, 0.110f, 0f), new Vector3(0.196f, 0.005f, 0.012f));
            b.Apply(sign, label.Replace(" ", "").Replace("&", "And") + "Post");

            Mesh quad = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Meshes/Village/VillageQuad.asset");
            if (quad == null)
            {
                quad = SnowGlobeAssetFactory.CreateQuad("VillageQuad");
                VillageLook.SaveVillageMesh(quad, "VillageQuad");
                quad = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Meshes/Village/VillageQuad.asset");
            }
            var board = new GameObject("Name Plate");
            board.transform.SetParent(sign.transform, false);
            board.transform.localPosition = new Vector3(0f, 0.080f, 0.0048f);
            board.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            board.transform.localScale = new Vector3(0.186f, 0.046f, 1f);
            board.AddComponent<MeshFilter>().sharedMesh = quad;
            board.AddComponent<MeshRenderer>().sharedMaterial = signMat;

            var back = new GameObject("Name Plate Back");
            back.transform.SetParent(sign.transform, false);
            back.transform.localPosition = new Vector3(0f, 0.080f, -0.0048f);
            back.transform.localRotation = Quaternion.identity;
            back.transform.localScale = new Vector3(0.186f, 0.046f, 1f);
            back.AddComponent<MeshFilter>().sharedMesh = quad;
            back.AddComponent<MeshRenderer>().sharedMaterial = signMat;
        }

        static void ClearHomeFronts()
        {
            string[] homes =
            {
                "David and Dori Retreat",
                "Robert Residence",
                "Sharon Hawaiian Residence",
                "Alan Harvey Residence",
                "John Harvey Residence",
                "Karen and Mike Ranch",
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
                Vector3 front = home.transform.position + outward * 0.34f;

                foreach (Transform tree in CollectVillageTrees())
                {
                    Vector3 toTree = tree.position - home.transform.position;
                    toTree.y = 0f;
                    float along = Vector3.Dot(toTree, outward);
                    Vector3 lateral = toTree - outward * along;
                    if (along < 0.02f || along > 0.72f || lateral.magnitude > 0.28f)
                        continue;

                    Vector3 side = lateral.sqrMagnitude > 0.0001f ? lateral.normalized : home.transform.right;
                    tree.position = home.transform.position + outward * 0.10f + side * 0.52f;
                    KeepTreeInsideGlobe(tree);
                }

                foreach (Transform shrub in CollectVillageShrubs())
                {
                    Vector3 toShrub = shrub.position - home.transform.position;
                    toShrub.y = 0f;
                    float along = Vector3.Dot(toShrub, outward);
                    Vector3 lateral = toShrub - outward * along;
                    if (along < 0.04f || along > 0.86f || lateral.magnitude > 0.22f)
                        continue;

                    Vector3 side = lateral.sqrMagnitude > 0.0001f ? lateral.normalized : home.transform.right;
                    shrub.position = home.transform.position + outward * 0.18f + side * 0.34f;
                    KeepTreeInsideGlobe(shrub);
                }
            }
        }

        static List<Transform> CollectVillageShrubs()
        {
            var shrubs = new List<Transform>();
            foreach (var transform in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                if (transform.name.Contains("Hedge") || transform.name.Contains("Shrub"))
                    shrubs.Add(transform);
            }

            return shrubs;
        }

        static void KeepTreesInsideGlobe()
        {
            foreach (Transform tree in CollectVillageTrees())
                KeepTreeInsideGlobe(tree);
        }

        static void KeepTreeInsideGlobe(Transform tree)
        {
            var interior = GameObject.Find("Interior");
            if (interior == null || tree == null)
                return;

            Vector3 local = interior.transform.InverseTransformPoint(tree.position);
            float radius = Mathf.Sqrt(local.x * local.x + local.z * local.z);
            const float maxRadius = 1.20f;
            if (radius > maxRadius)
            {
                float scale = maxRadius / radius;
                local.x *= scale;
                local.z *= scale;
            }

            local.y = VillageMeshKit.SnowHeight(local.x, local.z);
            tree.position = interior.transform.TransformPoint(local);
        }

        static List<Transform> CollectVillageTrees()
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

        static void EnsureVillageFill(Light moon)
        {
            Light fill = null;
            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (light.name == "Village Fill")
                    fill = light;
            }

            if (fill == null)
            {
                var go = new GameObject("Village Fill");
                if (moon != null)
                    go.transform.SetParent(moon.transform.parent, false);
                fill = go.AddComponent<Light>();
            }

            fill.type = LightType.Directional;
            fill.color = new Color(1f, 0.88f, 0.74f);
            fill.intensity = 0.50f;
            fill.shadows = LightShadows.None;
            if (moon != null)
                fill.transform.rotation = Quaternion.LookRotation(-moon.transform.forward + Vector3.down * 0.15f, Vector3.up);
            else
                fill.transform.rotation = Quaternion.Euler(28f, 140f, 0f);
        }

        static void UpgradeLighting()
        {
            var presentation = Object.FindFirstObjectByType<SnowGlobePresentation>();
            if (presentation != null)
            {
                var so = new SerializedObject(presentation);
                so.FindProperty("fogColor").colorValue = new Color(0.58f, 0.68f, 0.80f, 1f);
                so.FindProperty("fogDensity").floatValue = 0.010f;
                so.FindProperty("ambientSky").colorValue = new Color(0.62f, 0.70f, 0.84f);
                so.FindProperty("ambientEquator").colorValue = new Color(0.52f, 0.50f, 0.48f);
                so.FindProperty("ambientGround").colorValue = new Color(0.28f, 0.26f, 0.24f);
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.62f, 0.70f, 0.84f);
            RenderSettings.ambientEquatorColor = new Color(0.52f, 0.50f, 0.48f);
            RenderSettings.ambientGroundColor = new Color(0.28f, 0.26f, 0.24f);

            Light moon = null;
            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (light.type == LightType.Directional && light.name.Contains("Moon"))
                {
                    moon = light;
                    light.color = new Color(0.78f, 0.84f, 0.96f);
                    light.intensity = 1.24f;
                    light.shadows = LightShadows.Soft;
                    light.shadowStrength = 0.54f;
                }
            }

            EnsureVillageFill(moon);

            var tree = GameObject.Find("Communal Christmas Tree");
            if (tree != null)
            {
                Transform glow = tree.transform.Find("Tree Glow");
                if (glow != null)
                {
                    var light = glow.GetComponent<Light>();
                    if (light != null)
                    {
                        light.intensity = 0.82f;
                        light.range = 0.28f;
                        light.color = new Color(1f, 0.84f, 0.55f);
                    }
                }
            }
        }

        static void UpgradeUrp()
        {
            TunePipeline("Assets/Settings/PC_RPAsset.asset", 4, 1f, 2048, 8);
            TunePipeline("Assets/Settings/Mobile_RPAsset.asset", 2, 0.92f, 1024, 4);
            TuneSsao("Assets/Settings/PC_Renderer.asset", 0.46f, 0.09f, 2, 2);

            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Settings/SnowGlobeVolumeProfile.asset");
            if (profile != null && profile.TryGet(out Bloom bloom))
            {
                bloom.threshold.Override(1.05f);
                bloom.intensity.Override(0.14f);
                bloom.scatter.Override(0.58f);
                bloom.highQualityFiltering.Override(true);
                EditorUtility.SetDirty(profile);
            }
        }

        static void TunePipeline(string path, int msaa, float renderScale, int shadowRes, int additionalLights)
        {
            var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
            if (asset == null)
                return;

            asset.msaaSampleCount = msaa;
            asset.renderScale = renderScale;
            asset.shadowDistance = path.Contains("PC") ? 18f : 12f;
            var so = new SerializedObject(asset);
            so.FindProperty("m_MainLightShadowmapResolution").intValue = shadowRes;
            so.FindProperty("m_AdditionalLightShadowsSupported").boolValue = false;
            so.FindProperty("m_AdditionalLightsPerObjectLimit").intValue = additionalLights;
            so.FindProperty("m_SoftShadowsSupported").boolValue = true;
            so.FindProperty("m_SoftShadowQuality").intValue = 3;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
        }

        static void TuneSsao(string path, float intensity, float radius, int samples, int blur)
        {
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(path);
            if (renderer == null)
                return;

            foreach (var feature in renderer.rendererFeatures)
            {
                if (feature == null || feature.name != "ScreenSpaceAmbientOcclusion")
                    continue;
                var so = new SerializedObject(feature);
                so.FindProperty("m_Settings.Intensity").floatValue = intensity;
                so.FindProperty("m_Settings.Radius").floatValue = radius;
                so.FindProperty("m_Settings.Samples").intValue = samples;
                so.FindProperty("m_Settings.BlurQuality").intValue = blur;
                so.FindProperty("m_Settings.DirectLightingStrength").floatValue = 0.28f;
                so.FindProperty("m_Settings.Downsample").boolValue = false;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(feature);
            }

            EditorUtility.SetDirty(renderer);
        }

        static void BindLit(string path, Color color, float metallic, float smoothness, Texture albedo, float bump)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
                return;
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            if (albedo != null)
            {
                mat.SetTexture("_BaseMap", albedo);
                var importerPath = AssetDatabase.GetAssetPath(albedo);
                string normalPath = importerPath.Replace(".png", "Normal.png");
                var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(normalPath);
                if (normal != null)
                {
                    mat.SetTexture("_BumpMap", normal);
                    mat.EnableKeyword("_NORMALMAP");
                    mat.SetFloat("_BumpScale", bump);
                }
            }

            EditorUtility.SetDirty(mat);
        }

        static void RestoreSnowMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Snow.mat");
            var albedo = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/SnowAlbedo.png");
            var normal = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/SnowNormal.png");
            if (mat == null)
                return;
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Metallic", 0.02f);
            mat.SetFloat("_Smoothness", 0.46f);
            if (albedo != null)
                mat.SetTexture("_BaseMap", albedo);
            if (normal != null)
            {
                mat.SetTexture("_BumpMap", normal);
                mat.EnableKeyword("_NORMALMAP");
                mat.SetFloat("_BumpScale", 0.45f);
            }

            mat.SetTextureScale("_BaseMap", new Vector2(1f, 1f));
            EditorUtility.SetDirty(mat);
        }

        static void SetTiling(string path, float scale)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
                return;
            mat.SetTextureScale("_BaseMap", new Vector2(scale, scale));
            if (mat.HasProperty("_BumpMap"))
                mat.SetTextureScale("_BumpMap", new Vector2(scale, scale));
            EditorUtility.SetDirty(mat);
        }

        static void UpgradeSnowTerrain()
        {
            Mesh terrain = SnowGlobeAssetFactory.CreateSnowTerrain(1.28f, 96);
            terrain.name = "SnowTerrain";
            SnowGlobeAssetFactory.SaveMesh(terrain, "SnowTerrain");
        }

        static void RebuildDenise(VillageLook.Palette palette)
        {
            var mats = DeniseResidenceBuilder.CreateMaterials();
            ReplacePrefabContents("Assets/Prefabs/Village/BrooksDenise.prefab", DeniseResidenceBuilder.BuildResidence(mats));
            ReplacePrefabContents("Assets/Prefabs/Village/DenisePatio.prefab", DeniseResidenceBuilder.BuildPatio(mats));
        }

        static void Tune(string path, float metallic, float smoothness)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
                return;
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(mat);
        }

        static Texture2D SaveOrReplaceTex(string name, System.Func<Texture2D> albedo, System.Func<Texture2D> normal)
        {
            return SaveTex(albedo(), normal(), name, true);
        }

        static Texture2D SaveTex(Texture2D albedo, Texture2D normal, string name, bool withNormal)
        {
            string albedoPath = $"Assets/Textures/Village/{name}.png";
            File.WriteAllBytes(albedoPath, albedo.EncodeToPNG());
            Object.DestroyImmediate(albedo);
            AssetDatabase.ImportAsset(albedoPath, ImportAssetOptions.ForceUpdate);
            ConfigureTex(albedoPath, false, 512);

            if (withNormal && normal != null)
            {
                string normalPath = $"Assets/Textures/Village/{name}Normal.png";
                File.WriteAllBytes(normalPath, normal.EncodeToPNG());
                Object.DestroyImmediate(normal);
                AssetDatabase.ImportAsset(normalPath, ImportAssetOptions.ForceUpdate);
                ConfigureTex(normalPath, true, 512);
            }
            else if (normal != null)
                Object.DestroyImmediate(normal);

            return AssetDatabase.LoadAssetAtPath<Texture2D>(albedoPath);
        }

        static void ConfigureTex(string path, bool normalMap, int size)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.sRGBTexture = !normalMap;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.filterMode = FilterMode.Trilinear;
            importer.anisoLevel = 4;
            importer.maxTextureSize = size;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            if (normalMap)
                importer.textureType = TextureImporterType.NormalMap;
            importer.SaveAndReimport();
        }

        static Mesh CreateFirFoliage(float height, float radius, int layers, int segments, bool snowOnly)
        {
            var verts = new List<Vector3>();
            var norms = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();
            int segs = Mathf.Max(28, segments);

            if (!snowOnly)
                AddCoreCone(verts, norms, uvs, tris, radius * 0.38f, height * 0.90f, segs);

            for (int layer = 0; layer < layers; layer++)
            {
                float t = layers == 1 ? 0f : layer / (float)(layers - 1);
                float y = 0.036f + t * (height - 0.11f);
                float layerR = Mathf.Lerp(radius, radius * 0.15f, Mathf.Pow(t, 0.84f));
                float thick = Mathf.Lerp(0.026f, 0.012f, t);
                if (snowOnly)
                {
                    if (layer == 0)
                        continue;
                    AddBoughSkirt(verts, norms, uvs, tris, y + 0.003f, layerR * 0.70f, thick * 0.42f, segs, layer, true);
                }
                else
                {
                    AddBoughSkirt(verts, norms, uvs, tris, y, layerR, thick, segs, layer, false);
                }
            }

            AddTip(verts, norms, uvs, tris, height, radius * 0.12f, snowOnly);

            var mesh = new Mesh { name = snowOnly ? "FirSnow" : "FirFoliage" };
            mesh.SetVertices(verts);
            mesh.SetNormals(norms);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            return mesh;
        }

        static void AddCoreCone(List<Vector3> verts, List<Vector3> norms, List<Vector2> uvs, List<int> tris, float radius, float height, int segments)
        {
            int rings = 8;
            int start = verts.Count;
            for (int r = 0; r <= rings; r++)
            {
                float t = r / (float)rings;
                float ringR = Mathf.Lerp(radius, radius * 0.08f, t);
                float y = 0.030f + t * height;
                for (int i = 0; i <= segments; i++)
                {
                    float u = i / (float)segments;
                    float az = u * Mathf.PI * 2f;
                    verts.Add(new Vector3(Mathf.Cos(az) * ringR, y, Mathf.Sin(az) * ringR));
                    norms.Add(new Vector3(Mathf.Cos(az), 0.35f, Mathf.Sin(az)).normalized);
                    uvs.Add(new Vector2(u, t));
                }
            }

            int stride = segments + 1;
            for (int r = 0; r < rings; r++)
            {
                for (int i = 0; i < segments; i++)
                {
                    int a = start + r * stride + i;
                    int b = a + 1;
                    int c = a + stride;
                    int d = c + 1;
                    AddQuad(tris, a, c, d, b);
                }
            }
        }

        static void AddBoughSkirt(List<Vector3> verts, List<Vector3> norms, List<Vector2> uvs, List<int> tris,
            float y, float radius, float thickness, int segments, int layer, bool snowOnly)
        {
            const int rings = 5;
            int topStart = verts.Count;
            float inner = snowOnly ? radius * 0.18f : radius * 0.10f;
            float droop = snowOnly ? 0.010f : 0.018f;
            float lift = snowOnly ? 0.005f : 0f;

            for (int r = 0; r <= rings; r++)
            {
                float u = r / (float)rings;
                float ringR = Mathf.Lerp(inner, radius, u);
                for (int i = 0; i <= segments; i++)
                {
                    float v = i / (float)segments;
                    float az = v * Mathf.PI * 2f + layer * 0.17f;
                    float needle = 0.90f + 0.10f * Mathf.Abs(Mathf.Sin(i * 2.6f + layer * 0.8f));
                    float jag = u > 0.72f ? needle : 1f;
                    float yy = y + lift + thickness * (1f - u) - droop * u * u;
                    Vector3 p = new Vector3(Mathf.Cos(az) * ringR * jag, yy, Mathf.Sin(az) * ringR * jag);
                    verts.Add(p);
                    norms.Add(Vector3.up);
                    uvs.Add(new Vector2(v, u));
                }
            }

            int stride = segments + 1;
            for (int r = 0; r < rings; r++)
            {
                for (int i = 0; i < segments; i++)
                {
                    int a = topStart + r * stride + i;
                    int b = a + 1;
                    int c = a + stride;
                    int d = c + 1;
                    AddQuad(tris, a, b, d, c);
                }
            }

            if (snowOnly)
                return;

            int botStart = verts.Count;
            for (int r = 0; r <= rings; r++)
            {
                float u = r / (float)rings;
                float ringR = Mathf.Lerp(inner, radius * 0.96f, u);
                for (int i = 0; i <= segments; i++)
                {
                    float v = i / (float)segments;
                    float az = v * Mathf.PI * 2f + layer * 0.17f;
                    float needle = 0.90f + 0.10f * Mathf.Abs(Mathf.Sin(i * 2.6f + layer * 0.8f));
                    float jag = u > 0.72f ? needle : 1f;
                    float yy = y - thickness * 0.35f * (1f - u) - droop * u * u * 0.85f;
                    verts.Add(new Vector3(Mathf.Cos(az) * ringR * jag, yy, Mathf.Sin(az) * ringR * jag));
                    norms.Add(Vector3.down);
                    uvs.Add(new Vector2(v, u));
                }
            }

            for (int r = 0; r < rings; r++)
            {
                for (int i = 0; i < segments; i++)
                {
                    int a = botStart + r * stride + i;
                    int b = a + 1;
                    int c = a + stride;
                    int d = c + 1;
                    AddQuad(tris, a, c, d, b);
                }
            }

            for (int i = 0; i < segments; i++)
            {
                int t0 = topStart + rings * stride + i;
                int t1 = t0 + 1;
                int b0 = botStart + rings * stride + i;
                int b1 = b0 + 1;
                AddQuad(tris, t0, t1, b1, b0);
            }
        }

        static void AddTip(List<Vector3> verts, List<Vector3> norms, List<Vector2> uvs, List<int> tris, float height, float radius, bool snowOnly)
        {
            int segments = 16;
            int start = verts.Count;
            float baseY = height - (snowOnly ? 0.045f : 0.070f);
            float tipY = height - 0.006f;
            for (int i = 0; i <= segments; i++)
            {
                float u = i / (float)segments;
                float az = u * Mathf.PI * 2f;
                verts.Add(new Vector3(Mathf.Cos(az) * radius, baseY, Mathf.Sin(az) * radius));
                norms.Add(new Vector3(Mathf.Cos(az), 0.4f, Mathf.Sin(az)).normalized);
                uvs.Add(new Vector2(u, 0f));
            }

            int tip = verts.Count;
            verts.Add(new Vector3(0f, tipY, 0f));
            norms.Add(Vector3.up);
            uvs.Add(new Vector2(0.5f, 1f));
            for (int i = 0; i < segments; i++)
            {
                tris.Add(start + i);
                tris.Add(tip);
                tris.Add(start + i + 1);
            }
        }

        static void AddFirBranch(List<Vector3> verts, List<Vector3> norms, List<Vector2> uvs, List<int> tris,
            Vector3 start, Vector3 dir, float length, float width, float thickness, float droop)
        {
            dir.Normalize();
            Vector3 side = Vector3.Cross(Vector3.up, dir);
            if (side.sqrMagnitude < 0.0001f)
                side = Vector3.right;
            side.Normalize();
            Vector3 up = Vector3.Cross(dir, side).normalized;

            const int segs = 7;
            int baseIndex = verts.Count;
            for (int i = 0; i <= segs; i++)
            {
                float u = i / (float)segs;
                float taper = Mathf.Sin(u * Mathf.PI);
                Vector3 center = start + dir * (length * u) + Vector3.down * (droop * u * u);
                float w = width * Mathf.Lerp(0.35f, 1f, taper) * (1f - u * 0.15f);
                float h = thickness * Mathf.Lerp(0.7f, 1f, taper);
                verts.Add(center - side * w + up * h);
                verts.Add(center + side * w + up * h);
                verts.Add(center + side * w - up * h * 0.35f);
                verts.Add(center - side * w - up * h * 0.35f);
                norms.Add(up);
                norms.Add(up);
                norms.Add(-up);
                norms.Add(-up);
                uvs.Add(new Vector2(0f, u));
                uvs.Add(new Vector2(1f, u));
                uvs.Add(new Vector2(1f, u));
                uvs.Add(new Vector2(0f, u));
            }

            for (int i = 0; i < segs; i++)
            {
                int a = baseIndex + i * 4;
                int b = a + 4;
                AddQuad(tris, a + 0, a + 1, b + 1, b + 0);
                AddQuad(tris, a + 1, a + 2, b + 2, b + 1);
                AddQuad(tris, a + 2, a + 3, b + 3, b + 2);
                AddQuad(tris, a + 3, a + 0, b + 0, b + 3);
            }
        }

        static void AddQuad(List<int> tris, int a, int b, int c, int d)
        {
            tris.Add(a);
            tris.Add(b);
            tris.Add(c);
            tris.Add(a);
            tris.Add(c);
            tris.Add(d);
        }

        static Mesh CreateBranchCone(float radius, float height, int segments, int rings, float scallop)
        {
            var verts = new List<Vector3>();
            var norms = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            for (int r = 0; r <= rings; r++)
            {
                float t = r / (float)rings;
                float ringRadius = Mathf.Lerp(radius, radius * 0.08f, t);
                float y = height * t;
                for (int i = 0; i <= segments; i++)
                {
                    float u = i / (float)segments;
                    float az = u * Mathf.PI * 2f;
                    float jag = 1f - scallop * 0.5f + scallop * 0.5f * Mathf.Abs(Mathf.Sin(i * 2.4f + r * 0.7f));
                    float droop = (1f - t) * scallop * 0.045f * jag;
                    Vector3 p = new Vector3(Mathf.Cos(az) * ringRadius * jag, y - droop, Mathf.Sin(az) * ringRadius * jag);
                    verts.Add(p);
                    norms.Add(new Vector3(Mathf.Cos(az), 0.45f, Mathf.Sin(az)).normalized);
                    uvs.Add(new Vector2(u, t));
                }
            }

            int stride = segments + 1;
            for (int r = 0; r < rings; r++)
            {
                for (int i = 0; i < segments; i++)
                {
                    int a = r * stride + i;
                    int b = a + 1;
                    int c = a + stride;
                    int d = c + 1;
                    tris.Add(a);
                    tris.Add(c);
                    tris.Add(b);
                    tris.Add(b);
                    tris.Add(c);
                    tris.Add(d);
                }
            }

            int baseCenter = verts.Count;
            verts.Add(Vector3.zero);
            norms.Add(Vector3.down);
            uvs.Add(new Vector2(0.5f, 0.5f));
            for (int i = 0; i < segments; i++)
            {
                tris.Add(baseCenter);
                tris.Add(i);
                tris.Add(i + 1);
            }

            var mesh = new Mesh { name = "BranchCone" };
            mesh.SetVertices(verts);
            mesh.SetNormals(norms);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            return mesh;
        }

        static Mesh CreateTaperedTrunk(float baseRadius, float topRadius, float height, int segments)
        {
            var d = new VillageMeshKit.Draft();
            d.AddCylinderBetween(Vector3.zero, Vector3.up * height, baseRadius, topRadius, segments);
            return d.Bake("EvergreenTrunk");
        }

        static Texture2D NeedleAlbedo(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.08f, y * 0.18f);
                    float n2 = Mathf.PerlinNoise(x * 0.31f + 4f, y * 0.07f);
                    Color c = Color.Lerp(new Color(0.12f, 0.26f, 0.12f), new Color(0.22f, 0.40f, 0.18f), n);
                    c = Color.Lerp(c, new Color(0.28f, 0.46f, 0.20f), n2 * 0.35f);
                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply();
            return tex;
        }

        static Texture2D NeedleNormal(int size)
        {
            return HeightNormal(size, (x, y) => Mathf.PerlinNoise(x * 0.22f, y * 0.08f));
        }

        static Texture2D BarkAlbedo(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.04f, y * 0.18f);
                    float groove = Mathf.Abs(Mathf.Sin(x * 0.18f + n * 4f));
                    Color c = Color.Lerp(new Color(0.16f, 0.09f, 0.05f), new Color(0.34f, 0.20f, 0.10f), n);
                    c *= 0.72f + 0.28f * groove;
                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply();
            return tex;
        }

        static Texture2D BarkNormal(int size)
        {
            return HeightNormal(size, (x, y) => Mathf.PerlinNoise(x * 0.05f, y * 0.22f));
        }

        static Texture2D ShingleAlbedo(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int row = y / 14;
                    int col = (x + (row % 2) * 10) / 20;
                    float n = Mathf.PerlinNoise(x * 0.09f, y * 0.09f);
                    Color c = ((row + col) & 1) == 0
                        ? new Color(0.40f, 0.28f, 0.20f)
                        : new Color(0.48f, 0.34f, 0.24f);
                    if (y % 14 < 2 || (x + (row % 2) * 10) % 20 < 1)
                        c *= 0.62f;
                    tex.SetPixel(x, y, Color.Lerp(c, c * 1.12f, n * 0.4f));
                }
            }

            tex.Apply();
            return tex;
        }

        static Texture2D ShingleNormal(int size)
        {
            return HeightNormal(size, (x, y) =>
            {
                int row = y / 14;
                float edge = (y % 14 < 2 || (x + (row % 2) * 10) % 20 < 1) ? 0.15f : 0.75f;
                return edge + Mathf.PerlinNoise(x * 0.1f, y * 0.1f) * 0.1f;
            });
        }

        static Texture2D TimberAlbedo(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.03f, y * 0.16f);
                    float grain = Mathf.PerlinNoise(x * 0.12f, y * 0.02f);
                    Color c = Color.Lerp(new Color(0.40f, 0.24f, 0.13f), new Color(0.62f, 0.42f, 0.24f), n);
                    c = Color.Lerp(c, new Color(0.22f, 0.12f, 0.06f), grain * 0.25f);
                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply();
            return tex;
        }

        static Texture2D TimberNormal(int size)
        {
            return HeightNormal(size, (x, y) => Mathf.PerlinNoise(x * 0.04f, y * 0.20f));
        }

        static Texture2D StoneAlbedo(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.06f, y * 0.06f);
                    int bx = x / 28;
                    int by = y / 18;
                    float mortar = ((x % 28) < 2 || (y % 18) < 2) ? 0.58f : 1f;
                    Color c = Color.Lerp(new Color(0.52f, 0.49f, 0.44f), new Color(0.74f, 0.70f, 0.62f), n);
                    if (((bx + by) & 1) == 0)
                        c *= 0.93f;
                    tex.SetPixel(x, y, c * mortar);
                }
            }

            tex.Apply();
            return tex;
        }

        static Texture2D StoneNormal(int size)
        {
            return HeightNormal(size, (x, y) =>
            {
                float mortar = ((x % 28) < 2 || (y % 18) < 2) ? 0.2f : 0.8f;
                return mortar + Mathf.PerlinNoise(x * 0.08f, y * 0.08f) * 0.12f;
            });
        }

        static Texture2D SnowAlbedo(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.07f, y * 0.07f);
                    float sparkle = Mathf.PerlinNoise(x * 0.41f, y * 0.41f);
                    Color c = Color.Lerp(new Color(0.86f, 0.90f, 0.95f), Color.white, n);
                    if (sparkle > 0.82f)
                        c = Color.Lerp(c, Color.white, 0.5f);
                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply();
            return tex;
        }

        static Texture2D SnowNormal(int size)
        {
            return HeightNormal(size, (x, y) => Mathf.PerlinNoise(x * 0.11f, y * 0.11f));
        }

        static Texture2D HeightNormal(int size, System.Func<int, int, float> height)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float hL = height((x - 1 + size) % size, y);
                    float hR = height((x + 1) % size, y);
                    float hD = height(x, (y - 1 + size) % size);
                    float hU = height(x, (y + 1) % size);
                    Vector3 n = new Vector3(hL - hR, hD - hU, 1.6f).normalized;
                    tex.SetPixel(x, y, new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f));
                }
            }

            tex.Apply();
            return tex;
        }

    }
}
