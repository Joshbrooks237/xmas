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

        public static float SnowRelief(float x, float z)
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

                float village = 1f - Mathf.SmoothStep(1.18f, 1.28f, r);
                float packed = 0.034f + Mathf.PerlinNoise(x * 2.4f + 1.7f, z * 2.4f + 6.2f) * 0.012f;
                h = Mathf.Lerp(h, packed, village);
            }

            return h;
        }

        public static float SnowHeight(float x, float z)
        {
            return TerrainOriginY + SnowRelief(x, z);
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
                AddQuad(a, b, c, d, normal, normal, normal, normal,
                    PlanarUv(a, normal), PlanarUv(b, normal), PlanarUv(c, normal), PlanarUv(d, normal));
            }

            public void AddQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d,
                Vector3 na, Vector3 nb, Vector3 nc, Vector3 nd,
                Vector2 uva, Vector2 uvb, Vector2 uvc, Vector2 uvd)
            {
                int i = _v.Count;
                _v.Add(a); _v.Add(b); _v.Add(c); _v.Add(d);
                _n.Add(na); _n.Add(nb); _n.Add(nc); _n.Add(nd);
                _uv.Add(uva); _uv.Add(uvb); _uv.Add(uvc); _uv.Add(uvd);
                Vector3 avgN = na + nb + nc + nd;
                Vector3 face = Vector3.Cross(b - a, c - a);
                if (face.sqrMagnitude < 1e-12f)
                    face = Vector3.Cross(c - a, d - a);
                if (Vector3.Dot(face, avgN) >= 0f)
                {
                    _t.Add(i); _t.Add(i + 1); _t.Add(i + 2);
                    _t.Add(i); _t.Add(i + 2); _t.Add(i + 3);
                }
                else
                {
                    _t.Add(i); _t.Add(i + 2); _t.Add(i + 1);
                    _t.Add(i); _t.Add(i + 3); _t.Add(i + 2);
                }
            }

            public void AddTri(Vector3 a, Vector3 b, Vector3 c, Vector3 normal)
            {
                int i = _v.Count;
                _v.Add(a); _v.Add(b); _v.Add(c);
                _n.Add(normal); _n.Add(normal); _n.Add(normal);
                _uv.Add(PlanarUv(a, normal));
                _uv.Add(PlanarUv(b, normal));
                _uv.Add(PlanarUv(c, normal));
                if (Vector3.Dot(Vector3.Cross(b - a, c - a), normal) >= 0f)
                {
                    _t.Add(i); _t.Add(i + 1); _t.Add(i + 2);
                }
                else
                {
                    _t.Add(i); _t.Add(i + 2); _t.Add(i + 1);
                }
            }

            static Vector2 PlanarUv(Vector3 p, Vector3 normal)
            {
                const float scale = 9.2f;
                Vector3 n = new Vector3(Mathf.Abs(normal.x), Mathf.Abs(normal.y), Mathf.Abs(normal.z));
                if (n.y >= n.x && n.y >= n.z)
                    return new Vector2(p.x, p.z) * scale;
                if (n.x >= n.z)
                    return new Vector2(p.z, p.y) * scale;
                return new Vector2(p.x, p.y) * scale;
            }

            public void AddOrientedBox(Vector3 center, Vector3 size, Quaternion rotation)
            {
                Vector3 h = size * 0.5f;
                Vector3[] c =
                {
                    rotation * new Vector3(-h.x, -h.y, -h.z),
                    rotation * new Vector3(-h.x, -h.y, h.z),
                    rotation * new Vector3(-h.x, h.y, -h.z),
                    rotation * new Vector3(-h.x, h.y, h.z),
                    rotation * new Vector3(h.x, -h.y, -h.z),
                    rotation * new Vector3(h.x, -h.y, h.z),
                    rotation * new Vector3(h.x, h.y, -h.z),
                    rotation * new Vector3(h.x, h.y, h.z)
                };
                for (int i = 0; i < c.Length; i++)
                    c[i] += center;

                AddQuad(c[1], c[5], c[7], c[3], rotation * Vector3.forward);
                AddQuad(c[4], c[0], c[2], c[6], rotation * Vector3.back);
                AddQuad(c[5], c[4], c[6], c[7], rotation * Vector3.right);
                AddQuad(c[0], c[1], c[3], c[2], rotation * Vector3.left);
                AddQuad(c[2], c[3], c[7], c[6], rotation * Vector3.up);
                AddQuad(c[0], c[4], c[5], c[1], rotation * Vector3.down);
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
                    AddQuad(b0, b1, t1, t0, n0, n1, n1, n0,
                        new Vector2(i / (float)segments, 0f),
                        new Vector2((i + 1) / (float)segments, 0f),
                        new Vector2((i + 1) / (float)segments, 1f),
                        new Vector2(i / (float)segments, 1f));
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
                            n00, n10, n11, n01,
                            new Vector2(u0, 1f - v0), new Vector2(u1, 1f - v0),
                            new Vector2(u1, 1f - v1), new Vector2(u0, 1f - v1));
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
                AddTri(fl, fr, ridgeF, Vector3.back);
                AddTri(br, bl, ridgeB, Vector3.forward);

                float thick = 0.010f;
                AddQuad(fl + Vector3.down * thick, ridgeF + Vector3.down * thick, ridgeB + Vector3.down * thick, bl + Vector3.down * thick, -nL);
                AddQuad(fr + Vector3.down * thick, br + Vector3.down * thick, ridgeB + Vector3.down * thick, ridgeF + Vector3.down * thick, -nR);

                float fascia = 0.007f;
                AddQuad(new Vector3(-hw, y0 - fascia, -hd), new Vector3(hw, y0 - fascia, -hd), fr, fl, Vector3.back);
                AddQuad(new Vector3(hw, y0 - fascia, hd), new Vector3(-hw, y0 - fascia, hd), bl, br, Vector3.forward);
                AddQuad(fl, fl + Vector3.down * thick, fr + Vector3.down * thick, fr, Vector3.down);
                AddQuad(br, br + Vector3.down * thick, bl + Vector3.down * thick, bl, Vector3.down);
            }

            public void AddGableWall(float width, float wallTop, float rise, float z, bool front)
            {
                float hw = width * 0.5f;
                Vector3 left = new Vector3(-hw, wallTop, z);
                Vector3 right = new Vector3(hw, wallTop, z);
                Vector3 peak = new Vector3(0f, wallTop + rise, z);
                if (front)
                    AddTri(left, right, peak, Vector3.back);
                else
                    AddTri(right, left, peak, Vector3.forward);
            }

            public void AddGableSnow(float width, float depth, float wallTop, float rise, float overhang)
            {
                float hw = width * 0.5f + overhang;
                float hd = depth * 0.5f + overhang;
                float y0 = wallTop + 0.0035f;
                float y1 = wallTop + rise + 0.0025f;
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

            public void AddThickHipRoof(float width, float depth, float wallTop, float rise, float overhang, float thickness, float fascia)
            {
                AddThickHipRoof(width, depth, wallTop, rise, overhang, thickness, fascia, true, true);
            }

            public void AddThickHipRoof(float width, float depth, float wallTop, float rise, float overhang, float thickness, float fascia, bool outer, bool soffit)
            {
                float hw = width * 0.5f + overhang;
                float hd = depth * 0.5f + overhang;
                float y0 = wallTop;
                float y1 = wallTop + rise;
                float ridge = Mathf.Clamp(width * 0.5f - depth * 0.22f, 0.028f, hw - 0.024f);
                Vector3 fl = new Vector3(-hw, y0, -hd);
                Vector3 fr = new Vector3(hw, y0, -hd);
                Vector3 bl = new Vector3(-hw, y0, hd);
                Vector3 br = new Vector3(hw, y0, hd);
                Vector3 r0 = new Vector3(-ridge, y1, 0f);
                Vector3 r1 = new Vector3(ridge, y1, 0f);

                Vector3 nFront = Vector3.Cross(r0 - fl, fr - fl).normalized;
                Vector3 nBack = Vector3.Cross(br - bl, r0 - bl).normalized;
                Vector3 nLeft = Vector3.Cross(bl - fl, r0 - fl).normalized;
                Vector3 nRight = Vector3.Cross(r1 - fr, br - fr).normalized;

                if (outer)
                {
                    AddQuad(fl, r0, r1, fr, nFront);
                    AddQuad(bl, br, r1, r0, nBack);
                    AddTri(fl, bl, r0, nLeft);
                    AddTri(fr, r1, br, nRight);
                }

                Vector3 drop = Vector3.down * thickness;
                Vector3 flI = fl + drop;
                Vector3 frI = fr + drop;
                Vector3 blI = bl + drop;
                Vector3 brI = br + drop;
                Vector3 r0I = r0 + drop;
                Vector3 r1I = r1 + drop;
                if (soffit)
                {
                    AddQuad(frI, r1I, r0I, flI, -nFront);
                    AddQuad(r0I, r1I, brI, blI, -nBack);
                    AddTri(flI, r0I, blI, -nLeft);
                    AddTri(frI, brI, r1I, -nRight);
                }

                if (outer)
                {
                    float yF = y0 - fascia;
                    AddQuad(new Vector3(-hw, yF, -hd), new Vector3(hw, yF, -hd), fr, fl, Vector3.back);
                    AddQuad(new Vector3(hw, yF, hd), new Vector3(-hw, yF, hd), bl, br, Vector3.forward);
                    AddQuad(new Vector3(-hw, yF, hd), new Vector3(-hw, yF, -hd), fl, bl, Vector3.left);
                    AddQuad(new Vector3(hw, yF, -hd), new Vector3(hw, yF, hd), br, fr, Vector3.right);

                    AddQuad(fl, flI, frI, fr, Vector3.down);
                    AddQuad(br, brI, blI, bl, Vector3.down);
                    AddQuad(bl, blI, flI, fl, Vector3.down);
                    AddQuad(fr, frI, brI, br, Vector3.down);
                }
            }

            public void AddLeafletFrond(Vector3 origin, float length, float droop, Quaternion rotation, int leaflets)
            {
                leaflets = Mathf.Max(6, leaflets);
                Vector3 prev = origin;
                float prevR = 0.0034f;
                for (int i = 1; i <= 7; i++)
                {
                    float t = i / 7f;
                    Vector3 next = origin + rotation * new Vector3(0f, -droop * t * t, t * length);
                    float r = Mathf.Lerp(0.0034f, 0.0012f, t);
                    AddCylinderBetween(prev, next, prevR, r, 5);
                    prev = next;
                    prevR = r;
                }

                for (int i = 1; i <= leaflets; i++)
                {
                    float t = i / (float)(leaflets + 1);
                    Vector3 center = origin + rotation * new Vector3(0f, -droop * t * t, t * length);
                    float leafletLen = length * Mathf.Lerp(0.28f, 0.10f, t);
                    float leafletW = leafletLen * 0.18f;
                    float yaw = 58f + t * 10f;
                    AddLeaflet(center, rotation * Quaternion.Euler(8f + t * 18f, yaw, 12f), leafletLen, leafletW);
                    AddLeaflet(center, rotation * Quaternion.Euler(8f + t * 18f, -yaw, -12f), leafletLen, leafletW);
                }
            }

            void AddLeaflet(Vector3 origin, Quaternion rotation, float length, float width)
            {
                Vector3 tip = origin + rotation * new Vector3(0f, -length * 0.18f, length);
                Vector3 right = rotation * Vector3.right * width;
                Vector3 mid = Vector3.Lerp(origin, tip, 0.45f);
                Vector3 n = Vector3.Cross(tip - origin, right).normalized;
                if (n.sqrMagnitude < 0.0001f)
                    n = rotation * Vector3.up;
                AddTri(origin, mid - right, tip, n);
                AddTri(origin, tip, mid + right, n);
                AddTri(origin, tip, mid - right, -n);
                AddTri(origin, mid + right, tip, -n);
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
                        Vector3 n00 = TorusNormal(a0, b0);
                        Vector3 n10 = TorusNormal(a1, b0);
                        Vector3 n01 = TorusNormal(a0, b1);
                        Vector3 n11 = TorusNormal(a1, b1);
                        AddQuad(center + rot * p00, center + rot * p10, center + rot * p11, center + rot * p01,
                            rot * n00, rot * n10, rot * n11, rot * n01,
                            new Vector2(i / (float)segs, j / (float)tubeSegs),
                            new Vector2((i + 1) / (float)segs, j / (float)tubeSegs),
                            new Vector2((i + 1) / (float)segs, (j + 1) / (float)tubeSegs),
                            new Vector2(i / (float)segs, (j + 1) / (float)tubeSegs));
                    }
                }
            }

            static Vector3 TorusNormal(float a, float b)
            {
                return new Vector3(Mathf.Cos(a) * Mathf.Cos(b), Mathf.Sin(b), Mathf.Sin(a) * Mathf.Cos(b)).normalized;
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

            public void AddFrond(Vector3 origin, float length, float width, float droop, Quaternion rotation)
            {
                const int segs = 6;
                Vector3 prevL = origin;
                Vector3 prevR = origin;
                for (int i = 1; i <= segs; i++)
                {
                    float t = i / (float)segs;
                    float w = width * (1f - t * 0.82f);
                    Vector3 local = new Vector3(0f, -droop * t * t, t * length);
                    Vector3 center = origin + rotation * local;
                    Vector3 right = rotation * Vector3.right * w;
                    Vector3 nextL = center - right;
                    Vector3 nextR = center + right;
                    Vector3 n = Vector3.Cross(nextR - prevL, nextL - prevL).normalized;
                    if (n.sqrMagnitude < 0.0001f)
                        n = rotation * Vector3.up;
                    AddQuad(prevL, prevR, nextR, nextL, n);
                    AddQuad(prevR, prevL, nextL, nextR, -n);
                    prevL = nextL;
                    prevR = nextR;
                }
            }

            public void AddSteps(Vector3 origin, float width, int count, float rise, float run, Vector3 forward)
            {
                forward.y = 0f;
                if (forward.sqrMagnitude < 0.0001f)
                    forward = Vector3.back;
                forward.Normalize();
                Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
                for (int i = 0; i < count; i++)
                {
                    Vector3 center = origin + forward * (run * (i + 0.5f)) + Vector3.up * (rise * (i + 0.5f));
                    Vector3 size = new Vector3(
                        Mathf.Abs(right.x) * width + Mathf.Abs(forward.x) * run,
                        rise,
                        Mathf.Abs(right.z) * width + Mathf.Abs(forward.z) * run);
                    if (size.x < 0.004f) size.x = width;
                    if (size.z < 0.004f) size.z = run;
                    AddBox(center, size);
                }
            }

            public void AddRailing(Vector3 a, Vector3 b, float height, float postEvery)
            {
                Vector3 delta = b - a;
                float len = delta.magnitude;
                if (len < 0.001f)
                    return;
                int posts = Mathf.Max(2, Mathf.RoundToInt(len / Mathf.Max(0.012f, postEvery)) + 1);
                for (int i = 0; i < posts; i++)
                {
                    Vector3 p = Vector3.Lerp(a, b, i / (float)(posts - 1));
                    AddCylinder(p, 0.0040f, height, 8);
                }

                AddCylinderBetween(a + Vector3.up * height, b + Vector3.up * height, 0.0042f, 0.0042f, 8);
                AddCylinderBetween(a + Vector3.up * (height * 0.52f), b + Vector3.up * (height * 0.52f), 0.0032f, 0.0032f, 8);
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
