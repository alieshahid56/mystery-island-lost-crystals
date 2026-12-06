using System.Collections.Generic;
using UnityEngine;

namespace MysteryIsland
{
    /// <summary>Procedural meshes: cones (pines, thorns, spikes, stalactites) and faceted crystals.</summary>
    public static class MeshUtil
    {
        static readonly Dictionary<string, Mesh> cache = new Dictionary<string, Mesh>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { cache.Clear(); }
        public static void ClearCache() { cache.Clear(); }

        static void Tri(List<Vector3> v, List<int> t, Vector3 a, Vector3 b, Vector3 c, Vector3 center)
        {
            Vector3 n = Vector3.Cross(b - a, c - a);
            Vector3 mid = (a + b + c) / 3f;
            if (Vector3.Dot(n, mid - center) < 0f) { Vector3 tmp = b; b = c; c = tmp; }
            int i = v.Count;
            v.Add(a); v.Add(b); v.Add(c);
            t.Add(i); t.Add(i + 1); t.Add(i + 2);
        }

        static Mesh Finish(string name, List<Vector3> v, List<int> t)
        {
            Mesh m = new Mesh();
            m.name = name;
            m.hideFlags = HideFlags.DontUnloadUnusedAsset;
            m.SetVertices(v);
            m.SetTriangles(t, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        /// <summary>Cone with apex at +height and a flat base on y = 0.</summary>
        public static Mesh Cone(int sides, float radius, float height)
        {
            string key = "cone" + sides + "_" + radius.ToString("F2") + "_" + height.ToString("F2");
            Mesh m;
            if (cache.TryGetValue(key, out m) && m != null) return m;
            List<Vector3> v = new List<Vector3>(); List<int> t = new List<int>();
            Vector3 apex = new Vector3(0, height, 0), baseC = Vector3.zero, center = new Vector3(0, height * 0.3f, 0);
            for (int i = 0; i < sides; i++)
            {
                float a0 = Mathf.PI * 2f * i / sides, a1 = Mathf.PI * 2f * (i + 1) / sides;
                Vector3 p0 = new Vector3(Mathf.Cos(a0) * radius, 0, Mathf.Sin(a0) * radius);
                Vector3 p1 = new Vector3(Mathf.Cos(a1) * radius, 0, Mathf.Sin(a1) * radius);
                Tri(v, t, apex, p0, p1, center);
                Tri(v, t, baseC, p0, p1, center);
            }
            m = Finish(key, v, t);
            cache[key] = m;
            return m;
        }

        /// <summary>Hexagonal-style gem: pointed top and bottom, straight sides. Centered on the origin.</summary>
        public static Mesh Crystal(int sides, float radius, float halfBody, float tip)
        {
            string key = "crys" + sides + "_" + radius.ToString("F2") + "_" + halfBody.ToString("F2") + "_" + tip.ToString("F2");
            Mesh m;
            if (cache.TryGetValue(key, out m) && m != null) return m;
            List<Vector3> v = new List<Vector3>(); List<int> t = new List<int>();
            Vector3 top = new Vector3(0, halfBody + tip, 0), bot = new Vector3(0, -halfBody - tip, 0), center = Vector3.zero;
            for (int i = 0; i < sides; i++)
            {
                float a0 = Mathf.PI * 2f * i / sides, a1 = Mathf.PI * 2f * (i + 1) / sides;
                Vector3 u0 = new Vector3(Mathf.Cos(a0) * radius, halfBody, Mathf.Sin(a0) * radius);
                Vector3 u1 = new Vector3(Mathf.Cos(a1) * radius, halfBody, Mathf.Sin(a1) * radius);
                Vector3 l0 = new Vector3(u0.x, -halfBody, u0.z), l1 = new Vector3(u1.x, -halfBody, u1.z);
                Tri(v, t, top, u0, u1, center);
                Tri(v, t, u0, u1, l1, center);
                Tri(v, t, u0, l1, l0, center);
                Tri(v, t, bot, l0, l1, center);
            }
            m = Finish(key, v, t);
            cache[key] = m;
            return m;
        }
    }
}
