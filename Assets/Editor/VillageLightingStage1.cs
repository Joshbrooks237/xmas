using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Lighting Stage 1: Denise's house and patio, plus the village square lamps and Christmas tree.
    /// Narrow and idempotent. It only edits Light components (colour, intensity, range, and the position of a
    /// few Denise lights) and adds a small group of new local lights. It never edits materials, meshes, shared
    /// prefab assets, builders, render settings, the volume profile, or any other home's objects or light components.
    /// Light edits go through SerializedObject so prefab-instance overrides are recorded on the scene instance only.
    ///
    /// Light spill onto neighbouring homes: the village is compact, so some of these lights unavoidably reach homes
    /// beside Denise and around the square (measured with fixed cameras against the committed scene):
    ///   - Denise Facade Moon Fill (range 0.70) reaches Robert, John Harvey, Karen and Mike, and Sharon.
    ///   - Denise Roof Moon Sheen (range 0.80) reaches Robert and Karen and Mike.
    ///   - Tree Wash 1-3 (range 0.40) still brighten the eaves and facades of Alan (about +8 of 255) and John (about +3).
    ///   - The widened square lamp Street Glow (range 0.34) adds a mild warm lift on Alan, Sharon, John, and Karen and Mike.
    /// Robert's building itself is effectively unchanged. The ranges were trimmed to reduce spill without losing
    /// the fill on Denise's home or the readability of the tree; they do not eliminate spill.
    /// Run through VillageLightingPass: "stage1" (apply in memory) or "stage1save" (apply and save the scene).
    /// </summary>
    public static class VillageLightingStage1
    {
        const string GroupParent = "Lighting";
        const string GroupName = "Stage1 Denise & Square Lights";
        const string ScenePath = "Assets/Scenes/SnowGlobe.unity";

        // Soft warm-white used for every street/porch lamp so the village reads as one family of light.
        static readonly Color LampWarm = new Color(1.00f, 0.83f, 0.60f);
        static readonly Color HomeWarm = new Color(1.00f, 0.84f, 0.64f);
        static readonly Color MoonCool = new Color(0.62f, 0.75f, 1.00f);

        static StringBuilder _log;

        public static void Apply(bool save)
        {
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            _log = new StringBuilder();
            TuneDenise();
            TuneSquareLamps();
            BuildNewLights();

            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/stage1-changes.txt", _log.ToString());
            if (save)
            {
                EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
                EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            }
        }

        // ------------------------------------------------------------------ Denise

        static void TuneDenise()
        {
            var house = GameObject.Find("Denise Brooks Residence");
            var patio = GameObject.Find("Denise Patio");
            if (house != null)
            {
                // Interior Warm Light is intentionally left untouched: a wider range lets it light the roof top through the shell.
                SetLight(house.transform, "Porch Warm Light", HomeWarm, 0.035f, 0.17f);
                SetLight(house.transform, "Yard Fill Light", HomeWarm, 0.025f, 0.22f);
                SetLight(house.transform, "Nativity Glow", new Color(1.00f, 0.86f, 0.66f), 0.040f, 0.16f);
            }

            if (patio != null)
            {
                SetLight(patio.transform, "Patio Warm Light", HomeWarm, 0.040f, 0.24f);
                SetLight(patio.transform, "Patio Fill Light", HomeWarm, 0.030f, 0.22f);
            }

            var pathLamp = GameObject.Find("Denise Path Lamp");
            if (pathLamp != null)
                SetLight(pathLamp.transform, "Street Glow", LampWarm, 0.62f, 0.34f);
        }

        // ------------------------------------------------------------------ square

        static void TuneSquareLamps()
        {
            var names = new List<string>();
            for (int i = 0; i <= 6; i++)
                names.Add("Loop Lamp " + i);
            names.AddRange(new[] { "Park Lamp E", "Park Lamp W", "Square Lamp NE", "Square Lamp NW", "Square Lamp SE", "Square Lamp SW" });

            int tuned = 0;
            foreach (string n in names)
            {
                var lamp = GameObject.Find(n);
                if (lamp == null)
                {
                    _log.AppendLine("MISSING lamp " + n);
                    continue;
                }

                if (SetLight(lamp.transform, "Street Glow", LampWarm, 0.62f, 0.34f))
                    tuned++;
            }

            _log.AppendLine("square lamps tuned: " + tuned + "/" + names.Count);

            var tree = GameObject.Find("Communal Christmas Tree");
            if (tree != null)
                SetLight(tree.transform, "Tree Glow", new Color(1.00f, 0.86f, 0.62f), 0.80f, 0.42f);
        }

        // ------------------------------------------------------------------ new lights

        static void BuildNewLights()
        {
            Transform parent = null;
            var lighting = GameObject.Find(GroupParent);
            if (lighting != null)
                parent = lighting.transform;

            // Rebuild the group from scratch so the pass stays idempotent.
            var old = GameObject.Find(GroupName);
            if (old != null)
                Object.DestroyImmediate(old);

            var group = new GameObject(GroupName);
            if (parent != null)
                group.transform.SetParent(parent, false);

            var tree = GameObject.Find("Communal Christmas Tree");
            if (tree != null)
            {
                Bounds b = RendererBounds(tree.transform);
                float radius = Mathf.Max(b.extents.x, b.extents.z) + 0.16f;
                float baseY = b.min.y;
                float h = b.size.y;
                _log.AppendLine("tree bounds center=" + b.center.ToString("F3") + " size=" + b.size.ToString("F3"));
                // Fairy-light wash: warm lights set around the tree, outside the foliage so the outward faces catch light.
                // Range 0.40 is a compromise: wide enough to keep the tree readable, narrow enough to limit spill onto
                // the roofs and facades of the homes around the square (0.55 spilled about twice as much on Alan's roof).
                float[] angles = { 90f, 210f, 330f };
                float[] heights = { 0.30f, 0.46f, 0.62f };
                for (int i = 0; i < angles.Length; i++)
                {
                    float a = angles[i] * Mathf.Deg2Rad;
                    Vector3 p = new Vector3(b.center.x + Mathf.Cos(a) * radius, baseY + h * heights[i], b.center.z + Mathf.Sin(a) * radius);
                    AddLight(group.transform, "Tree Wash " + (i + 1), p, new Color(1.00f, 0.85f, 0.64f), 0.42f, 0.40f);
                }
            }

            var house = GameObject.Find("Denise Brooks Residence");
            if (house != null)
            {
                // Cool moonlight bounce on Denise's front facade and roof, from the square side (world +z, the front of the house).
                Vector3 front = Vector3.back;
                Vector3 toSquare = new Vector3(0f, 0f, 0.024f) - house.transform.position;
                toSquare.y = 0f;
                if (toSquare.sqrMagnitude > 0.0001f)
                    front = toSquare.normalized;
                Vector3 p = house.transform.position + front * 0.70f + Vector3.up * 0.28f;
                AddLight(group.transform, "Denise Facade Moon Fill", p, MoonCool, 0.50f, 0.70f);

                // Soft cool sheen across Denise's roof so it reads as moonlit shingle instead of a flat dark slab.
                // The range is kept as short as practical (0.80) but still reaches parts of neighbouring homes
                // (see the class summary); the measured effect on them is small.
                Vector3 roofP = house.transform.position + front * 0.15f + Vector3.up * 0.80f;
                AddLight(group.transform, "Denise Roof Moon Sheen", roofP, MoonCool, 0.45f, 0.80f);
            }
        }

        // ------------------------------------------------------------------ helpers

        static bool SetLight(Transform root, string childName, Color color, float intensity, float range)
        {
            Transform t = root.Find(childName);
            if (t == null)
            {
                _log.AppendLine("MISSING " + root.name + "/" + childName);
                return false;
            }

            var light = t.GetComponent<Light>();
            if (light == null)
            {
                _log.AppendLine("MISSING Light on " + root.name + "/" + childName);
                return false;
            }

            _log.AppendLine(root.name + "/" + childName + ": color " + Hex(light.color) + " -> " + Hex(color)
                + ", intensity " + light.intensity.ToString("F3") + " -> " + intensity.ToString("F3")
                + ", range " + light.range.ToString("F3") + " -> " + range.ToString("F3"));

            var so = new SerializedObject(light);
            so.FindProperty("m_Color").colorValue = color;
            so.FindProperty("m_Enabled").boolValue = true;
            so.FindProperty("m_Intensity").floatValue = intensity;
            so.FindProperty("m_Range").floatValue = range;
            so.ApplyModifiedProperties();
            return true;
        }

        static void AddLight(Transform parent, string name, Vector3 worldPos, Color color, float intensity, float range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = worldPos;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
            light.renderMode = LightRenderMode.Auto;
            _log.AppendLine("NEW " + name + " pos=" + worldPos.ToString("F3") + " color " + Hex(color)
                + " intensity " + intensity.ToString("F3") + " range " + range.ToString("F3"));
        }

        static Bounds RendererBounds(Transform root)
        {
            Bounds b = new Bounds(root.position, Vector3.zero);
            bool first = true;
            foreach (var r in root.GetComponentsInChildren<Renderer>(false))
            {
                if (first)
                {
                    b = r.bounds;
                    first = false;
                }
                else
                {
                    b.Encapsulate(r.bounds);
                }
            }

            return b;
        }

        static string Hex(Color c)
        {
            return "#" + ColorUtility.ToHtmlStringRGB(c);
        }
    }
}
