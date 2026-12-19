using System.Collections.Generic;
using UnityEngine;

namespace SnowGlobe.Editor
{
    /// <summary>
    /// Procedural architectural meshes for the Phase 3 village. Original geometry only.
    /// </summary>
    public static class VillageMeshKit
    {
        public const float TerrainRadius = 1.28f;
        public const float TerrainOriginY = -1.28f;

        public static float SnowHeight(float x, float z)
        {
            float r = Mathf.Sqrt(x * x + z * z);
            float edge = Mathf.Clamp01(1f - r / TerrainRadius);
            float h = 0f;
            if (r <= TerrainRadius)
            {
                h += Mathf.PerlinNoise(x * 0.85f + 12.3f, z * 0.85f + 4.7f) * 0.28f;
                h += Mathf.PerlinNoise(x * 1.85f + 2.1f, z * 1.85f + 8.8f) * 0.10f;
                h += Mathf.PerlinNoise(x * 3.6f, z * 3.6f) * 0.03f;
                h *= Mathf.SmoothStep(0f, 1f, edge);
                h += 0.02f * edge;
            }

            return TerrainOriginY + h;
        }

        public static float FootprintY(float x, float z, float radius)
        {
            float y = SnowHeight(x, z);
            y = Mathf.Max(y, SnowHeight(x + radius, z));
            y = Mathf.Max(y, SnowHeight(x - radius, z));
            y = Mathf.Max(y, SnowHeight(x, z + radius));
            y = Mathf.Max(y, SnowHeight(x, z - radius));
            return y;
        }

        public sealed class Draft
        {
            readonly List<Vector3> _v = new List<Vector3>(256);
            readonly List<Vector3> _n = new List<Vector3>(256);
            readonly List<Vector2> _uv = new List<Vector2>(256);
            readonly List<int> _t = new List<int>(512);

            public void AddQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal)
            {
                int i = _v.Count;
                _v.Add(a); _v.Add(b); _v.Add(c); _v.Add(d);
                _n.Add(normal); _n.Add(normal); _n.Add(normal); _n.Add(normal);
                _uv.Add(new Vector2(0f, 0f));
                _uv.Add(new Vector2(1f, 0f));
                _uv.Add(new Vector2(1f, 1f));
                _uv.Add(new Vector2(0f, 1f));
                _t.Add(i); _t.Add(i + 2); _t.Add(i + 1);
                _t.Add(i); _t.Add(i + 3); _t.Add(i + 2);
            }

            public void AddTri(Vector3 a, Vector3 b, Vector3 c, Vector3 normal)
            {
                int i = _v.Count;
                _v.Add(a); _v.Add(b); _v.Add(c);
                _n.Add(normal); _n.Add(normal); _n.Add(normal);
                _uv.Add(new Vector2(0f, 0f));
                _uv.Add(new Vector2(1f, 0f));
                _uv.Add(new Vector2(0.5f, 1f));
                _t.Add(i); _t.Add(i + 2); _t.Add(i + 1);
            }

            public void AddBox(Vector3 center, Vector3 size)
            {
                Vector3 h = size * 0.5f;
                Vector3 p000 = center + new Vector3(-h.x, -h.y, -h.z);
                Vector3 p001 = center + new Vector3(-h.x, -h.y, h.z);
                Vector3 p010 = center + new Vector3(-h.x, h.y, -h.z);
                Vector3 p011 = center + new Vector3(-h.x, h.y, h.z);
                Vector3 p100 = center + new Vector3(h.x, -h.y, -h.z);
                Vector3 p101 = center + new Vector3(h.x, -h.y, h.z);
                Vector3 p110 = center + new Vector3(h.x, h.y, -h.z);
                Vector3 p111 = center + new Vector3(h.x, h.y, h.z);

                AddQuad(p001, p101, p111, p011, Vector3.forward);
                AddQuad(p100, p000, p010, p110, Vector3.back);
                AddQuad(p101, p100, p110, p111, Vector3.right);
                AddQuad(p000, p001, p011, p010, Vector3.left);
                AddQuad(p010, p011, p111, p110, Vector3.up);
                AddQuad(p000, p100, p101, p001, Vector3.down);
            }

            public void AddCylinder(Vector3 baseCenter, float radius, float height, int segments, bool caps = true)
            {
                segments = Mathf.Max(6, segments);
                for (int i = 0; i < segments; i++)
                {
                    float a0 = i / (float)segments * Mathf.PI * 2f;
                    float a1 = (i + 1) / (float)segments * Mathf.PI * 2f;
                    Vector3 n0 = new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0));
                    Vector3 n1 = new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1));
                    Vector3 b0 = baseCenter + n0 * radius;
                    Vector3 b1 = baseCenter + n1 * radius;
                    Vector3 t0 = b0 + Vector3.up * height;
                    Vector3 t1 = b1 + Vector3.up * height;
                    Vector3 n = ((n0 + n1) * 0.5f).normalized;
                    AddQuad(b0, b1, t1, t0, n);
                    if (caps)
                    {
                        AddTri(baseCenter + Vector3.up * height, t0, t1, Vector3.up);
                        AddTri(baseCenter, b1, b0, Vector3.down);
                    }
                }
            }

            public void AddCone(Vector3 baseCenter, float radius, float height, int segments)
            {
                segments = Mathf.Max(6, segments);
                Vector3 tip = baseCenter + Vector3.up * height;
                for (int i = 0; i < segments; i++)
                {
                    float a0 = i / (float)segments * Mathf.PI * 2f;
                    float a1 = (i + 1) / (float)segments * Mathf.PI * 2f;
                    Vector3 b0 = baseCenter + new Vector3(Mathf.Cos(a0) * radius, 0f, Mathf.Sin(a0) * radius);
                    Vector3 b1 = baseCenter + new Vector3(Mathf.Cos(a1) * radius, 0f, Mathf.Sin(a1) * radius);
                    Vector3 n = Vector3.Cross(b1 - b0, tip - b0).normalized;
                    AddTri(tip, b0, b1, n);
                    AddTri(baseCenter, b1, b0, Vector3.down);
                }
            }

            public void AddSphere(Vector3 center, float radius, int lon, int lat)
            {
                lon = Mathf.Max(6, lon);
                lat = Mathf.Max(4, lat);
                for (int y = 0; y < lat; y++)
                {
                    float v0 = y / (float)lat;
                    float v1 = (y + 1) / (float)lat;
                    float p0 = v0 * Mathf.PI;
                    float p1 = v1 * Mathf.PI;
                    for (int x = 0; x < lon; x++)
                    {
                        float u0 = x / (float)lon;
                        float u1 = (x + 1) / (float)lon;
                        Vector3 n00 = Sph(p0, u0);
                        Vector3 n10 = Sph(p0, u1);
                        Vector3 n01 = Sph(p1, u0);
                        Vector3 n11 = Sph(p1, u1);
                        AddQuad(center + n00 * radius, center + n10 * radius, center + n11 * radius, center + n01 * radius,
                            ((n00 + n10 + n01 + n11) * 0.25f).normalized);
                    }
                }
            }

            static Vector3 Sph(float polar, float u)
            {
                float az = u * Mathf.PI * 2f;
                return new Vector3(Mathf.Sin(polar) * Mathf.Cos(az), Mathf.Cos(polar), Mathf.Sin(polar) * Mathf.Sin(az));
            }

            public void AddGableRoof(float width, float depth, float wallTop, float rise, float overhang)
            {
                float hw = width * 0.5f + overhang;
                float hd = depth * 0.5f + overhang;
                float y0 = wallTop;
                float y1 = wallTop + rise;
                Vector3 fl = new Vector3(-hw, y0, -hd);
                Vector3 fr = new Vector3(hw, y0, -hd);
                Vector3 bl = new Vector3(-hw, y0, hd);
                Vector3 br = new Vector3(hw, y0, hd);
                Vector3 ridgeF = new Vector3(0f, y1, -hd);
                Vector3 ridgeB = new Vector3(0f, y1, hd);

                Vector3 nL = Vector3.Cross(bl - fl, ridgeF - fl).normalized;
                Vector3 nR = Vector3.Cross(ridgeF - fr, br - fr).normalized;
                AddQuad(fl, bl, ridgeB, ridgeF, nL);
                AddQuad(fr, ridgeF, ridgeB, br, nR);
                AddTri(fl, ridgeF, fr, Vector3.back);
                AddTri(br, ridgeB, bl, Vector3.forward);

                float thick = 0.012f;
                AddQuad(fl + Vector3.down * thick, ridgeF + Vector3.down * thick, ridgeB + Vector3.down * thick, bl + Vector3.down * thick, -nL);
                AddQuad(fr + Vector3.down * thick, br + Vector3.down * thick, ridgeB + Vector3.down * thick, ridgeF + Vector3.down * thick, -nR);
            }

            public void AddHipRoof(float width, float depth, float wallTop, float rise, float overhang)
            {
                float hw = width * 0.5f + overhang;
                float hd = depth * 0.5f + overhang;
                float y0 = wallTop;
                float y1 = wallTop + rise;
                float ridge = Mathf.Max(0.02f, hw - hd * 0.55f);
                Vector3 fl = new Vector3(-hw, y0, -hd);
                Vector3 fr = new Vector3(hw, y0, -hd);
                Vector3 bl = new Vector3(-hw, y0, hd);
                Vector3 br = new Vector3(hw, y0, hd);
                Vector3 r0 = new Vector3(-ridge, y1, 0f);
                Vector3 r1 = new Vector3(ridge, y1, 0f);

                AddTri(fl, bl, r0, Vector3.Cross(bl - fl, r0 - fl).normalized);
                AddTri(fr, r1, br, Vector3.Cross(r1 - fr, br - fr).normalized);
                AddQuad(fl, r0, r1, fr, Vector3.Cross(r0 - fl, fr - fl).normalized);
                AddQuad(bl, br, r1, r0, Vector3.Cross(br - bl, r0 - bl).normalized);
            }

            public void AddShedRoof(float width, float depth, float wallTop, float rise, float overhang)
            {
                float hw = width * 0.5f + overhang;
                float hd = depth * 0.5f + overhang;
                Vector3 fl = new Vector3(-hw, wallTop, -hd);
                Vector3 fr = new Vector3(hw, wallTop, -hd);
                Vector3 bl = new Vector3(-hw, wallTop + rise, hd);
                Vector3 br = new Vector3(hw, wallTop + rise, hd);
                Vector3 n = Vector3.Cross(bl - fl, fr - fl).normalized;
                AddQuad(fl, bl, br, fr, n);
            }

            public void AddStar(Vector3 center, float outer, float inner, float depth)
            {
                var pts = new Vector3[10];
                for (int i = 0; i < 10; i++)
                {
                    float a = -Mathf.PI * 0.5f + i * Mathf.PI / 5f;
                    float r = (i % 2 == 0) ? outer : inner;
                    pts[i] = center + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f);
                }

                Vector3 front = center + Vector3.forward * depth * 0.5f;
                Vector3 back = center - Vector3.forward * depth * 0.5f;
                for (int i = 0; i < 10; i++)
                {
                    Vector3 a = pts[i] + Vector3.forward * depth * 0.5f;
                    Vector3 b = pts[(i + 1) % 10] + Vector3.forward * depth * 0.5f;
                    Vector3 c = pts[(i + 1) % 10] - Vector3.forward * depth * 0.5f;
                    Vector3 d = pts[i] - Vector3.forward * depth * 0.5f;
                    AddTri(front, a, b, Vector3.forward);
                    AddTri(back, d, c, Vector3.back);
                    Vector3 n = Vector3.Cross(b - a, d - a).normalized;
                    AddQuad(a, b, c, d, n);
                }
            }

            public void AddTorus(Vector3 center, float radius, float tube, int segs, int tubeSegs, Vector3 axis)
            {
                segs = Mathf.Max(8, segs);
                tubeSegs = Mathf.Max(5, tubeSegs);
                Quaternion rot = Quaternion.FromToRotation(Vector3.up, axis.normalized);
                for (int i = 0; i < segs; i++)
                {
                    float a0 = i / (float)segs * Mathf.PI * 2f;
                    float a1 = (i + 1) / (float)segs * Mathf.PI * 2f;
                    for (int j = 0; j < tubeSegs; j++)
                    {
                        float b0 = j / (float)tubeSegs * Mathf.PI * 2f;
                        float b1 = (j + 1) / (float)tubeSegs * Mathf.PI * 2f;
                        Vector3 p00 = TorusPoint(radius, tube, a0, b0);
                        Vector3 p10 = TorusPoint(radius, tube, a1, b0);
                        Vector3 p01 = TorusPoint(radius, tube, a0, b1);
                        Vector3 p11 = TorusPoint(radius, tube, a1, b1);
                        Vector3 n = (p00 + p10 + p01 + p11).normalized;
                        AddQuad(center + rot * p00, center + rot * p10, center + rot * p11, center + rot * p01, rot * n);
                    }
                }
            }

            static Vector3 TorusPoint(float radius, float tube, float a, float b)
            {
                float cx = Mathf.Cos(a) * radius;
                float cz = Mathf.Sin(a) * radius;
                return new Vector3(cx + Mathf.Cos(a) * Mathf.Cos(b) * tube, Mathf.Sin(b) * tube, cz + Mathf.Sin(a) * Mathf.Cos(b) * tube);
            }

            public void AddHorn(Vector3 origin, float length, float curl, int segments, bool left)
            {
                segments = Mathf.Max(6, segments);
                float sign = left ? -1f : 1f;
                Vector3 prev = origin;
                float prevR = 0.012f;
                for (int i = 1; i <= segments; i++)
                {
                    float t = i / (float)segments;
                    float ang = t * curl;
                    Vector3 next = origin + new Vector3(sign * Mathf.Sin(ang) * length, t * length * 0.55f, Mathf.Cos(ang) * length * 0.18f);
                    float r = Mathf.Lerp(0.012f, 0.0035f, t);
                    AddCylinderBetween(prev, next, prevR, r, 6);
                    prev = next;
                    prevR = r;
                }
            }

            public void AddCylinderBetween(Vector3 a, Vector3 b, float ra, float rb, int segments)
            {
                Vector3 dir = b - a;
                float len = dir.magnitude;
                if (len < 0.0001f)
                    return;
                Quaternion rot = Quaternion.FromToRotation(Vector3.up, dir / len);
                segments = Mathf.Max(5, segments);
                for (int i = 0; i < segments; i++)
                {
                    float t0 = i / (float)segments * Mathf.PI * 2f;
                    float t1 = (i + 1) / (float)segments * Mathf.PI * 2f;
                    Vector3 n0 = new Vector3(Mathf.Cos(t0), 0f, Mathf.Sin(t0));
                    Vector3 n1 = new Vector3(Mathf.Cos(t1), 0f, Mathf.Sin(t1));
                    Vector3 a0 = a + rot * (n0 * ra);
                    Vector3 a1 = a + rot * (n1 * ra);
                    Vector3 b0 = b + rot * (n0 * rb);
                    Vector3 b1 = b + rot * (n1 * rb);
                    AddQuad(a0, a1, b1, b0, rot * ((n0 + n1) * 0.5f).normalized);
                }
            }

            public void AddDisc(Vector3 center, float radius, int segments, Vector3 normal)
            {
                segments = Mathf.Max(8, segments);
                Quaternion rot = Quaternion.FromToRotation(Vector3.up, normal.normalized);
                for (int i = 0; i < segments; i++)
                {
                    float a0 = i / (float)segments * Mathf.PI * 2f;
                    float a1 = (i + 1) / (float)segments * Mathf.PI * 2f;
                    Vector3 p0 = center + rot * new Vector3(Mathf.Cos(a0) * radius, 0f, Mathf.Sin(a0) * radius);
                    Vector3 p1 = center + rot * new Vector3(Mathf.Cos(a1) * radius, 0f, Mathf.Sin(a1) * radius);
                    AddTri(center, p0, p1, normal.normalized);
                }
            }

            public Mesh Bake(string name)
            {
                var mesh = new Mesh { name = name };
                mesh.SetVertices(_v);
                mesh.SetNormals(_n);
                mesh.SetUVs(0, _uv);
                mesh.SetTriangles(_t, 0);
                mesh.RecalculateBounds();
                mesh.RecalculateTangents();
                return mesh;
            }
        }

        public static Mesh Box(string name, Vector3 size)
        {
            var d = new Draft();
            d.AddBox(Vector3.zero, size);
            return d.Bake(name);
        }

        public static Mesh GableRoof(string name, float width, float depth, float rise, float overhang)
        {
            var d = new Draft();
            d.AddGableRoof(width, depth, 0f, rise, overhang);
            return d.Bake(name);
        }

        public static Mesh HipRoof(string name, float width, float depth, float rise, float overhang)
        {
            var d = new Draft();
            d.AddHipRoof(width, depth, 0f, rise, overhang);
            return d.Bake(name);
        }

        public static Mesh Star(string name, float outer, float inner, float depth)
        {
            var d = new Draft();
            d.AddStar(Vector3.zero, outer, inner, depth);
            return d.Bake(name);
        }

        public static Mesh Cylinder(string name, float radius, float height, int segments)
        {
            var d = new Draft();
            d.AddCylinder(Vector3.zero, radius, height, segments);
            return d.Bake(name);
        }

        public static Mesh PathStrip(string name, Vector3[] points, float width)
        {
            var d = new Draft();
            for (int i = 0; i < points.Length - 1; i++)
            {
                Vector3 a = points[i];
                Vector3 b = points[i + 1];
                Vector3 dir = b - a;
                dir.y = 0f;
                if (dir.sqrMagnitude < 0.00001f)
                    continue;
                Vector3 side = Vector3.Cross(Vector3.up, dir.normalized) * (width * 0.5f);
                Vector3 a0 = a - side;
                Vector3 a1 = a + side;
                Vector3 b0 = b - side;
                Vector3 b1 = b + side;
                a0.y = SnowHeight(a0.x, a0.z) + 0.006f;
                a1.y = SnowHeight(a1.x, a1.z) + 0.006f;
                b0.y = SnowHeight(b0.x, b0.z) + 0.006f;
                b1.y = SnowHeight(b1.x, b1.z) + 0.006f;
                d.AddQuad(a0, a1, b1, b0, Vector3.up);
            }

            return d.Bake(name);
        }
    }
}
