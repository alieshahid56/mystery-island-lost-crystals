using UnityEngine;

namespace MysteryIsland
{
    public class KeyItem : MonoBehaviour
    {
        public string keyId = "red";
        [SerializeField] Color color = Color.yellow;
        [SerializeField] Transform visual;
        float t;

        public static KeyItem Create(Transform parent, Vector3 pos, string id, Color color)
        {
            GameObject root = new GameObject("Key_" + id);
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            SphereCollider sc = root.AddComponent<SphereCollider>();
            sc.isTrigger = true; sc.radius = 1.3f;
            GameObject v = new GameObject("Visual");
            v.transform.SetParent(root.transform, false);
            Material m = Mats.Emissive(color, 1.6f, 0.8f);
            Part(v.transform, PrimitiveType.Cylinder, new Vector3(0, 0.35f, 0), new Vector3(0.36f, 0.04f, 0.36f), Quaternion.Euler(90, 0, 0), m);
            Part(v.transform, PrimitiveType.Cylinder, new Vector3(0, 0.35f, 0), new Vector3(0.16f, 0.06f, 0.16f), Quaternion.Euler(90, 0, 0), Mats.Lit(new Color(0.1f, 0.1f, 0.12f), 0.3f));
            Part(v.transform, PrimitiveType.Cube, new Vector3(0, -0.05f, 0), new Vector3(0.09f, 0.7f, 0.07f), Quaternion.identity, m);
            Part(v.transform, PrimitiveType.Cube, new Vector3(0.08f, -0.3f, 0), new Vector3(0.18f, 0.08f, 0.07f), Quaternion.identity, m);
            Part(v.transform, PrimitiveType.Cube, new Vector3(0.08f, -0.14f, 0), new Vector3(0.18f, 0.08f, 0.07f), Quaternion.identity, m);
            v.transform.localScale = Vector3.one * 1.3f;
            Light l = root.AddComponent<Light>();
            l.type = LightType.Point; l.color = color; l.range = 7f; l.intensity = 1.5f; l.shadows = LightShadows.None;
            FX.Sparkles(root.transform, Vector3.zero, color, 0.6f);
            KeyItem k = root.AddComponent<KeyItem>();
            k.keyId = id; k.color = color; k.visual = v.transform;
            return k;
        }

        static void Part(Transform p, PrimitiveType t, Vector3 lp, Vector3 ls, Quaternion rot, Material m)
        {
            GameObject g = GameObject.CreatePrimitive(t);
            Object.DestroyImmediate(g.GetComponent<Collider>());
            g.transform.SetParent(p, false);
            g.transform.localPosition = lp; g.transform.localScale = ls; g.transform.localRotation = rot;
            g.GetComponent<Renderer>().sharedMaterial = m;
        }

        void Update()
        {
            t += Time.deltaTime;
            visual.localPosition = Vector3.up * (Mathf.Sin(t * 2f) * 0.15f);
            visual.Rotate(0f, 100f * Time.deltaTime, 0f, Space.Self);
        }

        void OnTriggerEnter(Collider o)
        {
            if (o.GetComponentInParent<PlayerController>() == null) return;
            GameManager gm = GameManager.Instance;
            if (gm == null || gm.HasKey(keyId)) return;
            gm.AddKey(keyId);
            AudioManager.Play("key");
            FX.Burst(transform.position, color, 30, 5f, 0.3f, 1f, 0.3f);
            UIManager.Say("You found the " + (keyId == "gold" ? "Golden" : "Red") + " Key!", 3.5f);
            Destroy(gameObject);
        }
    }
}
