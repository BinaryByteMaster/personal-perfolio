using System.Collections.Generic;
using UnityEngine;

namespace Wordbound.Kit
{
    /// <summary>
    /// Builds flat-shaded low-poly meshes out of simple convex shapes (bevelled boxes, prisms, cones,
    /// blobs, rings). Every face gets its own vertices, so lighting shows crisp facets: the "toy" look.
    /// Triangles are grouped into one sub-mesh per <see cref="KitSlot"/>, so a theme can recolour
    /// a piece by swapping materials.
    ///
    /// Shapes are added in the current local space; use <see cref="Push(Vector3, float, float)"/> /
    /// <see cref="Pop"/> to place parts (like a transform hierarchy).
    /// </summary>
    public class LowPolyBuilder
    {
        readonly List<Vector3> _verts = new List<Vector3>();
        readonly List<Vector3> _normals = new List<Vector3>();
        readonly SortedDictionary<int, List<int>> _tris = new SortedDictionary<int, List<int>>();
        readonly Stack<Matrix4x4> _stack = new Stack<Matrix4x4>();
        Matrix4x4 _xf = Matrix4x4.identity;
        System.Random _rng;

        public LowPolyBuilder(int seed = 1) { _rng = new System.Random(seed); }

        public int TriangleCount
        {
            get
            {
                int n = 0;
                foreach (var kv in _tris) n += kv.Value.Count / 3;
                return n;
            }
        }

        /// <summary>Random number in [min, max) from this builder's seed (stable between rebuilds).</summary>
        public float Rand(float min, float max) => min + (float)_rng.NextDouble() * (max - min);
        public void Reseed(int seed) => _rng = new System.Random(seed);

        // ---- Transform stack ------------------------------------------------------------------------
        public LowPolyBuilder Push(Vector3 position, Quaternion rotation, Vector3 scale)
        {
            _stack.Push(_xf);
            _xf = _xf * Matrix4x4.TRS(position, rotation, scale);
            return this;
        }

        /// <summary>Push a translation plus yaw (Y) and optional roll/pitch in degrees.</summary>
        public LowPolyBuilder Push(Vector3 position, float yaw = 0f, float pitch = 0f, float roll = 0f) =>
            Push(position, Quaternion.Euler(pitch, yaw, roll), Vector3.one);

        public LowPolyBuilder Pop()
        {
            _xf = _stack.Count > 0 ? _stack.Pop() : Matrix4x4.identity;
            return this;
        }

        // ---- Raw faces ---------------------------------------------------------------------------
        /// <summary>
        /// Adds a polygon (fan-triangulated) whose front side faces away from <paramref name="inside"/>.
        /// All shapes here are convex, so passing the shape's centre gives outward-facing triangles.
        /// </summary>
        public void Face(KitSlot slot, Vector3 inside, params Vector3[] poly)
        {
            if (poly.Length < 3) return;
            var c = _xf.MultiplyPoint3x4(inside);
            var p = new Vector3[poly.Length];
            for (int i = 0; i < poly.Length; i++) p[i] = _xf.MultiplyPoint3x4(poly[i]);

            // Decide the winding once for the whole polygon using its centroid.
            var centroid = Vector3.zero;
            foreach (var v in p) centroid += v;
            centroid /= p.Length;
            var n = PolygonNormal(p);
            bool flip = Vector3.Dot(n, centroid - c) < 0f;

            for (int i = 1; i < p.Length - 1; i++)
            {
                if (flip) Tri(slot, p[0], p[i + 1], p[i]);
                else Tri(slot, p[0], p[i], p[i + 1]);
            }
        }

        /// <summary>A thin flat polygon visible from both sides (wings, leaves, fins, banners).</summary>
        public void DoubleFace(KitSlot slot, params Vector3[] poly)
        {
            if (poly.Length < 3) return;
            var p = new Vector3[poly.Length];
            for (int i = 0; i < poly.Length; i++) p[i] = _xf.MultiplyPoint3x4(poly[i]);
            for (int i = 1; i < p.Length - 1; i++)
            {
                Tri(slot, p[0], p[i], p[i + 1]);
                Tri(slot, p[0], p[i + 1], p[i]);
            }
        }

        static Vector3 PolygonNormal(Vector3[] p)
        {
            // Newell's method: robust for slightly non-planar polygons.
            var n = Vector3.zero;
            for (int i = 0; i < p.Length; i++)
            {
                var a = p[i];
                var b = p[(i + 1) % p.Length];
                n.x += (a.y - b.y) * (a.z + b.z);
                n.y += (a.z - b.z) * (a.x + b.x);
                n.z += (a.x - b.x) * (a.y + b.y);
            }
            // Same direction as Cross(b - a, c - a), which is the side Unity renders for winding a, b, c.
            return n;
        }

        void Tri(KitSlot slot, Vector3 a, Vector3 b, Vector3 c)
        {
            var n = Vector3.Cross(b - a, c - a);
            if (n.sqrMagnitude < 1e-12f) return; // degenerate
            n.Normalize();
            if (!_tris.TryGetValue((int)slot, out var list)) _tris[(int)slot] = list = new List<int>();
            int i = _verts.Count;
            _verts.Add(a); _verts.Add(b); _verts.Add(c);
            _normals.Add(n); _normals.Add(n); _normals.Add(n);
            list.Add(i); list.Add(i + 1); list.Add(i + 2);
        }

        // ---- Shapes ------------------------------------------------------------------------------
        /// <summary>Box with chamfered (bevelled) edges. <paramref name="bevel"/> is in metres.</summary>
        public void Box(KitSlot slot, Vector3 center, Vector3 size, float bevel = 0f, float yaw = 0f, float pitch = 0f, float roll = 0f)
        {
            Push(center, yaw, pitch, roll);
            var h = size * 0.5f;
            bevel = Mathf.Clamp(bevel, 0f, Mathf.Min(h.x, Mathf.Min(h.y, h.z)) * 0.95f);
            if (bevel <= 0.0001f)
            {
                var c = new Vector3[8];
                for (int i = 0; i < 8; i++)
                    c[i] = new Vector3((i & 1) == 0 ? -h.x : h.x, (i & 2) == 0 ? -h.y : h.y, (i & 4) == 0 ? -h.z : h.z);
                Face(slot, Vector3.zero, c[0], c[1], c[3], c[2]); // -Z
                Face(slot, Vector3.zero, c[4], c[5], c[7], c[6]); // +Z
                Face(slot, Vector3.zero, c[0], c[2], c[6], c[4]); // -X
                Face(slot, Vector3.zero, c[1], c[3], c[7], c[5]); // +X
                Face(slot, Vector3.zero, c[0], c[1], c[5], c[4]); // -Y
                Face(slot, Vector3.zero, c[2], c[3], c[7], c[6]); // +Y
                Pop();
                return;
            }

            // Corner (sx,sy,sz) has three points, each pushed out along one axis.
            Vector3 V(int axis, int sx, int sy, int sz)
            {
                float x = sx * (axis == 0 ? h.x : h.x - bevel);
                float y = sy * (axis == 1 ? h.y : h.y - bevel);
                float z = sz * (axis == 2 ? h.z : h.z - bevel);
                return new Vector3(x, y, z);
            }

            int[] s = { -1, 1 };
            // 6 main faces
            foreach (int sx in s) Face(slot, Vector3.zero, V(0, sx, -1, -1), V(0, sx, 1, -1), V(0, sx, 1, 1), V(0, sx, -1, 1));
            foreach (int sy in s) Face(slot, Vector3.zero, V(1, -1, sy, -1), V(1, 1, sy, -1), V(1, 1, sy, 1), V(1, -1, sy, 1));
            foreach (int sz in s) Face(slot, Vector3.zero, V(2, -1, -1, sz), V(2, 1, -1, sz), V(2, 1, 1, sz), V(2, -1, 1, sz));
            // 12 edge strips
            foreach (int sx in s) foreach (int sy in s)
                Face(slot, Vector3.zero, V(0, sx, sy, -1), V(1, sx, sy, -1), V(1, sx, sy, 1), V(0, sx, sy, 1));
            foreach (int sx in s) foreach (int sz in s)
                Face(slot, Vector3.zero, V(0, sx, -1, sz), V(2, sx, -1, sz), V(2, sx, 1, sz), V(0, sx, 1, sz));
            foreach (int sy in s) foreach (int sz in s)
                Face(slot, Vector3.zero, V(1, -1, sy, sz), V(2, -1, sy, sz), V(2, 1, sy, sz), V(1, 1, sy, sz));
            // 8 corner triangles
            foreach (int sx in s) foreach (int sy in s) foreach (int sz in s)
                Face(slot, Vector3.zero, V(0, sx, sy, sz), V(1, sx, sy, sz), V(2, sx, sy, sz));
            Pop();
        }

        /// <summary>
        /// N-sided prism / frustum / cone standing on <paramref name="baseCenter"/>. Radii are (x, z) so
        /// it can be oval. A top radius of zero makes a cone.
        /// </summary>
        public void Prism(KitSlot slot, Vector3 baseCenter, Vector2 bottomRadius, Vector2 topRadius, float height, int sides,
            float angleOffset = 0f, bool bottomCap = true, bool topCap = true)
        {
            sides = Mathf.Max(3, sides);
            var bottom = new Vector3[sides];
            var top = new Vector3[sides];
            for (int i = 0; i < sides; i++)
            {
                float a = (angleOffset + 360f * i / sides) * Mathf.Deg2Rad;
                float cos = Mathf.Cos(a), sin = Mathf.Sin(a);
                bottom[i] = baseCenter + new Vector3(cos * bottomRadius.x, 0f, sin * bottomRadius.y);
                top[i] = baseCenter + new Vector3(cos * topRadius.x, height, sin * topRadius.y);
            }
            var inside = baseCenter + Vector3.up * height * 0.5f;
            bool apexTop = topRadius.sqrMagnitude < 1e-8f;
            bool apexBottom = bottomRadius.sqrMagnitude < 1e-8f;
            for (int i = 0; i < sides; i++)
            {
                int j = (i + 1) % sides;
                if (apexTop) Face(slot, inside, bottom[i], bottom[j], top[i]);
                else if (apexBottom) Face(slot, inside, bottom[i], top[j], top[i]);
                else Face(slot, inside, bottom[i], bottom[j], top[j], top[i]);
            }
            if (bottomCap && !apexBottom) Face(slot, inside, bottom);
            if (topCap && !apexTop) Face(slot, inside, top);
        }

        public void Prism(KitSlot slot, Vector3 baseCenter, float bottomRadius, float topRadius, float height, int sides,
            float angleOffset = 0f, bool bottomCap = true, bool topCap = true) =>
            Prism(slot, baseCenter, new Vector2(bottomRadius, bottomRadius), new Vector2(topRadius, topRadius), height, sides,
                angleOffset, bottomCap, topCap);

        /// <summary>Cylinder lying along the local X axis (logs, scroll rolls, bars).</summary>
        public void PrismX(KitSlot slot, Vector3 center, float radius, float length, int sides)
        {
            Push(center, 0f, 0f, 90f);
            Prism(slot, new Vector3(0f, -length * 0.5f, 0f), radius, radius, length, sides);
            Pop();
        }

        /// <summary>Low-poly ellipsoid (slimes, heads, bushes). lon = segments around, lat = bands top to bottom.</summary>
        public void Blob(KitSlot slot, Vector3 center, Vector3 radii, int lon = 8, int lat = 5, float roughness = 0f,
            float flattenBottom = 0f)
        {
            lon = Mathf.Max(3, lon);
            lat = Mathf.Max(2, lat);
            var rings = new Vector3[lat + 1][];
            for (int i = 0; i <= lat; i++)
            {
                float v = Mathf.PI * i / lat; // 0 = top
                float y = Mathf.Cos(v);
                float r = Mathf.Sin(v);
                rings[i] = new Vector3[(i == 0 || i == lat) ? 1 : lon];
                for (int j = 0; j < rings[i].Length; j++)
                {
                    float u = 2f * Mathf.PI * (j + (i % 2) * 0.5f) / lon;
                    var p = rings[i].Length == 1 ? new Vector3(0f, y, 0f) : new Vector3(Mathf.Cos(u) * r, y, Mathf.Sin(u) * r);
                    if (roughness > 0f && rings[i].Length > 1) p *= 1f + Rand(-roughness, roughness);
                    if (flattenBottom > 0f && p.y < -1f + flattenBottom) p.y = -1f + flattenBottom;
                    rings[i][j] = center + Vector3.Scale(p, radii);
                }
            }
            for (int i = 0; i < lat; i++)
            {
                var a = rings[i];
                var b = rings[i + 1];
                if (a.Length == 1)
                {
                    for (int j = 0; j < b.Length; j++) Face(slot, center, a[0], b[j], b[(j + 1) % b.Length]);
                }
                else if (b.Length == 1)
                {
                    for (int j = 0; j < a.Length; j++) Face(slot, center, a[j], a[(j + 1) % a.Length], b[0]);
                }
                else
                {
                    // Offset rings: zig-zag triangles give a nicer faceted look than quads.
                    for (int j = 0; j < lon; j++)
                    {
                        int jn = (j + 1) % lon;
                        if (i % 2 == 0)
                        {
                            Face(slot, center, a[j], b[j], a[jn]);
                            Face(slot, center, a[jn], b[j], b[jn]);
                        }
                        else
                        {
                            Face(slot, center, a[j], b[jn], a[jn]);
                            Face(slot, center, a[j], b[j], b[jn]);
                        }
                    }
                }
            }
        }

        /// <summary>A bumpy rock: a blob with random radius per vertex.</summary>
        public void Rock(KitSlot slot, Vector3 center, Vector3 radii, float roughness = 0.18f) =>
            Blob(slot, center, radii, 7, 4, roughness, 0.35f);

        /// <summary>Flat ring standing on <paramref name="baseCenter"/> (fountain basins, crowns, bowls).</summary>
        public void Ring(KitSlot slot, Vector3 baseCenter, float innerRadius, float outerRadius, float height, int sides,
            float angleOffset = 0f)
        {
            for (int i = 0; i < sides; i++)
            {
                float a0 = (angleOffset + 360f * i / sides) * Mathf.Deg2Rad;
                float a1 = (angleOffset + 360f * (i + 1) / sides) * Mathf.Deg2Rad;
                var d0 = new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0));
                var d1 = new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1));
                var up = Vector3.up * height;
                Hexahedron(slot,
                    baseCenter + d0 * innerRadius, baseCenter + d1 * innerRadius, baseCenter + d1 * outerRadius, baseCenter + d0 * outerRadius,
                    baseCenter + d0 * innerRadius + up, baseCenter + d1 * innerRadius + up, baseCenter + d1 * outerRadius + up,
                    baseCenter + d0 * outerRadius + up);
            }
        }

        /// <summary>
        /// Six-sided convex solid from 8 corners: b0..b3 the bottom loop, t0..t3 the matching top loop.
        /// Good for wedges, ramps, tapered blocks and ring segments.
        /// </summary>
        public void Hexahedron(KitSlot slot, Vector3 b0, Vector3 b1, Vector3 b2, Vector3 b3, Vector3 t0, Vector3 t1, Vector3 t2, Vector3 t3)
        {
            var c = (b0 + b1 + b2 + b3 + t0 + t1 + t2 + t3) / 8f;
            Face(slot, c, b0, b1, b2, b3);
            Face(slot, c, t0, t1, t2, t3);
            Face(slot, c, b0, b1, t1, t0);
            Face(slot, c, b1, b2, t2, t1);
            Face(slot, c, b2, b3, t3, t2);
            Face(slot, c, b3, b0, t0, t3);
        }

        /// <summary>Wedge / ramp: full height at -Z, zero height at +Z.</summary>
        public void Wedge(KitSlot slot, Vector3 center, Vector3 size)
        {
            var h = size * 0.5f;
            var c = center;
            Hexahedron(slot,
                c + new Vector3(-h.x, -h.y, -h.z), c + new Vector3(h.x, -h.y, -h.z), c + new Vector3(h.x, -h.y, h.z), c + new Vector3(-h.x, -h.y, h.z),
                c + new Vector3(-h.x, h.y, -h.z), c + new Vector3(h.x, h.y, -h.z), c + new Vector3(h.x, -h.y + 0.001f, h.z), c + new Vector3(-h.x, -h.y + 0.001f, h.z));
        }

        // ---- Output ------------------------------------------------------------------------------
        /// <summary>Creates the mesh; <paramref name="slots"/> lists the paint slot of each sub-mesh, in order.</summary>
        public Mesh ToMesh(string name, out KitSlot[] slots)
        {
            var mesh = new Mesh { name = name };
            if (_verts.Count > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(_verts);
            mesh.SetNormals(_normals);
            mesh.subMeshCount = _tris.Count;
            slots = new KitSlot[_tris.Count];
            int s = 0;
            foreach (var kv in _tris)
            {
                slots[s] = (KitSlot)kv.Key;
                mesh.SetTriangles(kv.Value, s);
                s++;
            }
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
