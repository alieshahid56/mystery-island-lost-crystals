using UnityEngine;

namespace MysteryIsland
{
    /// <summary>WorldKit: helpers that build scenery and gameplay objects from primitives.</summary>
    public static class WK
    {
        static readonly Color[] Greens =
        {
            new Color(0.22f, 0.55f, 0.2f), new Color(0.3f, 0.62f, 0.22f), new Color(0.18f, 0.48f, 0.26f), new Color(0.38f, 0.66f, 0.28f)
        };

        public static GameObject Prim(PrimitiveType t, string name, Transform parent, Vector3 pos, Vector3 scale, Material m, bool collider = true)
        {
            GameObject go = GameObject.CreatePrimitive(t);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            if (m != null) go.GetComponent<Renderer>().sharedMaterial = m;
            if (!collider)
            {
                Collider c = go.GetComponent<Collider>();
                if (c != null) Object.DestroyImmediate(c);
            }
            return go;
        }

        public static GameObject Box(string name, Transform parent, Vector3 center, Vector3 size, Material m, bool collider = true)
        {
            return Prim(PrimitiveType.Cube, name, parent, center, size, m, collider);
        }

        /// <summary>Textured block whose texture repeats about every 4 metres.</summary>
        public static GameObject Stone(string name, Transform parent, Vector3 center, Vector3 size, Texture tex, Color tint, bool collider = true)
        {
            bool slab = size.y < 1f;
            float tx = slab ? size.x / 4f : Mathf.Max(size.x, size.z) / 4f;
            float ty = slab ? size.z / 4f : size.y / 4f;
            Material m = Mats.Tiled(tint, tex, Mathf.Max(1f, Mathf.Round(tx)), Mathf.Max(1f, Mathf.Round(ty)), 0.1f);
            return Box(name, parent, center, size, m, collider);
        }

        public static GameObject MeshObj(string name, Transform parent, Mesh mesh, Material m, Vector3 pos, Quaternion rot, Vector3 scale)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos; go.transform.rotation = rot; go.transform.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = m;
            return go;
        }

        /// <summary>Flat round slab with an accurate mesh collider (stepping stones, portal plinth).</summary>
        public static GameObject Disc(string name, Transform parent, Vector3 center, float radius, float thickness, Material m)
        {
            GameObject go = Prim(PrimitiveType.Cylinder, name, parent, center, new Vector3(radius * 2f, thickness * 0.5f, radius * 2f), m, false);
            MeshCollider mc = go.AddComponent<MeshCollider>();
            mc.sharedMesh = go.GetComponent<MeshFilter>().sharedMesh;
            return go;
        }

        public static Light PointLight(Transform parent, Vector3 pos, Color c, float range, float intensity)
        {
            GameObject g = new GameObject("Light");
            g.transform.SetParent(parent, false);
            g.transform.position = pos;
            Light l = g.AddComponent<Light>();
            l.type = LightType.Point; l.color = c; l.range = range; l.intensity = intensity; l.shadows = LightShadows.None;
            return l;
        }

        public static GameObject KillZone(Transform parent, Vector3 center, Vector3 size, Hazard.Kind kind, Color fx)
        {
            GameObject g = new GameObject("KillZone");
            g.transform.SetParent(parent, false);
            g.transform.position = center;
            BoxCollider bc = g.AddComponent<BoxCollider>();
            bc.isTrigger = true; bc.size = size;
            Hazard h = g.AddComponent<Hazard>();
            h.kind = kind; h.fxColor = fx;
            return g;
        }

        public static void BorderWalls(Transform parent, float sx, float sz)
        {
            float h = 200f, t = 4f;
            Box("WallW", parent, new Vector3(-t / 2f, h / 2f, sz / 2f), new Vector3(t, h, sz + 2f * t), null).GetComponent<Renderer>().enabled = false;
            Box("WallE", parent, new Vector3(sx + t / 2f, h / 2f, sz / 2f), new Vector3(t, h, sz + 2f * t), null).GetComponent<Renderer>().enabled = false;
            Box("WallS", parent, new Vector3(sx / 2f, h / 2f, -t / 2f), new Vector3(sx + 2f * t, h, t), null).GetComponent<Renderer>().enabled = false;
            Box("WallN", parent, new Vector3(sx / 2f, h / 2f, sz + t / 2f), new Vector3(sx + 2f * t, h, t), null).GetComponent<Renderer>().enabled = false;
        }

        public static void Batch(Transform root)
        {
            if (root != null && root.GetComponent<RuntimeBatcher>() == null) root.gameObject.AddComponent<RuntimeBatcher>();
        }

        // ------------------------------------------------------------ nature
        public static void Tree(Transform parent, Vector3 pos, float s, bool pine, System.Random r)
        {
            Transform root = new GameObject(pine ? "Pine" : "Tree").transform;
            root.SetParent(parent, false);
            root.position = pos;
            root.rotation = Quaternion.Euler(0, (float)r.NextDouble() * 360f, 0);
            float th = (pine ? 2.6f : 2.2f) * s;
            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk";
            trunk.transform.SetParent(root, false);
            trunk.transform.localPosition = new Vector3(0, th * 0.5f, 0);
            trunk.transform.localScale = new Vector3(0.4f * s, th * 0.5f, 0.4f * s);
            trunk.GetComponent<Renderer>().sharedMaterial = Mats.Lit(new Color(0.38f, 0.26f, 0.16f), 0.08f);
            Material leaf = Mats.Lit(Greens[r.Next(Greens.Length)], 0.05f);
            if (pine)
            {
                Material dark = Mats.Lit(new Color(0.12f, 0.36f, 0.2f), 0.05f);
                Material m2 = (r.Next(2) == 0) ? leaf : dark;
                MeshObj("C1", root, MeshUtil.Cone(8, 1.7f, 2.2f), m2, pos + Vector3.up * th * 0.55f, Quaternion.identity, Vector3.one * s);
                MeshObj("C2", root, MeshUtil.Cone(8, 1.35f, 2f), m2, pos + Vector3.up * (th * 0.55f + 1.1f * s), Quaternion.identity, Vector3.one * s);
                MeshObj("C3", root, MeshUtil.Cone(8, 0.95f, 1.8f), m2, pos + Vector3.up * (th * 0.55f + 2.2f * s), Quaternion.identity, Vector3.one * s);
            }
            else
            {
                Prim(PrimitiveType.Sphere, "L1", root, pos + new Vector3(0, th + 0.6f * s, 0), Vector3.one * 2.8f * s, leaf, false);
                Prim(PrimitiveType.Sphere, "L2", root, pos + new Vector3(0.7f * s, th + 1.5f * s, 0.2f * s), Vector3.one * 2f * s, leaf, false);
                Prim(PrimitiveType.Sphere, "L3", root, pos + new Vector3(-0.8f * s, th + 1.1f * s, -0.4f * s), Vector3.one * 1.9f * s, leaf, false);
            }
        }

        public static void Palm(Transform parent, Vector3 pos, float s, System.Random r)
        {
            Transform root = new GameObject("Palm").transform;
            root.SetParent(parent, false);
            root.position = pos;
            float h = 6f * s;
            Material bark = Mats.Lit(new Color(0.55f, 0.4f, 0.25f), 0.1f);
            float lean = ((float)r.NextDouble() - 0.5f) * 10f;
            GameObject trunk = Prim(PrimitiveType.Cylinder, "Trunk", root, pos + new Vector3(0, h * 0.5f, 0), new Vector3(0.35f * s, h * 0.5f, 0.35f * s), bark, true);
            trunk.transform.rotation = Quaternion.Euler(lean, 0, lean * 0.5f);
            Material leaf = Mats.Lit(new Color(0.25f, 0.5f, 0.2f), 0.1f);
            Vector3 top = pos + new Vector3(0, h, 0);
            for (int i = 0; i < 7; i++)
            {
                float a = i * 360f / 7f;
                GameObject f = Prim(PrimitiveType.Cube, "Frond", root, top, new Vector3(0.5f * s, 0.05f, 3.2f * s), leaf, false);
                f.transform.rotation = Quaternion.Euler(18f, a, 0) * Quaternion.Euler(0, 0, 0);
                f.transform.position = top + f.transform.forward * 1.5f * s - Vector3.up * 0.3f * s;
            }
        }

        public static void Rock(Transform parent, Vector3 pos, float s, System.Random r, Material m)
        {
            GameObject g = Prim(PrimitiveType.Sphere, "Rock", parent, pos + Vector3.up * 0.25f * s,
                new Vector3(1.6f * s * (0.8f + (float)r.NextDouble() * 0.5f), 1.0f * s, 1.3f * s * (0.8f + (float)r.NextDouble() * 0.5f)), m, true);
            g.transform.rotation = Quaternion.Euler(((float)r.NextDouble() - 0.5f) * 20f, (float)r.NextDouble() * 360f, ((float)r.NextDouble() - 0.5f) * 20f);
        }

        public static GameObject Thorns(Transform parent, Vector3 center, float radius, System.Random r)
        {
            GameObject root = new GameObject("Thorns");
            root.transform.SetParent(parent, false);
            root.transform.position = center;
            Material thorn = Mats.Lit(new Color(0.32f, 0.12f, 0.22f), 0.2f);
            Material leaf = Mats.Lit(new Color(0.15f, 0.32f, 0.16f), 0.1f);
            Material tip = Mats.Emissive(new Color(0.9f, 0.15f, 0.2f), 0.8f);
            int n = Mathf.RoundToInt(radius * radius * 3.2f) + 4;
            for (int i = 0; i < n; i++)
            {
                float a = (float)r.NextDouble() * Mathf.PI * 2f, d = Mathf.Sqrt((float)r.NextDouble()) * radius;
                Vector3 p = center + new Vector3(Mathf.Cos(a) * d, 0, Mathf.Sin(a) * d);
                float hgt = 0.9f + r.Next(4) * 0.25f;
                Quaternion q = Quaternion.Euler(((float)r.NextDouble() - 0.5f) * 40f, (float)r.NextDouble() * 360f, ((float)r.NextDouble() - 0.5f) * 40f);
                MeshObj("Thorn", root.transform, MeshUtil.Cone(5, 0.14f, hgt), thorn, p - Vector3.up * 0.05f, q, Vector3.one);
                if (i % 3 == 0) MeshObj("Tip", root.transform, MeshUtil.Cone(4, 0.05f, 0.16f), tip, p + q * Vector3.up * hgt * 0.97f, q, Vector3.one);
            }
            Prim(PrimitiveType.Sphere, "Bush", root.transform, center + Vector3.up * 0.2f, new Vector3(radius * 1.7f, 0.5f, radius * 1.7f), leaf, false);
            SphereCollider sc = root.AddComponent<SphereCollider>();
            sc.isTrigger = true; sc.center = new Vector3(0, 0.6f, 0); sc.radius = radius + 0.35f;
            Hazard h = root.AddComponent<Hazard>();
            h.kind = Hazard.Kind.Damage;
            return root;
        }

        public static void Torch(Transform parent, Vector3 pos)
        {
            Transform root = new GameObject("Torch").transform;
            root.SetParent(parent, false);
            root.position = pos;
            Prim(PrimitiveType.Cylinder, "Pole", root, pos + Vector3.up * 0.7f, new Vector3(0.14f, 0.7f, 0.14f), Mats.Lit(new Color(0.3f, 0.2f, 0.12f), 0.1f), false);
            Prim(PrimitiveType.Cylinder, "Bowl", root, pos + Vector3.up * 1.45f, new Vector3(0.34f, 0.1f, 0.34f), Mats.Lit(new Color(0.25f, 0.25f, 0.28f), 0.7f, 0.7f), false);
            Light l = PointLight(root, pos + Vector3.up * 1.9f, new Color(1f, 0.6f, 0.25f), 11f, 1.6f);
            l.gameObject.AddComponent<Flicker>();
            FX.Flame(root, new Vector3(0, 1.55f, 0), 1f);
        }

        public static void Pillar(Transform parent, Vector3 basePos, float h, float r, Texture tex, bool broken)
        {
            Material m = Mats.Tiled(new Color(0.85f, 0.78f, 0.65f), tex, 1f, Mathf.Max(1f, h / 3f), 0.1f);
            float hh = broken ? h * 0.55f : h;
            Prim(PrimitiveType.Cylinder, "Pillar", parent, basePos + Vector3.up * hh * 0.5f, new Vector3(r * 2f, hh * 0.5f, r * 2f), m, true);
            Box("PillarBase", parent, basePos + Vector3.up * 0.25f, new Vector3(r * 2.7f, 0.5f, r * 2.7f), m, true);
            if (!broken) Box("PillarCap", parent, basePos + Vector3.up * (h + 0.25f), new Vector3(r * 2.7f, 0.5f, r * 2.7f), m, true);
            else
            {
                GameObject rub = Box("Rubble", parent, basePos + new Vector3(r * 2f, 0.3f, r), new Vector3(1.1f, 0.6f, 0.8f), m, true);
                rub.transform.rotation = Quaternion.Euler(8, 30, 10);
            }
        }

        public static void Sign(Transform parent, Vector3 pos, float yaw, string text)
        {
            Transform root = new GameObject("Sign").transform;
            root.SetParent(parent, false);
            root.position = pos;
            root.rotation = Quaternion.Euler(0, yaw, 0);
            Material wood = Mats.Lit(new Color(0.5f, 0.35f, 0.2f), 0.1f);
            GameObject post = Prim(PrimitiveType.Cube, "Post", root, pos + Vector3.up * 0.9f, new Vector3(0.14f, 1.8f, 0.14f), wood, true);
            GameObject board = Prim(PrimitiveType.Cube, "Board", root, pos + Vector3.up * 1.8f + root.forward * -0.01f, new Vector3(2.6f, 1.2f, 0.1f), Mats.Lit(new Color(0.72f, 0.55f, 0.34f), 0.1f), false);
            board.transform.rotation = root.rotation;
            GameObject t = new GameObject("Text");
            t.transform.SetParent(root, false);
            t.transform.position = board.transform.position + root.forward * 0.07f;
            t.transform.rotation = root.rotation;
            TextMesh tm = t.AddComponent<TextMesh>();
            tm.font = UIF.Font;
            tm.text = text; tm.fontSize = 64; tm.characterSize = 0.045f;
            tm.anchor = TextAnchor.MiddleCenter; tm.alignment = TextAlignment.Center;
            tm.color = new Color(0.12f, 0.07f, 0.03f);
            t.GetComponent<MeshRenderer>().sharedMaterial = UIF.Font.material;
        }

        public static void CrystalCluster(Transform parent, Vector3 pos, Color c, float s, System.Random r, bool light)
        {
            Transform root = new GameObject("Cluster").transform;
            root.SetParent(parent, false);
            root.position = pos;
            Material m = Mats.Emissive(c, 1.5f, 0.8f);
            int n = 3 + r.Next(3);
            for (int i = 0; i < n; i++)
            {
                float a = (float)r.NextDouble() * Mathf.PI * 2f;
                Quaternion q = Quaternion.Euler(((float)r.NextDouble() - 0.5f) * 50f, (float)r.NextDouble() * 360f, ((float)r.NextDouble() - 0.5f) * 50f);
                float sc = s * (0.5f + (float)r.NextDouble());
                MeshObj("Cr", root, MeshUtil.Crystal(6, 0.22f, 0.5f, 0.35f), m, pos + new Vector3(Mathf.Cos(a) * 0.4f * s, 0.5f * sc, Mathf.Sin(a) * 0.4f * s), q, Vector3.one * sc);
            }
            if (light) PointLight(root, pos + Vector3.up * 1.2f * s, c, 12f * s, 1.3f);
        }

        public static void Flower(Transform parent, Vector3 pos, Color c)
        {
            Prim(PrimitiveType.Cylinder, "Stem", parent, pos + Vector3.up * 0.18f, new Vector3(0.03f, 0.18f, 0.03f), Mats.Lit(new Color(0.2f, 0.5f, 0.2f), 0.1f), false);
            Prim(PrimitiveType.Sphere, "Bloom", parent, pos + Vector3.up * 0.4f, new Vector3(0.2f, 0.12f, 0.2f), Mats.Lit(c, 0.2f), false);
        }

        public static void Clouds(Transform parent, System.Random r, int count, float y, float extent)
        {
            Material m = Mats.Lit(new Color(1f, 1f, 1f), 0.05f);
            for (int i = 0; i < count; i++)
            {
                GameObject c = new GameObject("Cloud");
                c.transform.SetParent(parent, false);
                c.transform.position = new Vector3((float)r.NextDouble() * extent * 2f - extent * 0.5f, y + (float)r.NextDouble() * 20f, (float)r.NextDouble() * extent * 2f - extent * 0.5f);
                int n = 4 + r.Next(3);
                for (int k = 0; k < n; k++)
                {
                    GameObject p = Prim(PrimitiveType.Sphere, "Puff", c.transform, c.transform.position + new Vector3(k * 7f - n * 3f, (float)r.NextDouble() * 3f, (float)r.NextDouble() * 6f),
                        new Vector3(12f + (float)r.NextDouble() * 8f, 5f + (float)r.NextDouble() * 3f, 9f + (float)r.NextDouble() * 5f), m, false);
                    p.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }
                Drifter d = c.AddComponent<Drifter>();
                d.velocity = new Vector3(1.5f + (float)r.NextDouble() * 1.5f, 0, 0.3f);
                d.range = extent * 1.5f;
            }
        }

        // ------------------------------------------------------------ lighting
        public static Light Sun(Transform parent, Color c, float intensity, Vector3 euler, bool shadows = true)
        {
            GameObject g = new GameObject("Sun");
            g.transform.SetParent(parent, false);
            g.transform.rotation = Quaternion.Euler(euler);
            Light l = g.AddComponent<Light>();
            l.type = LightType.Directional; l.color = c; l.intensity = intensity;
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            RenderSettings.sun = l;
            return l;
        }

        public static void ProceduralSky(Color tint, Color ground, float exposure, float atmosphere, float sunSize)
        {
            Shader s = Shader.Find("Skybox/Procedural");
            if (s == null) return;
            Material m = new Material(s);
            m.hideFlags = HideFlags.DontUnloadUnusedAsset;
            m.SetColor("_SkyTint", tint);
            m.SetColor("_GroundColor", ground);
            m.SetFloat("_Exposure", exposure);
            m.SetFloat("_AtmosphereThickness", atmosphere);
            m.SetFloat("_SunSize", sunSize);
            RenderSettings.skybox = m;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;
            DynamicGI.UpdateEnvironment();
        }

        public static void Fog(Color c, float density)
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = c;
            RenderSettings.fogDensity = density;
        }
    }
}
