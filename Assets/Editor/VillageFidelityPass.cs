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
            VillageNeighborhoodBuild.RelayoutVillage();
            VillageNeighborhoodBuild.RebuildStreets();
            DressHomes(palette);
            VillageHomeDress.Apply();
            RebuildMaguireYard(palette);
            PlaceHomeNames(palette);
            RefreshDaveDoriMarker(palette);
            VillageNeighborhoodBuild.RestoreAndContainTrees();
            ClearHomeFronts();
            KeepTreesInsideGlobe();
            UpgradeLighting();
            UpgradeUrp();
            VillageEnvironmentPass.Apply();
            UpgradeMaterials();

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

            BindLit("Assets/Materials/Evergreen.mat", new Color(0.16f, 0.30f, 0.15f), 0f, 0.14f, needle, 0.58f);
            BindLit("Assets/Materials/Bark.mat", new Color(0.72f, 0.56f, 0.40f), 0.02f, 0.16f, bark, 0.52f);
            BindLit("Assets/Materials/Village/VillagePalmLeaf.mat", new Color(0.22f, 0.42f, 0.20f), 0.02f, 0.20f, needle, 0.32f);
            BindLit("Assets/Materials/Village/VillageShrub.mat", new Color(0.26f, 0.42f, 0.22f), 0.02f, 0.14f, needle, 0.34f);
            BindLit("Assets/Materials/Village/VillageShingle.mat", new Color(0.90f, 0.80f, 0.70f), 0.04f, 0.18f, shingle, 0.44f);
            BindLit("Assets/Materials/Village/VillageRoofMetal.mat", new Color(0.72f, 0.52f, 0.38f), 0.42f, 0.38f, shingle, 0.28f);
            BindLit("Assets/Materials/Village/VillageWhiteTrim.mat", new Color(0.96f, 0.95f, 0.92f), 0.03f, 0.36f, timber, 0.12f);
            BindLit("Assets/Materials/Village/VillageTimber.mat", new Color(0.96f, 0.86f, 0.72f), 0.03f, 0.28f, timber, 0.36f);
            BindLit("Assets/Materials/Village/VillageCedar.mat", new Color(0.96f, 0.82f, 0.64f), 0.03f, 0.26f, timber, 0.34f);
            BindLit("Assets/Materials/Village/VillageStone.mat", new Color(0.92f, 0.88f, 0.80f), 0.04f, 0.22f, stone, 0.38f);
            BindLit("Assets/Materials/Village/VillageDarkTimber.mat", new Color(0.46f, 0.30f, 0.18f), 0.04f, 0.24f, timber, 0.30f);
            RestoreSnowMaterial();
            UpgradeCourtyard();
            BindLit("Assets/Materials/Village/DeniseRoof.mat", new Color(0.90f, 0.62f, 0.48f), 0.06f, 0.26f, shingle, 0.32f);
            BindLit("Assets/Materials/Village/DeniseStucco.mat", new Color(0.94f, 0.90f, 0.82f), 0.02f, 0.32f, stone, 0.16f);
            BindLit("Assets/Materials/Village/DeniseStuccoWarm.mat", new Color(0.96f, 0.88f, 0.74f), 0.02f, 0.30f, stone, 0.14f);
            SetTiling("Assets/Materials/Evergreen.mat", 3.2f);
            SetTiling("Assets/Materials/Bark.mat", 2.4f);
            SetTiling("Assets/Materials/Village/VillageTimber.mat", 2.2f);
            SetTiling("Assets/Materials/Village/VillageCedar.mat", 2.2f);
            SetTiling("Assets/Materials/Village/VillageStone.mat", 2.0f);
            SetTiling("Assets/Materials/Village/VillageShingle.mat", 2.8f);

            Texture2D brick = VillageLook.BrickPathTexture();
            BindLit("Assets/Materials/Village/VillageStreet.mat", new Color(0.56f, 0.42f, 0.34f), 0.03f, 0.16f, brick, 0.32f);
            BindLit("Assets/Materials/Village/VillageSidewalk.mat", new Color(0.88f, 0.84f, 0.76f), 0.03f, 0.22f, stone, 0.24f);
            SetTiling("Assets/Materials/Village/VillageStreet.mat", 3.1f);
            Tune("Assets/Materials/Village/VillagePath.mat", 0.03f, 0.20f);
            Tune("Assets/Materials/AntiqueGold.mat", 1f, 0.78f);
            Tune("Assets/Materials/Walnut.mat", 0.08f, 0.46f);
            Tune("Assets/Materials/Marble.mat", 0.16f, 0.74f);
        }

        static void RebuildEvergreenAssets()
        {
            Mesh foliageMesh = CreateFirFoliage(0.66f, 0.21f, 24, 72, false);
            foliageMesh.name = "EvergreenFoliage";
            Mesh snowMesh = CreateFirFoliage(0.66f, 0.21f, 24, 72, true);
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
            foliage.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            foliage.AddComponent<MeshFilter>().sharedMesh = VillageLook.SaveVillageMesh(CreateFirFoliage(0.54f, 0.150f, 22, 64, false), "CommunalFirFoliage");
            foliage.AddComponent<MeshRenderer>().sharedMaterial = p.Evergreen;

            var snow = new GameObject("Snow");
            snow.transform.SetParent(root.transform, false);
            snow.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            snow.AddComponent<MeshFilter>().sharedMesh = VillageLook.SaveVillageMesh(CreateFirFoliage(0.54f, 0.150f, 22, 64, true), "CommunalFirSnow");
            snow.AddComponent<MeshRenderer>().sharedMaterial = p.Snow;

            var trunk = new GameObject("Trunk");
            trunk.transform.SetParent(root.transform, false);
            trunk.AddComponent<MeshFilter>().sharedMesh = VillageLook.SaveVillageMesh(CreateTaperedTrunk(0.026f, 0.014f, 0.24f, 20), "CommunalFirTrunk");
            trunk.AddComponent<MeshRenderer>().sharedMaterial = p.Bark;

            var b = new VillageMeshBaker();
            b.Star(p.OrnamentGold, new Vector3(0f, 0.632f, 0f), 0.030f, 0.013f, 0.006f);
            for (int i = 0; i < 56; i++)
            {
                float a = i / 56f * Mathf.PI * 2f + 0.18f;
                int ring = i % 10;
                float y = 0.166f + ring * 0.046f;
                float r = 0.138f - ring * 0.011f;
                Material mat = i % 3 == 0 ? p.OrnamentGold : (i % 3 == 1 ? p.OrnamentRed : p.Lantern);
                b.Sphere(mat, new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r), 0.0076f, 16, 12);
            }

            b.Torus(p.Garland, new Vector3(0f, 0.208f, 0f), 0.118f, 0.0060f, Vector3.up);
            b.Torus(p.Garland, new Vector3(0f, 0.316f, 0f), 0.088f, 0.0054f, Vector3.up);
            b.Torus(p.Garland, new Vector3(0f, 0.424f, 0f), 0.058f, 0.0048f, Vector3.up);
            b.Torus(p.Garland, new Vector3(0f, 0.532f, 0f), 0.032f, 0.0042f, Vector3.up);
            b.Apply(root, "CommunalTree");
            return root;
        }

        static GameObject BuildShrub(VillageLook.Palette p)
        {
            var root = new GameObject("VillageShrub");
            var foliage = new GameObject("Foliage");
            foliage.transform.SetParent(root.transform, false);
            foliage.AddComponent<MeshFilter>().sharedMesh = VillageLook.SaveVillageMesh(CreateFirFoliage(0.078f, 0.042f, 16, 36, false), "ShrubFirFoliage");
            foliage.AddComponent<MeshRenderer>().sharedMaterial = p.Shrub;

            var snow = new GameObject("Snow");
            snow.transform.SetParent(root.transform, false);
            snow.AddComponent<MeshFilter>().sharedMesh = VillageLook.SaveVillageMesh(CreateFirFoliage(0.078f, 0.042f, 16, 36, true), "ShrubFirSnow");
            snow.AddComponent<MeshRenderer>().sharedMaterial = p.Snow;
            return root;
        }

        static GameObject BuildCowboyTree(VillageLook.Palette p)
        {
            var root = new GameObject("CowboyChristmasTree");
            var foliage = new GameObject("Foliage");
            foliage.transform.SetParent(root.transform, false);
            foliage.AddComponent<MeshFilter>().sharedMesh = VillageLook.SaveVillageMesh(CreateFirFoliage(0.24f, 0.078f, 12, 40, false), "CowboyFirFoliage");
            foliage.AddComponent<MeshRenderer>().sharedMaterial = p.Evergreen;

            var snow = new GameObject("Snow");
            snow.transform.SetParent(root.transform, false);
            snow.AddComponent<MeshFilter>().sharedMesh = VillageLook.SaveVillageMesh(CreateFirFoliage(0.24f, 0.078f, 12, 40, true), "CowboyFirSnow");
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
            b.Cylinder(p.Stone, Vector3.zero, 0.011f, 0.013f, 16);
            b.Cylinder(p.DarkTimber, new Vector3(0f, 0.012f, 0f), 0.0040f, 0.100f, 16);
            b.Torus(p.Garland, new Vector3(0f, 0.074f, 0f), 0.0092f, 0.0026f, Vector3.up);
            b.Sphere(p.OrnamentRed, new Vector3(0f, 0.068f, 0.009f), 0.0022f, 10, 8);
            b.Cylinder(p.Bronze, new Vector3(0f, 0.108f, 0f), 0.0064f, 0.008f, 14);
            b.Cylinder(p.Bronze, new Vector3(0f, 0.116f, 0f), 0.0114f, 0.0026f, 16);
            b.Sphere(p.Lantern, new Vector3(0f, 0.128f, 0f), 0.0100f, 18, 14);
            for (int i = 0; i < 4; i++)
            {
                float a = i / 4f * Mathf.PI * 2f + 0.4f;
                Vector3 bar = new Vector3(Mathf.Cos(a) * 0.0104f, 0.117f, Mathf.Sin(a) * 0.0104f);
                b.Cylinder(p.Bronze, bar, 0.0012f, 0.020f, 8);
            }

            b.Cylinder(p.Bronze, new Vector3(0f, 0.138f, 0f), 0.0108f, 0.0032f, 14);
            b.Cone(p.Bronze, new Vector3(0f, 0.141f, 0f), 0.0114f, 0.009f, 14);
            b.Sphere(p.Snow, new Vector3(0f, 0.150f, 0f), 0.0050f, 12, 8);
            b.Apply(root, "StreetLamp");
            return root;
        }

        static GameObject BuildFence(VillageLook.Palette p)
        {
            var root = new GameObject("VillageFence");
            var b = new VillageMeshBaker();
            b.Cylinder(p.DarkTimber, new Vector3(-0.040f, 0f, 0f), 0.0044f, 0.038f, 14);
            b.Cylinder(p.DarkTimber, new Vector3(0.040f, 0f, 0f), 0.0044f, 0.038f, 14);
            b.Cylinder(p.DarkTimber, new Vector3(-0.013f, 0f, 0f), 0.0026f, 0.032f, 10);
            b.Cylinder(p.DarkTimber, new Vector3(0.013f, 0f, 0f), 0.0026f, 0.032f, 10);
            b.Box(p.Timber, new Vector3(0f, 0.026f, 0f), new Vector3(0.084f, 0.005f, 0.005f));
            b.Box(p.Timber, new Vector3(0f, 0.014f, 0f), new Vector3(0.084f, 0.005f, 0.005f));
            b.Sphere(p.Snow, new Vector3(-0.040f, 0.039f, 0f), 0.0052f, 10, 8);
            b.Sphere(p.Snow, new Vector3(0.040f, 0.039f, 0f), 0.0052f, 10, 8);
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

            Vector3 flagWorld = ranch.transform.position + outward * 0.28f + right * 0.16f;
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
            flag.transform.localPosition = new Vector3(-0.005f, 0.186f, 0.002f);
            flag.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            flag.AddComponent<MeshFilter>().sharedMesh = VillageLook.CreateWavedFlagMesh("TexasFlagCloth", 0.128f, 0.082f, 20, 12);
            var flagRenderer = flag.AddComponent<MeshRenderer>();
            flagRenderer.sharedMaterial = p.FlagTexas;
            flagRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            float signStand = YardStandOff(ranch, outward, 0.54f, 0.08f);
            Vector3 signWorld = ranch.transform.position + outward * signStand - right * 0.24f;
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

            Mesh quad = VillageLook.SignQuad(false);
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
            back.AddComponent<MeshFilter>().sharedMesh = VillageLook.SignQuad(false);
            back.AddComponent<MeshRenderer>().sharedMaterial = p.SignMaguire;
        }

        static void DestroyNamed(string name)
        {
            var go = GameObject.Find(name);
            if (go != null)
                Object.DestroyImmediate(go);
        }

        static void RefreshDaveDoriMarker(VillageLook.Palette p)
        {
            var marker = GameObject.Find("Uncle David Marker");
            if (marker == null)
                return;

            marker.GetComponent<MeshRenderer>().sharedMaterial = p.SignUncle;
            marker.GetComponent<MeshFilter>().sharedMesh = VillageLook.SignQuad(false);
            marker.transform.localScale = new Vector3(0.086f, 0.024f, 1f);

            Transform parent = marker.transform.parent;
            if (parent == null)
                return;

            Transform existing = parent.Find("Dave and Dori Marker Back");
            if (existing != null)
                Object.DestroyImmediate(existing.gameObject);

            var back = new GameObject("Dave and Dori Marker Back");
            back.transform.SetParent(parent, false);
            back.transform.localPosition = marker.transform.localPosition + new Vector3(0f, 0f, 0.008f);
            back.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            back.transform.localScale = marker.transform.localScale;
            back.AddComponent<MeshFilter>().sharedMesh = VillageLook.SignQuad(false);
            back.AddComponent<MeshRenderer>().sharedMaterial = p.SignUncle;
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

            PlaceName(root.transform, p, "David and Dori Retreat", "DAVE & DORI", new Color(0.16f, 0.12f, 0.08f), new Color(0.90f, 0.76f, 0.40f), 0.22f, 0.16f);
            PlaceName(root.transform, p, "Robert Residence", "ROBERT", new Color(0.18f, 0.20f, 0.24f), new Color(0.92f, 0.93f, 0.95f), 0.22f, 0.00f);
            PlaceName(root.transform, p, "Sharon Hawaiian Residence", "SHARON", new Color(0.10f, 0.28f, 0.24f), new Color(0.94f, 0.90f, 0.72f), 0.26f, 0.30f);
            PlaceName(root.transform, p, "Alan Harvey Residence", "ALAN HARVEY", new Color(0.42f, 0.16f, 0.05f), new Color(0.96f, 0.90f, 0.78f), 0.22f, 0.22f);
            PlaceName(root.transform, p, "John Harvey Residence", "JOHN HARVEY", new Color(0.42f, 0.16f, 0.05f), new Color(0.96f, 0.90f, 0.78f), 0.22f, -0.16f);
            PlaceName(root.transform, p, "Karen and Mike Ranch", "KAREN & MIKE", new Color(0.22f, 0.12f, 0.06f), new Color(0.90f, 0.78f, 0.42f), 0.22f, 0.12f);
            PlaceName(root.transform, p, "Denise Brooks Residence", "DENISE", new Color(0.46f, 0.22f, 0.14f), new Color(0.96f, 0.90f, 0.78f), 0.22f, 0.18f);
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

            float standOff = YardStandOff(home, outward, front, 0.036f);
            Vector3 world = home.transform.position + outward * standOff + home.transform.right * side;
            Vector3 local = village.transform.InverseTransformPoint(world);
            local.y = VillageMeshKit.SnowHeight(local.x, local.z);
            world = village.transform.TransformPoint(local);

            var sign = new GameObject(label);
            sign.transform.SetParent(parent, true);
            sign.transform.position = world;
            sign.transform.rotation = Quaternion.LookRotation(outward, Vector3.up);

            Material signMat = VillageLook.CreateHomeSign(label, plate, ink);
            var b = new VillageMeshBaker();
            b.Cylinder(p.DarkTimber, new Vector3(-0.078f, 0f, 0f), 0.0052f, 0.078f, 16);
            b.Cylinder(p.DarkTimber, new Vector3(0.078f, 0f, 0f), 0.0052f, 0.078f, 16);
            b.Box(p.DarkTimber, new Vector3(0f, 0.088f, 0f), new Vector3(0.204f, 0.056f, 0.008f));
            b.Box(p.OrnamentGold, new Vector3(0f, 0.088f, 0.0046f), new Vector3(0.198f, 0.050f, 0.002f));
            b.Box(p.Snow, new Vector3(0f, 0.118f, 0f), new Vector3(0.196f, 0.005f, 0.012f));
            b.Apply(sign, label.Replace(" ", "").Replace("&", "And") + "Post");

            Mesh quad = VillageLook.SignQuad(false);
            Mesh backQuad = VillageLook.SignQuad(false);
            var board = new GameObject("Name Plate");
            board.transform.SetParent(sign.transform, false);
            board.transform.localPosition = new Vector3(0f, 0.088f, 0.0066f);
            board.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            board.transform.localScale = new Vector3(0.186f, 0.046f, 1f);
            board.AddComponent<MeshFilter>().sharedMesh = quad;
            board.AddComponent<MeshRenderer>().sharedMaterial = signMat;

            var back = new GameObject("Name Plate Back");
            back.transform.SetParent(sign.transform, false);
            back.transform.localPosition = new Vector3(0f, 0.088f, -0.0052f);
            back.transform.localRotation = Quaternion.identity;
            back.transform.localScale = new Vector3(0.186f, 0.046f, 1f);
            back.AddComponent<MeshFilter>().sharedMesh = backQuad;
            back.AddComponent<MeshRenderer>().sharedMaterial = signMat;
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
                    if (along < 0.02f || along > 0.92f || lateral.magnitude > 0.34f)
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
            fill.intensity = 0.46f;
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
                so.FindProperty("fogColor").colorValue = new Color(0.62f, 0.70f, 0.82f, 1f);
                so.FindProperty("fogDensity").floatValue = 0.008f;
                so.FindProperty("ambientSky").colorValue = new Color(0.66f, 0.74f, 0.88f);
                so.FindProperty("ambientEquator").colorValue = new Color(0.58f, 0.54f, 0.50f);
                so.FindProperty("ambientGround").colorValue = new Color(0.32f, 0.30f, 0.28f);
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.66f, 0.74f, 0.88f);
            RenderSettings.ambientEquatorColor = new Color(0.58f, 0.54f, 0.50f);
            RenderSettings.ambientGroundColor = new Color(0.32f, 0.30f, 0.28f);

            Light moon = null;
            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (light.type == LightType.Directional && light.name.Contains("Moon"))
                {
                    moon = light;
                    light.color = new Color(0.82f, 0.88f, 0.98f);
                    light.intensity = 1.08f;
                    light.shadows = LightShadows.Soft;
                    light.shadowStrength = 0.70f;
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
                        light.intensity = 1.05f;
                        light.range = 0.42f;
                        light.color = new Color(1f, 0.84f, 0.55f);
                    }
                }
            }
        }

        static void UpgradeUrp()
        {
            TunePipeline("Assets/Settings/PC_RPAsset.asset", 4, 1f, 2048, 8);
            TunePipeline("Assets/Settings/Mobile_RPAsset.asset", 2, 0.92f, 1024, 4);
            TuneSsao("Assets/Settings/PC_Renderer.asset", 0.70f, 0.085f, 3, 2);

            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Settings/SnowGlobeVolumeProfile.asset");
            if (profile != null && profile.TryGet(out Bloom bloom))
            {
                bloom.threshold.Override(0.98f);
                bloom.intensity.Override(0.18f);
                bloom.scatter.Override(0.62f);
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
            Texture2D albedo = SaveOrReplaceSharedTex("SnowAlbedo", () => SnowAlbedo(512), () => SnowNormal(512));
            var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Snow.mat");
            var normal = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/SnowNormal.png");
            if (mat == null)
                return;
            mat.SetColor("_BaseColor", new Color(0.82f, 0.86f, 0.92f));
            mat.SetFloat("_Metallic", 0.02f);
            mat.SetFloat("_Smoothness", 0.22f);
            if (albedo != null)
                mat.SetTexture("_BaseMap", albedo);
            if (normal != null)
            {
                mat.SetTexture("_BumpMap", normal);
                mat.EnableKeyword("_NORMALMAP");
                mat.SetFloat("_BumpScale", 0.58f);
            }

            mat.SetTextureScale("_BaseMap", new Vector2(3.4f, 3.4f));
            mat.SetTextureScale("_BumpMap", new Vector2(3.6f, 3.6f));
            EditorUtility.SetDirty(mat);
        }

        static void UpgradeCourtyard()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Village/VillageCourtyard.mat");
            if (mat == null)
                return;
            mat.SetColor("_BaseColor", new Color(0.78f, 0.84f, 0.72f));
            mat.SetFloat("_Smoothness", 0.22f);
            EditorUtility.SetDirty(mat);
        }

        static Texture2D SaveOrReplaceSharedTex(string name, System.Func<Texture2D> albedo, System.Func<Texture2D> normal)
        {
            string albedoPath = $"Assets/Textures/{name}.png";
            Texture2D albedoTex = albedo();
            File.WriteAllBytes(albedoPath, albedoTex.EncodeToPNG());
            Object.DestroyImmediate(albedoTex);
            AssetDatabase.ImportAsset(albedoPath, ImportAssetOptions.ForceUpdate);
            ConfigureTex(albedoPath, false, 512);

            if (normal != null)
            {
                string normalPath = $"Assets/Textures/{name.Replace("Albedo", "Normal")}.png";
                Texture2D normalTex = normal();
                File.WriteAllBytes(normalPath, normalTex.EncodeToPNG());
                Object.DestroyImmediate(normalTex);
                AssetDatabase.ImportAsset(normalPath, ImportAssetOptions.ForceUpdate);
                ConfigureTex(normalPath, true, 512);
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(albedoPath);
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
            Mesh terrain = SnowGlobeAssetFactory.CreateSnowTerrain(1.28f, 128);
            terrain.name = "SnowTerrain";
            Mesh saved = SnowGlobeAssetFactory.SaveMesh(terrain, "SnowTerrain");
            var ground = GameObject.Find("Snow Terrain");
            if (ground != null)
            {
                var filter = ground.GetComponent<MeshFilter>();
                if (filter != null)
                    filter.sharedMesh = saved;
                var collider = ground.GetComponent<MeshCollider>();
                if (collider != null)
                    collider.sharedMesh = saved;
            }
        }

        static void RebuildDenise(VillageLook.Palette palette)
        {
            var mats = DeniseResidenceBuilder.CreateMaterials();
            ReplacePrefabContents("Assets/Prefabs/Village/BrooksDenise.prefab", DeniseResidenceBuilder.BuildResidence(mats));
            ReplacePrefabContents("Assets/Prefabs/Village/DenisePatio.prefab", DeniseResidenceBuilder.BuildPatio(mats));
            ReplaceScenePrefabInstance("Denise Brooks Residence", "Assets/Prefabs/Village/BrooksDenise.prefab");
            ReplaceScenePrefabInstance("Denise Patio", "Assets/Prefabs/Village/DenisePatio.prefab");
        }

        static void ReplaceScenePrefabInstance(string sceneName, string prefabPath)
        {
            var sceneObject = GameObject.Find(sceneName);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
                return;

            Transform parent = sceneObject != null ? sceneObject.transform.parent : null;
            Vector3 position = sceneObject != null ? sceneObject.transform.position : Vector3.zero;
            Quaternion rotation = sceneObject != null ? sceneObject.transform.rotation : Quaternion.identity;
            Vector3 scale = sceneObject != null ? sceneObject.transform.localScale : Vector3.one;
            if (sceneObject != null)
                Object.DestroyImmediate(sceneObject);

            var restored = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            restored.name = sceneName;
            if (parent != null)
                restored.transform.SetParent(parent, true);
            restored.transform.SetPositionAndRotation(position, rotation);
            restored.transform.localScale = scale;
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
                AddCoreCone(verts, norms, uvs, tris, radius * 0.34f, height * 0.94f, segs);

            int branches = Mathf.Max(14, segs / 4);
            for (int layer = 0; layer < layers; layer++)
            {
                float t = layers == 1 ? 0f : layer / (float)(layers - 1);
                float y = 0.022f + t * (height - 0.08f);
                float layerR = Mathf.Lerp(radius * 0.96f, radius * 0.12f, Mathf.Pow(t, 0.86f));
                float thick = Mathf.Lerp(0.022f, 0.010f, t);
                if (snowOnly)
                {
                    if (t < 0.38f)
                        continue;
                    AddBoughSkirt(verts, norms, uvs, tris, y + 0.004f, layerR * 0.70f, thick * 0.28f, segs, layer, true);
                }
                else
                {
                    AddBoughSkirt(verts, norms, uvs, tris, y, layerR, thick, segs, layer, false);
                    AddVolumeBranchRing(verts, norms, uvs, tris, y + thick * 0.12f, layerR * 0.88f, thick * 0.64f, branches, layer, false);
                    float y2 = y + (height / Mathf.Max(1, layers)) * 0.50f;
                    AddBoughSkirt(verts, norms, uvs, tris, y2, layerR * 0.86f, thick * 0.70f, segs, layer + 9, false);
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

        static void AddVolumeBranchRing(List<Vector3> verts, List<Vector3> norms, List<Vector2> uvs, List<int> tris,
            float y, float radius, float thickness, int branches, int layer, bool snowOnly)
        {
            for (int b = 0; b < branches; b++)
            {
                float az = (b + layer * 0.37f) / branches * Mathf.PI * 2f;
                float reach = radius * (0.78f + 0.10f * Mathf.Sin(b * 1.7f + layer * 0.8f));
                float droop = snowOnly ? 0.016f : 0.040f + 0.016f * (1f - y);
                Vector3 dir = new Vector3(Mathf.Cos(az), snowOnly ? -0.04f : -0.08f, Mathf.Sin(az));
                Vector3 root = new Vector3(Mathf.Cos(az), 0f, Mathf.Sin(az)) * (radius * 0.12f) + Vector3.up * y;
                float width = thickness * (snowOnly ? 0.62f : 1.18f);
                float depth = thickness * (snowOnly ? 0.36f : 0.70f);
                AddFirBranch(verts, norms, uvs, tris, root, dir, reach, width, depth, droop);
            }
        }

        static void AddBranchRing(List<Vector3> verts, List<Vector3> norms, List<Vector2> uvs, List<int> tris,
            float y, float radius, float thickness, int branches, int layer, bool snowOnly)
        {
            for (int b = 0; b < branches; b++)
            {
                float az = (b + layer * 0.37f) / branches * Mathf.PI * 2f;
                float reach = radius * (0.90f + 0.18f * Mathf.Sin(b * 1.7f + layer * 0.8f));
                float droop = snowOnly ? 0.024f : 0.066f + 0.020f * (1f - y);
                Vector3 dir = new Vector3(Mathf.Cos(az), 0f, Mathf.Sin(az));
                Vector3 side = new Vector3(-dir.z, 0f, dir.x);
                Vector3 root = dir * (radius * 0.12f) + Vector3.up * y;
                Vector3 mid = dir * (reach * 0.55f) + Vector3.up * (y - droop * 0.35f);
                Vector3 tip = dir * reach + Vector3.up * (y - droop);
                float half = thickness * (snowOnly ? 0.55f : 1f);
                int start = verts.Count;
                verts.Add(root + side * half * 0.35f);
                verts.Add(root - side * half * 0.35f);
                verts.Add(mid + side * half);
                verts.Add(mid - side * half);
                verts.Add(tip + side * half * 0.18f);
                verts.Add(tip - side * half * 0.18f);
                verts.Add(mid + Vector3.up * thickness * 0.45f);
                for (int i = 0; i < 7; i++)
                {
                    norms.Add(Vector3.up);
                    uvs.Add(new Vector2(i / 6f, b / (float)branches));
                }

                AddQuad(tris, start, start + 2, start + 3, start + 1);
                AddQuad(tris, start + 2, start + 4, start + 5, start + 3);
                tris.Add(start); tris.Add(start + 6); tris.Add(start + 2);
                tris.Add(start + 1); tris.Add(start + 3); tris.Add(start + 6);
                tris.Add(start + 2); tris.Add(start + 6); tris.Add(start + 4);
                tris.Add(start + 3); tris.Add(start + 5); tris.Add(start + 6);
            }
        }

        static void AddBoughSkirt(List<Vector3> verts, List<Vector3> norms, List<Vector2> uvs, List<int> tris,
            float y, float radius, float thickness, int segments, int layer, bool snowOnly)
        {
            const int rings = 5;
            int topStart = verts.Count;
            float inner = snowOnly ? radius * 0.28f : radius * 0.14f;
            float droop = snowOnly ? 0.016f : 0.048f;
            float lift = snowOnly ? 0.006f : 0f;

            for (int r = 0; r <= rings; r++)
            {
                float u = r / (float)rings;
                float ringR = Mathf.Lerp(inner, radius, u);
                for (int i = 0; i <= segments; i++)
                {
                    float v = i / (float)segments;
                    float az = v * Mathf.PI * 2f + layer * 0.17f;
                    float needle = 0.978f + 0.022f * Mathf.Abs(Mathf.Sin(i * 1.7f + layer * 0.65f));
                    float jag = u > 0.74f ? needle : 1f;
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
                    float needle = 0.978f + 0.022f * Mathf.Abs(Mathf.Sin(i * 1.7f + layer * 0.65f));
                    float jag = u > 0.74f ? needle : 1f;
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
                    Color c = Color.Lerp(new Color(0.10f, 0.24f, 0.12f), new Color(0.20f, 0.42f, 0.18f), n);
                    c = Color.Lerp(c, new Color(0.28f, 0.50f, 0.22f), n2 * 0.40f);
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
                    float n = Mathf.PerlinNoise(x * 0.028f, y * 0.028f);
                    float n2 = Mathf.PerlinNoise(x * 0.09f + 8f, y * 0.08f);
                    float crust = Mathf.PerlinNoise(x * 0.18f + 2f, y * 0.16f);
                    float sparkle = Mathf.PerlinNoise(x * 0.34f, y * 0.31f);
                    Color c = Color.Lerp(new Color(0.78f, 0.84f, 0.92f), new Color(0.94f, 0.96f, 0.99f), n);
                    c = Color.Lerp(c, new Color(0.86f, 0.90f, 0.95f), n2 * 0.22f);
                    c = Color.Lerp(c, new Color(0.90f, 0.93f, 0.97f), crust * 0.10f);
                    if (sparkle > 0.86f)
                        c = Color.Lerp(c, new Color(0.97f, 0.98f, 1f), (sparkle - 0.86f) * 1.4f);
                    tex.SetPixel(x, y, c);
                }
            }

            tex.Apply();
            return tex;
        }

        static Texture2D SnowNormal(int size)
        {
            return HeightNormal(size, (x, y) =>
            {
                float n = Mathf.PerlinNoise(x * 0.055f, y * 0.055f);
                float grit = Mathf.PerlinNoise(x * 0.16f, y * 0.15f);
                float crust = Mathf.PerlinNoise(x * 0.28f + 3f, y * 0.26f);
                return n * 0.62f + grit * 0.26f + crust * 0.12f;
            });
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
