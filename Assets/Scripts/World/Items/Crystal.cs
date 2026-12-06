using UnityEngine;

namespace MysteryIsland
{
    public class Crystal : MonoBehaviour
    {
        [SerializeField] Color color = new Color(0.3f, 0.9f, 1f);
        [SerializeField] Transform visual;
        float t; bool taken;

        public static Crystal Create(Transform parent, Vector3 pos, Color color, float scale = 1f)
        {
            GameObject root = new GameObject("Crystal");
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            SphereCollider sc = root.AddComponent<SphereCollider>();
            sc.isTrigger = true; sc.radius = 1.2f;
            GameObject v = new GameObject("Visual");
            v.transform.SetParent(root.transform, false);
            v.transform.localScale = Vector3.one * scale;
            v.AddComponent<MeshFilter>().sharedMesh = MeshUtil.Crystal(6, 0.26f, 0.32f, 0.34f);
            MeshRenderer mr = v.AddComponent<MeshRenderer>();
            mr.sharedMaterial = Mats.Emissive(color, 1.8f, 0.8f);
            GameObject small = new GameObject("Shard");
            small.transform.SetParent(v.transform, false);
            small.transform.localPosition = new Vector3(0.42f, -0.2f, 0.1f);
            small.transform.localRotation = Quaternion.Euler(0, 0, -25f);
            small.AddComponent<MeshFilter>().sharedMesh = MeshUtil.Crystal(5, 0.1f, 0.12f, 0.14f);
            small.AddComponent<MeshRenderer>().sharedMaterial = mr.sharedMaterial;
            Light l = root.AddComponent<Light>();
            l.type = LightType.Point; l.color = color; l.range = 6f; l.intensity = 1.3f; l.shadows = LightShadows.None;
            FX.Sparkles(root.transform, Vector3.zero, color, 0.7f);
            Crystal c = root.AddComponent<Crystal>();
            c.color = color; c.visual = v.transform;
            return c;
        }

        void Start() { t = Random.value * 6f; }

        void Update()
        {
            t += Time.deltaTime;
            if (visual == null) return;
            visual.localPosition = Vector3.up * (Mathf.Sin(t * 2f) * 0.18f);
            visual.Rotate(0f, 85f * Time.deltaTime, 0f, Space.Self);
        }

        void OnTriggerEnter(Collider o)
        {
            if (taken || o.GetComponentInParent<PlayerController>() == null) return;
            taken = true;
            FX.Burst(transform.position, color, 32, 5f, 0.3f, 0.9f, 0.4f);
            if (GameManager.Instance != null) GameManager.Instance.AddCrystal();
            Destroy(gameObject);
        }
    }
}
