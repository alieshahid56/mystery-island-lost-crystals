using UnityEngine;

namespace MysteryIsland
{
    public class HumanoidStyle
    {
        public Color skin = new Color(0.96f, 0.78f, 0.62f);
        public Color shirt = new Color(0.2f, 0.6f, 0.4f);
        public Color pants = new Color(0.45f, 0.32f, 0.2f);
        public Color hair = new Color(0.25f, 0.15f, 0.08f);
        public Color shoes = new Color(0.25f, 0.15f, 0.1f);
        public Color accent = new Color(0.85f, 0.7f, 0.4f);
        public int hat;            // 0 none, 1 explorer hat, 2 miner helmet, 3 pointed hat, 4 crown
        public bool backpack, beard, robe, glowEyes;
        public Color staffGem = new Color(0, 0, 0, 0);
        public float scale = 1f;
    }

    public class HumanoidRig
    {
        public Transform root, torso, head, armL, armR, legL, legR;

        static Transform Find(Transform t, string n)
        {
            foreach (Transform c in t.GetComponentsInChildren<Transform>(true)) if (c.name == n) return c;
            return null;
        }

        /// <summary>Re-attach to an already built (e.g. saved in the scene) humanoid by bone name.</summary>
        public static HumanoidRig FromRoot(Transform root)
        {
            HumanoidRig r = new HumanoidRig();
            r.root = root;
            r.torso = Find(root, "Torso"); r.head = Find(root, "Head");
            r.armL = Find(root, "ArmL"); r.armR = Find(root, "ArmR");
            r.legL = Find(root, "LegL"); r.legR = Find(root, "LegR");
            return r;
        }
    }

    /// <summary>Builds a friendly low-poly humanoid from primitives. Used for the hero and the NPCs
    /// (and as the fallback when no Mixamo character prefab is installed).</summary>
    public static class HumanoidBuilder
    {
        static GameObject P(PrimitiveType t, string n, Transform parent, Vector3 lp, Vector3 ls, Material m)
        {
            GameObject go = GameObject.CreatePrimitive(t);
            go.name = n;
            Collider c = go.GetComponent<Collider>();
            if (c != null) Object.DestroyImmediate(c);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = lp;
            go.transform.localScale = ls;
            go.GetComponent<Renderer>().sharedMaterial = m;
            return go;
        }

        static Transform Pivot(string n, Transform parent, Vector3 lp)
        {
            GameObject g = new GameObject(n);
            g.transform.SetParent(parent, false);
            g.transform.localPosition = lp;
            return g.transform;
        }

        public static HumanoidRig Build(Transform parent, HumanoidStyle s)
        {
            HumanoidRig r = new HumanoidRig();
            r.root = Pivot("Humanoid", parent, Vector3.zero);
            r.root.localScale = Vector3.one * s.scale;
            Material skin = Mats.Lit(s.skin, 0.25f);
            Material shirt = Mats.Lit(s.shirt, 0.2f);
            Material pants = Mats.Lit(s.pants, 0.1f);
            Material hair = Mats.Lit(s.hair, 0.15f);
            Material shoes = Mats.Lit(s.shoes, 0.2f);
            Material accent = Mats.Lit(s.accent, 0.3f);
            Material dark = Mats.Lit(new Color(0.05f, 0.05f, 0.07f), 0.6f);

            r.legL = Pivot("LegL", r.root, new Vector3(-0.13f, 0.88f, 0f));
            r.legR = Pivot("LegR", r.root, new Vector3(0.13f, 0.88f, 0f));
            Transform[] legs = { r.legL, r.legR };
            foreach (Transform l in legs)
            {
                P(PrimitiveType.Capsule, "Leg", l, new Vector3(0, -0.42f, 0), new Vector3(0.2f, 0.42f, 0.2f), pants);
                P(PrimitiveType.Cube, "Shoe", l, new Vector3(0, -0.85f, 0.05f), new Vector3(0.21f, 0.12f, 0.32f), shoes);
            }
            if (s.robe) P(PrimitiveType.Cylinder, "Robe", r.root, new Vector3(0, 0.5f, 0), new Vector3(0.5f, 0.5f, 0.4f), shirt);

            r.torso = Pivot("Torso", r.root, new Vector3(0, 1.2f, 0));
            P(PrimitiveType.Capsule, "Body", r.torso, Vector3.zero, new Vector3(0.44f, 0.31f, 0.28f), shirt);
            P(PrimitiveType.Cube, "Belt", r.torso, new Vector3(0, -0.22f, 0), new Vector3(0.43f, 0.07f, 0.29f), accent);
            if (s.backpack)
            {
                P(PrimitiveType.Cube, "Backpack", r.torso, new Vector3(0, 0.02f, -0.22f), new Vector3(0.34f, 0.42f, 0.16f), accent);
                P(PrimitiveType.Cube, "BackpackFlap", r.torso, new Vector3(0, 0.15f, -0.31f), new Vector3(0.3f, 0.12f, 0.04f), shoes);
            }

            r.armL = Pivot("ArmL", r.torso, new Vector3(-0.3f, 0.22f, 0f));
            r.armR = Pivot("ArmR", r.torso, new Vector3(0.3f, 0.22f, 0f));
            Transform[] arms = { r.armL, r.armR };
            foreach (Transform a in arms)
            {
                P(PrimitiveType.Capsule, "Arm", a, new Vector3(0, -0.3f, 0), new Vector3(0.14f, 0.3f, 0.14f), shirt);
                P(PrimitiveType.Sphere, "Hand", a, new Vector3(0, -0.62f, 0), Vector3.one * 0.15f, skin);
            }

            r.head = Pivot("Head", r.root, new Vector3(0, 1.68f, 0));
            P(PrimitiveType.Sphere, "Skull", r.head, Vector3.zero, new Vector3(0.36f, 0.4f, 0.37f), skin);
            P(PrimitiveType.Sphere, "Nose", r.head, new Vector3(0, -0.02f, 0.18f), Vector3.one * 0.06f, skin);
            Material eye = s.glowEyes ? Mats.Emissive(new Color(0.4f, 1f, 0.9f), 2.5f) : dark;
            P(PrimitiveType.Sphere, "EyeL", r.head, new Vector3(-0.075f, 0.03f, 0.155f), new Vector3(0.055f, 0.07f, 0.04f), eye);
            P(PrimitiveType.Sphere, "EyeR", r.head, new Vector3(0.075f, 0.03f, 0.155f), new Vector3(0.055f, 0.07f, 0.04f), eye);
            if (s.hat != 3 && s.hat != 4)
                P(PrimitiveType.Sphere, "Hair", r.head, new Vector3(0, 0.08f, -0.03f), new Vector3(0.385f, 0.3f, 0.39f), hair);
            if (s.beard)
                P(PrimitiveType.Sphere, "Beard", r.head, new Vector3(0, -0.2f, 0.07f), new Vector3(0.26f, 0.34f, 0.16f), Mats.Lit(new Color(0.92f, 0.92f, 0.92f), 0.1f));

            if (s.hat == 1)
            {
                P(PrimitiveType.Cylinder, "HatCrown", r.head, new Vector3(0, 0.22f, 0), new Vector3(0.25f, 0.07f, 0.25f), accent);
                P(PrimitiveType.Cylinder, "HatBrim", r.head, new Vector3(0, 0.17f, 0), new Vector3(0.44f, 0.012f, 0.44f), accent);
                P(PrimitiveType.Cylinder, "HatBand", r.head, new Vector3(0, 0.19f, 0), new Vector3(0.262f, 0.02f, 0.262f), shoes);
            }
            else if (s.hat == 2)
            {
                Material yellow = Mats.Lit(new Color(0.95f, 0.75f, 0.15f), 0.4f);
                P(PrimitiveType.Sphere, "Helmet", r.head, new Vector3(0, 0.1f, 0), new Vector3(0.42f, 0.32f, 0.42f), yellow);
                P(PrimitiveType.Sphere, "Lamp", r.head, new Vector3(0, 0.15f, 0.2f), Vector3.one * 0.09f, Mats.Emissive(new Color(1f, 0.95f, 0.7f), 3f));
            }
            else if (s.hat == 3)
            {
                GameObject cone = new GameObject("PointHat");
                cone.transform.SetParent(r.head, false);
                cone.transform.localPosition = new Vector3(0, 0.12f, 0);
                cone.AddComponent<MeshFilter>().sharedMesh = MeshUtil.Cone(10, 0.24f, 0.5f);
                cone.AddComponent<MeshRenderer>().sharedMaterial = shirt;
                P(PrimitiveType.Cylinder, "HatBrim", r.head, new Vector3(0, 0.12f, 0), new Vector3(0.5f, 0.012f, 0.5f), shirt);
            }
            else if (s.hat == 4)
            {
                Material gold = Mats.Lit(new Color(1f, 0.82f, 0.25f), 0.8f, 0.8f);
                P(PrimitiveType.Cylinder, "Crown", r.head, new Vector3(0, 0.2f, 0), new Vector3(0.3f, 0.07f, 0.3f), gold);
                P(PrimitiveType.Sphere, "CrownGem", r.head, new Vector3(0, 0.25f, 0.15f), Vector3.one * 0.07f, Mats.Emissive(new Color(0.3f, 1f, 0.9f), 3f));
                P(PrimitiveType.Sphere, "HairBack", r.head, new Vector3(0, 0.0f, -0.08f), new Vector3(0.39f, 0.42f, 0.36f), hair);
            }

            if (s.staffGem.a > 0f)
            {
                P(PrimitiveType.Cylinder, "Staff", r.armR, new Vector3(0, -0.62f, 0.12f), new Vector3(0.05f, 0.85f, 0.05f), shoes);
                P(PrimitiveType.Sphere, "StaffGem", r.armR, new Vector3(0, 0.25f, 0.12f), Vector3.one * 0.14f, Mats.Emissive(s.staffGem, 3f));
            }
            return r;
        }

        /// <summary>air: 0 grounded, 1 rising, -1 falling. wave: 0..1 raises the right arm.</summary>
        public static void Animate(HumanoidRig r, float phase, float move, int air, float time, float wave, float dt)
        {
            float k = 1f - Mathf.Exp(-14f * dt);
            Quaternion lL, lR, aL, aR;
            float bob = 0f;
            if (air != 0)
            {
                lL = Quaternion.Euler(air > 0 ? -40f : -18f, 0, 0);
                lR = Quaternion.Euler(air > 0 ? 12f : 14f, 0, 0);
                aL = Quaternion.Euler(air > 0 ? -140f : 0f, 0, air > 0 ? -12f : -55f);
                aR = Quaternion.Euler(air > 0 ? -140f : 0f, 0, air > 0 ? 12f : 55f);
            }
            else
            {
                float sw = Mathf.Sin(phase) * 45f * move;
                lL = Quaternion.Euler(sw, 0, 0);
                lR = Quaternion.Euler(-sw, 0, 0);
                float idle = Mathf.Sin(time * 1.8f) * 3f * (1f - move);
                aL = Quaternion.Euler(-sw * 0.9f, 0, -4f + idle);
                aR = Quaternion.Euler(sw * 0.9f, 0, 4f - idle);
                bob = Mathf.Abs(Mathf.Sin(phase)) * 0.05f * move + Mathf.Sin(time * 1.8f) * 0.008f * (1f - move);
            }
            if (wave > 0.01f)
                aR = Quaternion.Slerp(aR, Quaternion.Euler(-150f, 0, 18f + Mathf.Sin(time * 8f) * 14f), wave);
            r.legL.localRotation = Quaternion.Slerp(r.legL.localRotation, lL, k);
            r.legR.localRotation = Quaternion.Slerp(r.legR.localRotation, lR, k);
            r.armL.localRotation = Quaternion.Slerp(r.armL.localRotation, aL, k);
            r.armR.localRotation = Quaternion.Slerp(r.armR.localRotation, aR, k);
            Vector3 tp = r.torso.localPosition; tp.y = 1.2f + bob; r.torso.localPosition = tp;
            Vector3 hp = r.head.localPosition; hp.y = 1.68f + bob; r.head.localPosition = hp;
            r.torso.localRotation = Quaternion.Slerp(r.torso.localRotation, Quaternion.Euler(air == 0 ? move * 8f : 0f, 0, 0), k);
        }
    }
}
