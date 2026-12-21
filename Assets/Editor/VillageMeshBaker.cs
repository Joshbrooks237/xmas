using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Combines Phase 4 architectural geometry by material so residences stay
    /// detailed without flooding WebGL with primitive draw calls.
    /// </summary>
    public sealed class VillageMeshBaker
    {
        readonly Dictionary<Material, VillageMeshKit.Draft> _drafts = new Dictionary<Material, VillageMeshKit.Draft>();

        VillageMeshKit.Draft Draft(Material mat)
        {
            if (!_drafts.TryGetValue(mat, out var draft))
            {
                draft = new VillageMeshKit.Draft();
                _drafts[mat] = draft;
            }

            return draft;
        }

        public void Box(Material mat, Vector3 center, Vector3 size)
        {
            Draft(mat).AddBox(center, size);
        }

        public void OrientedBox(Material mat, Vector3 center, Vector3 size, Quaternion rotation)
        {
            Draft(mat).AddOrientedBox(center, size, rotation);
        }

        public void Cylinder(Material mat, Vector3 baseCenter, float radius, float height, int segments = 16)
        {
            Draft(mat).AddCylinder(baseCenter, radius, height, segments);
        }

        public void CylinderBetween(Material mat, Vector3 a, Vector3 b, float ra, float rb, int segments = 12)
        {
            Draft(mat).AddCylinderBetween(a, b, ra, rb, segments);
        }

        public void Sphere(Material mat, Vector3 center, float radius, int lon = 16, int lat = 12)
        {
            Draft(mat).AddSphere(center, radius, lon, lat);
        }

        public void Cone(Material mat, Vector3 baseCenter, float radius, float height, int segments = 18)
        {
            Draft(mat).AddCone(baseCenter, radius, height, segments);
        }

        public void Gable(Material mat, float width, float depth, float wallTop, float rise, float overhang)
        {
            Draft(mat).AddGableRoof(width, depth, wallTop, rise, overhang);
        }

        public void GableWall(Material mat, float width, float wallTop, float rise, float z, bool front)
        {
            Draft(mat).AddGableWall(width, wallTop, rise, z, front);
        }

        public void GableSnow(Material mat, float width, float depth, float wallTop, float rise, float overhang)
        {
            Draft(mat).AddGableSnow(width, depth, wallTop, rise, overhang);
        }

        public void Hip(Material mat, float width, float depth, float wallTop, float rise, float overhang)
        {
            Draft(mat).AddHipRoof(width, depth, wallTop, rise, overhang);
        }

        public void ThickHip(Material mat, float width, float depth, float wallTop, float rise, float overhang, float thickness, float fascia)
        {
            Draft(mat).AddThickHipRoof(width, depth, wallTop, rise, overhang, thickness, fascia);
        }

        public void ThickHipOuter(Material mat, float width, float depth, float wallTop, float rise, float overhang, float thickness, float fascia)
        {
            Draft(mat).AddThickHipRoof(width, depth, wallTop, rise, overhang, thickness, fascia, true, false);
        }

        public void ThickHipSoffit(Material mat, float width, float depth, float wallTop, float rise, float overhang, float thickness, float fascia)
        {
            Draft(mat).AddThickHipRoof(width, depth, wallTop, rise, overhang, thickness, fascia, false, true);
        }

        public void Shed(Material mat, float width, float depth, float wallTop, float rise, float overhang)
        {
            Draft(mat).AddShedRoof(width, depth, wallTop, rise, overhang);
        }

        public void Star(Material mat, Vector3 center, float outer, float inner, float depth)
        {
            Draft(mat).AddStar(center, outer, inner, depth);
        }

        public void Disc(Material mat, Vector3 center, float radius, int segments, Vector3 normal)
        {
            Draft(mat).AddDisc(center, radius, segments, normal);
        }

        public void Torus(Material mat, Vector3 center, float radius, float tube, Vector3 axis)
        {
            Torus(mat, center, radius, tube, axis, 12, 6);
        }

        public void Torus(Material mat, Vector3 center, float radius, float tube, Vector3 axis, int segs, int tubeSegs)
        {
            Draft(mat).AddTorus(center, radius, tube, segs, tubeSegs, axis);
        }

        public void Frond(Material mat, Vector3 origin, float length, float width, float droop, Quaternion rotation)
        {
            Draft(mat).AddFrond(origin, length, width, droop, rotation);
        }

        public void LeafletFrond(Material mat, Vector3 origin, float length, float droop, Quaternion rotation, int leaflets = 9)
        {
            Draft(mat).AddLeafletFrond(origin, length, droop, rotation, leaflets);
        }

        public void Steps(Material mat, Vector3 origin, float width, int count, float rise, float run, Vector3 forward)
        {
            Draft(mat).AddSteps(origin, width, count, rise, run, forward);
        }

        public void Railing(Material mat, Vector3 a, Vector3 b, float height, float postEvery)
        {
            Draft(mat).AddRailing(a, b, height, postEvery);
        }

        public void Horn(Material mat, Vector3 origin, float length, float curl, bool left)
        {
            Draft(mat).AddHorn(origin, length, curl, 6, left);
        }

        public void Apply(GameObject root, string prefix)
        {
            int i = 0;
            foreach (var kv in _drafts)
            {
                string safeMat = kv.Key != null ? kv.Key.name.Replace(" ", "") : "Mat";
                string name = prefix + "_" + safeMat + "_" + i;
                Mesh mesh = VillageLook.SaveVillageMesh(kv.Value.Bake(name), name);
                var go = new GameObject(safeMat);
                go.transform.SetParent(root.transform, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = go.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = kv.Key;
                bool glow = kv.Key != null && kv.Key.IsKeywordEnabled("_EMISSION");
                bool glass = kv.Key != null && kv.Key.renderQueue >= 3000;
                renderer.shadowCastingMode = glow || glass ? ShadowCastingMode.Off : ShadowCastingMode.On;
                i++;
            }
        }
    }
}
