using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Builds the Phase 2 snow globe scene, project settings, prefabs, and a verification screenshot.
    /// Invoke with: -executeMethod SnowGlobe.Editor.SnowGlobeSceneBuilder.BuildAll
    /// </summary>
    public static class SnowGlobeSceneBuilder
    {
        const string ScenePath = "Assets/Scenes/SnowGlobe.unity";
        const string ScreenshotPath = "Assets/Generated/phase2-preview.png";

        [MenuItem("Snow Globe/Build Phase 2 Foundation")]
        public static void BuildAll()
        {
            try
            {
                SnowGlobeAssetFactory.EnsureFolders();
                ConfigureProject();
                GeneratedAssets assets = GenerateAssets();
                BuildScene(assets);
                CapturePreview();
                WriteReport("Phase 2 foundation built successfully.");
                Debug.Log("Snow Globe Phase 2 foundation built.");
            }
            catch (System.Exception ex)
            {
                WriteReport("FAILED: " + ex);
                Debug.LogError(ex);
                throw;
            }
        }

        public static void CaptureOnly()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            CapturePreview();
        }

        static void ConfigureProject()
        {
            PlayerSettings.companyName = "Family Snow Globe";
            PlayerSettings.productName = "Christmas 2026";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.runInBackground = true;
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.memorySize = 256;
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
            PlayerSettings.WebGL.dataCaching = true;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.WebGL, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL, new[] { GraphicsDeviceType.OpenGLES3 });

            var playerSettings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (playerSettings != null && playerSettings.Length > 0)
            {
                var so = new SerializedObject(playerSettings[0]);
                SerializedProperty input = so.FindProperty("activeInputHandler");
                if (input != null)
                {
                    input.intValue = 2; // Both
                    so.ApplyModifiedPropertiesWithoutUndo();
                }

                SerializedProperty webMem = so.FindProperty("webGLInitialMemorySize");
                if (webMem != null)
                {
                    webMem.intValue = 256;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            QualitySettings.shadows = UnityEngine.ShadowQuality.All;
            QualitySettings.shadowResolution = UnityEngine.ShadowResolution.High;
            EditorSettings.serializationMode = SerializationMode.ForceText;
        }

        static GeneratedAssets GenerateAssets()
        {
            var snowAlbedo = SnowGlobeAssetFactory.SaveTexture(SnowGlobeAssetFactory.CreateSnowAlbedo(512), "SnowAlbedo");
            var snowNormal = SnowGlobeAssetFactory.SaveTexture(SnowGlobeAssetFactory.CreateSnowNormal(512), "SnowNormal", true);
            var wood = SnowGlobeAssetFactory.SaveTexture(SnowGlobeAssetFactory.CreateWoodAlbedo(512), "WalnutAlbedo");
            var marble = SnowGlobeAssetFactory.SaveTexture(SnowGlobeAssetFactory.CreateMarbleAlbedo(512), "MarbleAlbedo");
            var flake = SnowGlobeAssetFactory.SaveTexture(SnowGlobeAssetFactory.CreateSnowflake(64), "Snowflake");
            var inscription = SnowGlobeAssetFactory.SaveTexture(SnowGlobeAssetFactory.CreateInscription(1024, 192), "Inscription");

            var assets = new GeneratedAssets
            {
                GlassOuterMesh = SnowGlobeAssetFactory.SaveMesh(SnowGlobeAssetFactory.CreateSphere(SnowGlobeAssetFactory.GlobeRadius, 64, 48), "GlassOuter"),
                GlassInnerMesh = SnowGlobeAssetFactory.SaveMesh(SnowGlobeAssetFactory.CreateSphere(SnowGlobeAssetFactory.GlobeRadius * 0.975f, 48, 32), "GlassInner"),
                HazeMesh = SnowGlobeAssetFactory.SaveMesh(SnowGlobeAssetFactory.CreateSphere(SnowGlobeAssetFactory.GlobeRadius * 0.94f, 32, 24), "InteriorHaze"),
                TerrainMesh = SnowGlobeAssetFactory.SaveMesh(SnowGlobeAssetFactory.CreateSnowTerrain(1.28f, 72), "SnowTerrain"),
                BaseMesh = SnowGlobeAssetFactory.SaveMesh(SnowGlobeAssetFactory.CreateLathe(BaseProfile(), 64, "OrnamentBase"), "OrnamentBase"),
                GoldRingMesh = SnowGlobeAssetFactory.SaveMesh(SnowGlobeAssetFactory.CreateLathe(GoldRingProfile(), 64, "GoldRing"), "GoldRing"),
                NeckMesh = SnowGlobeAssetFactory.SaveMesh(SnowGlobeAssetFactory.CreateLathe(NeckProfile(), 48, "GlobeNeck"), "GlobeNeck"),
                PlaqueMesh = SnowGlobeAssetFactory.SaveMesh(SnowGlobeAssetFactory.CreateQuad("InscriptionQuad"), "InscriptionQuad"),
                TreeFoliage = SnowGlobeAssetFactory.SaveMesh(SnowGlobeAssetFactory.CreateCone(0.16f, 0.38f, 10), "EvergreenFoliage"),
                SnowCap = SnowGlobeAssetFactory.SaveMesh(SnowGlobeAssetFactory.CreateCone(0.12f, 0.16f, 10), "EvergreenSnowCap"),
                GlassOuter = SnowGlobeAssetFactory.SaveMaterial(SnowGlobeAssetFactory.CreateGlass("GlassOuter", false), "GlassOuter"),
                GlassInner = SnowGlobeAssetFactory.SaveMaterial(SnowGlobeAssetFactory.CreateGlass("GlassInner", true), "GlassInner"),
                Snow = SnowGlobeAssetFactory.SaveMaterial(SnowGlobeAssetFactory.CreateLit("Snow", Color.white, 0.02f, 0.38f, snowAlbedo, snowNormal), "Snow"),
                Walnut = SnowGlobeAssetFactory.SaveMaterial(SnowGlobeAssetFactory.CreateLit("Walnut", Color.white, 0.08f, 0.42f, wood), "Walnut"),
                Marble = SnowGlobeAssetFactory.SaveMaterial(SnowGlobeAssetFactory.CreateLit("Marble", Color.white, 0.18f, 0.72f, marble), "Marble"),
                Gold = SnowGlobeAssetFactory.SaveMaterial(SnowGlobeAssetFactory.CreateLit("AntiqueGold", new Color(0.83f, 0.66f, 0.28f), 1f, 0.42f), "AntiqueGold"),
                Bark = SnowGlobeAssetFactory.SaveMaterial(SnowGlobeAssetFactory.CreateLit("Bark", new Color(0.22f, 0.13f, 0.07f), 0.02f, 0.22f), "Bark"),
                Evergreen = SnowGlobeAssetFactory.SaveMaterial(SnowGlobeAssetFactory.CreateLit("Evergreen", new Color(0.06f, 0.16f, 0.08f), 0.0f, 0.22f), "Evergreen"),
                Ice = SnowGlobeAssetFactory.SaveMaterial(SnowGlobeAssetFactory.CreateLit("Ice", new Color(0.55f, 0.70f, 0.80f, 0.85f), 0.05f, 0.92f), "Ice"),
                Plaque = SnowGlobeAssetFactory.SaveMaterial(CreateUnlit("InscriptionPlaque", inscription), "InscriptionPlaque"),
                Particle = SnowGlobeAssetFactory.SaveMaterial(SnowGlobeAssetFactory.CreateParticleMaterial(flake), "SnowParticle")
            };

            var hazeShader = Shader.Find("SnowGlobe/Haze");
            var haze = new Material(hazeShader) { name = "InteriorHaze" };
            haze.SetColor("_Color", new Color(0.70f, 0.80f, 0.90f, 0.028f));
            assets.Haze = SnowGlobeAssetFactory.SaveMaterial(haze, "InteriorHaze");

            assets.Ice.SetFloat("_Surface", 1f);
            assets.Ice.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            assets.Ice.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            assets.Ice.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            assets.Ice.SetFloat("_ZWrite", 0f);
            assets.Ice.renderQueue = 3000;

            CreateEvergreenPrefab(assets);
            AssetDatabase.SaveAssets();
            return assets;
        }

        static void CreateEvergreenPrefab(GeneratedAssets assets)
        {
            var root = new GameObject("EvergreenTree");
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk";
            trunk.transform.SetParent(root.transform, false);
            trunk.transform.localScale = new Vector3(0.045f, 0.08f, 0.045f);
            trunk.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            trunk.GetComponent<MeshRenderer>().sharedMaterial = assets.Bark;
            Object.DestroyImmediate(trunk.GetComponent<Collider>());

            for (int i = 0; i < 4; i++)
            {
                var foliage = new GameObject("Foliage" + i);
                foliage.transform.SetParent(root.transform, false);
                foliage.transform.localPosition = new Vector3(0f, 0.10f + i * 0.13f, 0f);
                foliage.transform.localScale = Vector3.one * (1.22f - i * 0.20f);
                foliage.AddComponent<MeshFilter>().sharedMesh = assets.TreeFoliage;
                foliage.AddComponent<MeshRenderer>().sharedMaterial = assets.Evergreen;

                var cap = new GameObject("SnowCap" + i);
                cap.transform.SetParent(foliage.transform, false);
                cap.transform.localPosition = new Vector3(0f, 0.20f, 0f);
                cap.AddComponent<MeshFilter>().sharedMesh = assets.SnowCap;
                cap.AddComponent<MeshRenderer>().sharedMaterial = assets.Snow;
            }

            PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/EvergreenTree.prefab");
            Object.DestroyImmediate(root);
        }

        static void BuildScene(GeneratedAssets assets)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var experience = new GameObject("SnowGlobeExperience");
            experience.AddComponent<SnowGlobePresentation>();

            var lighting = new GameObject("Lighting");
            lighting.transform.SetParent(experience.transform, false);
            CreateLighting(lighting.transform);

            var globeRoot = new GameObject("SnowGlobe");
            globeRoot.transform.SetParent(experience.transform, false);

            var baseRoot = new GameObject("OrnamentBase");
            baseRoot.transform.SetParent(globeRoot.transform, false);
            CreateBase(baseRoot.transform, assets);

            var interior = new GameObject("Interior");
            interior.transform.SetParent(globeRoot.transform, false);
            interior.transform.localPosition = new Vector3(0f, 2.18f, 0f);
            CreateInterior(interior.transform, assets);

            var glass = new GameObject("Glass");
            glass.transform.SetParent(globeRoot.transform, false);
            glass.transform.localPosition = new Vector3(0f, 2.18f, 0f);
            CreateGlass(glass.transform, assets);

            CreateCamera(experience.transform, globeRoot.transform);
            CreateVolume(experience.transform);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings();
            AssetDatabase.SaveAssets();
        }

        static void CreateLighting(Transform parent)
        {
            var moon = new GameObject("Moon Key");
            moon.transform.SetParent(parent, false);
            moon.transform.rotation = Quaternion.Euler(38f, -35f, 0f);
            var moonLight = moon.AddComponent<Light>();
            moonLight.type = LightType.Directional;
            moonLight.color = new Color(0.72f, 0.80f, 0.95f);
            moonLight.intensity = 0.85f;
            moonLight.shadows = LightShadows.Soft;
            moonLight.shadowStrength = 0.78f;

            var warm = new GameObject("Warm Interior Glow");
            warm.transform.SetParent(parent, false);
            warm.transform.position = new Vector3(0.15f, 2.35f, 0.1f);
            var warmLight = warm.AddComponent<Light>();
            warmLight.type = LightType.Point;
            warmLight.color = new Color(1f, 0.72f, 0.38f);
            warmLight.intensity = 0.72f;
            warmLight.range = 2.2f;
            warmLight.shadows = LightShadows.Soft;

            var fill = new GameObject("Warm Fill");
            fill.transform.SetParent(parent, false);
            fill.transform.position = new Vector3(-0.55f, 1.95f, -0.70f);
            var fillLight = fill.AddComponent<Light>();
            fillLight.type = LightType.Point;
            fillLight.color = new Color(1f, 0.78f, 0.52f);
            fillLight.intensity = 0.7f;
            fillLight.range = 2.4f;
            fillLight.shadows = LightShadows.None;

            var rim = new GameObject("Cool Rim");
            rim.transform.SetParent(parent, false);
            rim.transform.position = new Vector3(3.6f, 4.6f, 3.2f);
            var rimLight = rim.AddComponent<Light>();
            rimLight.type = LightType.Point;
            rimLight.color = new Color(0.55f, 0.72f, 1f);
            rimLight.intensity = 0.42f;
            rimLight.range = 4.4f;
            rimLight.shadows = LightShadows.None;

            var probeGo = new GameObject("Globe Reflection Probe");
            probeGo.transform.SetParent(parent, false);
            probeGo.transform.position = new Vector3(0f, 2.18f, 0f);
            var probe = probeGo.AddComponent<ReflectionProbe>();
            probe.mode = ReflectionProbeMode.Realtime;
            probe.refreshMode = ReflectionProbeRefreshMode.OnAwake;
            probe.resolution = 128;
            probe.size = new Vector3(6f, 6f, 6f);
            probe.intensity = 0.55f;
            probe.hdr = true;
        }

        static void CreateBase(Transform parent, GeneratedAssets assets)
        {
            var body = new GameObject("Base Body");
            body.transform.SetParent(parent, false);
            body.AddComponent<MeshFilter>().sharedMesh = assets.BaseMesh;
            body.AddComponent<MeshRenderer>().sharedMaterial = assets.Walnut;

            var marble = new GameObject("Marble Foot");
            marble.transform.SetParent(parent, false);
            marble.transform.localPosition = new Vector3(0f, 0.01f, 0f);
            marble.transform.localScale = new Vector3(1.02f, 0.22f, 1.02f);
            marble.AddComponent<MeshFilter>().sharedMesh = assets.GoldRingMesh;
            var marbleRenderer = marble.AddComponent<MeshRenderer>();
            marbleRenderer.sharedMaterial = assets.Marble;

            var ring = new GameObject("Gold Ring");
            ring.transform.SetParent(parent, false);
            ring.AddComponent<MeshFilter>().sharedMesh = assets.GoldRingMesh;
            ring.AddComponent<MeshRenderer>().sharedMaterial = assets.Gold;

            var neck = new GameObject("Glass Collar");
            neck.transform.SetParent(parent, false);
            neck.AddComponent<MeshFilter>().sharedMesh = assets.NeckMesh;
            neck.AddComponent<MeshRenderer>().sharedMaterial = assets.Gold;

            var plaque = new GameObject("Inscription Plaque");
            plaque.transform.SetParent(parent, false);
            plaque.transform.localPosition = new Vector3(0f, 0.30f, -1.20f);
            plaque.transform.localRotation = Quaternion.identity;
            plaque.transform.localScale = new Vector3(1.32f, 0.26f, 1f);
            plaque.AddComponent<MeshFilter>().sharedMesh = assets.PlaqueMesh;
            var plaqueRenderer = plaque.AddComponent<MeshRenderer>();
            plaqueRenderer.sharedMaterial = assets.Plaque;
            plaqueRenderer.shadowCastingMode = ShadowCastingMode.Off;
        }

        static void CreateInterior(Transform parent, GeneratedAssets assets)
        {
            var terrain = new GameObject("Snow Terrain");
            terrain.transform.SetParent(parent, false);
            terrain.transform.localPosition = new Vector3(0f, -1.28f, 0f);
            terrain.AddComponent<MeshFilter>().sharedMesh = assets.TerrainMesh;
            terrain.AddComponent<MeshRenderer>().sharedMaterial = assets.Snow;
            terrain.AddComponent<MeshCollider>().sharedMesh = assets.TerrainMesh;

            var pond = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pond.name = "Frozen Pond";
            pond.transform.SetParent(parent, false);
            pond.transform.localPosition = new Vector3(0.32f, -1.24f, -0.12f);
            pond.transform.localScale = new Vector3(0.55f, 0.012f, 0.38f);
            pond.GetComponent<MeshRenderer>().sharedMaterial = assets.Ice;
            Object.DestroyImmediate(pond.GetComponent<Collider>());

            PlaceTrees(parent, assets);
            PlaceRocks(parent, assets);
            CreateSnowfall(parent, assets);

            var haze = new GameObject("Interior Haze");
            haze.transform.SetParent(parent, false);
            haze.AddComponent<MeshFilter>().sharedMesh = assets.HazeMesh;
            haze.AddComponent<MeshRenderer>().sharedMaterial = assets.Haze;
        }

        static void PlaceTrees(Transform parent, GeneratedAssets assets)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/EvergreenTree.prefab");
            Vector3[] spots =
            {
                new Vector3(-0.72f, -1.22f, 0.22f),
                new Vector3(-0.48f, -1.20f, 0.58f),
                new Vector3(0.78f, -1.21f, 0.28f),
                new Vector3(0.58f, -1.19f, -0.52f),
                new Vector3(-0.18f, -1.18f, 0.72f),
                new Vector3(0.12f, -1.21f, -0.74f),
                new Vector3(-0.82f, -1.23f, -0.28f),
                new Vector3(0.86f, -1.22f, -0.12f)
            };
            float[] scales = { 1.05f, 0.74f, 0.96f, 0.82f, 0.68f, 1.12f, 0.88f, 0.64f };

            var grove = new GameObject("Landscape Trees");
            grove.transform.SetParent(parent, false);
            for (int i = 0; i < spots.Length; i++)
            {
                GameObject tree = prefab != null
                    ? (GameObject)PrefabUtility.InstantiatePrefab(prefab)
                    : GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                tree.name = "Evergreen " + (i + 1);
                tree.transform.SetParent(grove.transform, false);
                tree.transform.localPosition = spots[i];
                tree.transform.localRotation = Quaternion.Euler(0f, i * 37f, 0f);
                tree.transform.localScale = Vector3.one * scales[i];
            }
        }

        static void PlaceRocks(Transform parent, GeneratedAssets assets)
        {
            var rocks = new GameObject("Snow Rocks");
            rocks.transform.SetParent(parent, false);
            Vector3[] spots =
            {
                new Vector3(-0.28f, -1.24f, -0.38f),
                new Vector3(0.46f, -1.23f, 0.48f),
                new Vector3(-0.78f, -1.25f, 0.08f)
            };
            for (int i = 0; i < spots.Length; i++)
            {
                var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                rock.name = "Rock " + (i + 1);
                rock.transform.SetParent(rocks.transform, false);
                rock.transform.localPosition = spots[i];
                rock.transform.localScale = new Vector3(0.18f + i * 0.03f, 0.10f, 0.14f + i * 0.02f);
                rock.GetComponent<MeshRenderer>().sharedMaterial = assets.Snow;
                Object.DestroyImmediate(rock.GetComponent<Collider>());
            }
        }

        static void CreateSnowfall(Transform parent, GeneratedAssets assets)
        {
            var go = new GameObject("Snowfall");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0f, 1.35f, 0f);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.prewarm = true;
            main.playOnAwake = true;
            main.startLifetime = 7.5f;
            main.startSpeed = 0.02f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.07f);
            main.startColor = new Color(1f, 1f, 1f, 0.9f);
            main.maxParticles = 420;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.gravityModifier = 0.028f;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;

            var emission = ps.emission;
            emission.rateOverTime = 55f;

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.72f;

            var collision = ps.collision;
            collision.enabled = true;
            collision.type = ParticleSystemCollisionType.World;
            collision.mode = ParticleSystemCollisionMode.Collision3D;
            collision.dampen = 1f;
            collision.bounce = 0f;
            collision.lifetimeLoss = 1f;
            collision.quality = ParticleSystemCollisionQuality.High;

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.Local;
            vel.y = new ParticleSystem.MinMaxCurve(-0.22f, -0.10f);
            vel.x = new ParticleSystem.MinMaxCurve(-0.05f, 0.05f);
            vel.z = new ParticleSystem.MinMaxCurve(-0.05f, 0.05f);

            var color = ps.colorOverLifetime;
            color.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.9f, 0.12f), new GradientAlphaKey(0.85f, 0.8f), new GradientAlphaKey(0f, 1f) });
            color.color = grad;

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = assets.Particle;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.maxParticleSize = 0.035f;

            go.AddComponent<SnowfallController>();
        }

        static void CreateGlass(Transform parent, GeneratedAssets assets)
        {
            var outer = new GameObject("Glass Outer");
            outer.transform.SetParent(parent, false);
            outer.AddComponent<MeshFilter>().sharedMesh = assets.GlassOuterMesh;
            var outerRenderer = outer.AddComponent<MeshRenderer>();
            outerRenderer.sharedMaterial = assets.GlassOuter;
            outerRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            var inner = new GameObject("Glass Inner");
            inner.transform.SetParent(parent, false);
            inner.AddComponent<MeshFilter>().sharedMesh = assets.GlassInnerMesh;
            var innerRenderer = inner.AddComponent<MeshRenderer>();
            innerRenderer.sharedMaterial = assets.GlassInner;
            innerRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        static void CreateCamera(Transform parent, Transform globe)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(parent, false);
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.025f, 0.03f, 0.045f, 1f);
            cam.fieldOfView = 30f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 40f;
            cam.allowHDR = true;
            camGo.AddComponent<AudioListener>();
            var extra = camGo.AddComponent<UniversalAdditionalCameraData>();
            extra.renderPostProcessing = true;
            extra.antialiasing = AntialiasingMode.FastApproximateAntialiasing;

            var orbit = camGo.AddComponent<SnowGlobeOrbitCamera>();
            orbit.SetTarget(globe);
            cam.fieldOfView = 30f;
            camGo.transform.position = new Vector3(1.15f, 2.55f, -8.25f);
            camGo.transform.LookAt(new Vector3(0f, 2.12f, 0f));
        }

        static void CreateVolume(Transform parent)
        {
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(1.05f);
            bloom.intensity.Override(0.12f);
            bloom.scatter.Override(0.55f);
            bloom.clamp.Override(1.2f);

            var tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);

            var color = profile.Add<ColorAdjustments>(true);
            color.postExposure.Override(0.12f);
            color.contrast.Override(8f);
            color.saturation.Override(6f);
            color.colorFilter.Override(new Color(1f, 0.97f, 0.93f));

            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.28f);
            vignette.smoothness.Override(0.42f);

            var white = profile.Add<WhiteBalance>(true);
            white.temperature.Override(8f);
            white.tint.Override(-2f);

            AssetDatabase.CreateAsset(profile, "Assets/Settings/SnowGlobeVolumeProfile.asset");

            var volumeGo = new GameObject("Global Volume");
            volumeGo.transform.SetParent(parent, false);
            var volume = volumeGo.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 1f;
            volume.sharedProfile = profile;
        }

        static Material CreateUnlit(string name, Texture albedo)
        {
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            var mat = new Material(shader) { name = name };
            mat.SetColor("_BaseColor", Color.white);
            if (albedo != null)
                mat.SetTexture("_BaseMap", albedo);
            return mat;
        }

        static void AddSceneToBuildSettings()
        {
            var scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
            EditorBuildSettings.scenes = scenes;
        }

        static void CapturePreview()
        {
            if (!File.Exists(ScenePath) && EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            else if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            Camera cam = Camera.main;
            if (cam == null)
            {
                WriteReport("Screenshot skipped: no Main Camera.");
                return;
            }

            cam.fieldOfView = 30f;
            cam.transform.position = new Vector3(1.15f, 2.55f, -8.25f);
            cam.transform.LookAt(new Vector3(0f, 2.12f, 0f));

            foreach (var particles in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
                particles.Simulate(3.5f, true, true);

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
            File.WriteAllBytes(ScreenshotPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            rt.Release();
            Object.DestroyImmediate(rt);
            AssetDatabase.ImportAsset(ScreenshotPath);
            Debug.Log("Wrote preview screenshot to " + ScreenshotPath);
        }

        static Vector2[] BaseProfile()
        {
            return new[]
            {
                new Vector2(0.00f, 0.00f),
                new Vector2(1.22f, 0.00f),
                new Vector2(1.28f, 0.04f),
                new Vector2(1.26f, 0.10f),
                new Vector2(1.12f, 0.16f),
                new Vector2(1.08f, 0.34f),
                new Vector2(1.14f, 0.42f),
                new Vector2(1.05f, 0.50f),
                new Vector2(0.92f, 0.56f),
                new Vector2(0.78f, 0.62f),
                new Vector2(0.00f, 0.62f)
            };
        }

        static Vector2[] GoldRingProfile()
        {
            return new[]
            {
                new Vector2(1.10f, 0.40f),
                new Vector2(1.18f, 0.43f),
                new Vector2(1.18f, 0.48f),
                new Vector2(1.10f, 0.51f)
            };
        }

        static Vector2[] NeckProfile()
        {
            return new[]
            {
                new Vector2(0.70f, 0.60f),
                new Vector2(0.86f, 0.64f),
                new Vector2(0.90f, 0.70f),
                new Vector2(0.84f, 0.76f),
                new Vector2(0.72f, 0.78f)
            };
        }

        static void WriteReport(string message)
        {
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/phase2-build.txt", message + "\n" + System.DateTime.Now);
        }

        class GeneratedAssets
        {
            public Mesh GlassOuterMesh;
            public Mesh GlassInnerMesh;
            public Mesh HazeMesh;
            public Mesh TerrainMesh;
            public Mesh BaseMesh;
            public Mesh GoldRingMesh;
            public Mesh NeckMesh;
            public Mesh PlaqueMesh;
            public Mesh TreeFoliage;
            public Mesh SnowCap;
            public Material GlassOuter;
            public Material GlassInner;
            public Material Haze;
            public Material Snow;
            public Material Walnut;
            public Material Marble;
            public Material Gold;
            public Material Bark;
            public Material Evergreen;
            public Material Ice;
            public Material Plaque;
            public Material Particle;
        }
    }
}
