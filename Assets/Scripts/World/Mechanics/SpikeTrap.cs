using System.Collections;
using UnityEngine;

namespace MysteryIsland
{
    public class SpikeTrap : MonoBehaviour
    {
        public float cycle = 3f, warn = 0.8f, up = 1.1f, offset = 0f;
        [SerializeField] Transform[] spikes;
        [SerializeField] Hazard hz;
        [SerializeField] Renderer baseR;
        [SerializeField] Material off, warnMat;

        public static SpikeTrap Create(Transform parent, Vector3 pos, Vector2 size, float offset)
        {
            GameObject root = new GameObject("SpikeTile");
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(b.GetComponent<Collider>());
            b.transform.SetParent(root.transform, false);
            b.transform.localPosition = new Vector3(0, 0.05f, 0);
            b.transform.localScale = new Vector3(size.x, 0.1f, size.y);
            SpikeTrap t = root.AddComponent<SpikeTrap>();
            t.off = Mats.Lit(new Color(0.35f, 0.3f, 0.28f), 0.2f);
            t.warnMat = Mats.Emissive(new Color(1f, 0.45f, 0.1f), 1.6f);
            b.GetComponent<Renderer>().sharedMaterial = t.off;
            t.baseR = b.GetComponent<Renderer>();
            t.offset = offset;
            Material metal = Mats.Lit(new Color(0.75f, 0.76f, 0.8f), 0.8f, 0.7f);
            int cx = Mathf.Max(2, Mathf.RoundToInt(size.x / 1.0f)), cz = Mathf.Max(2, Mathf.RoundToInt(size.y / 1.0f));
            System.Collections.Generic.List<Transform> list = new System.Collections.Generic.List<Transform>();
            for (int x = 0; x < cx; x++)
                for (int z = 0; z < cz; z++)
                {
                    GameObject s = new GameObject("Spike");
                    s.transform.SetParent(root.transform, false);
                    s.transform.localPosition = new Vector3((x + 0.5f) / cx * size.x - size.x / 2f, 0.1f, (z + 0.5f) / cz * size.y - size.y / 2f);
                    s.AddComponent<MeshFilter>().sharedMesh = MeshUtil.Cone(4, 0.2f, 1f);
                    s.AddComponent<MeshRenderer>().sharedMaterial = metal;
                    s.transform.localScale = new Vector3(1, 0.05f, 1);
                    list.Add(s.transform);
                }
            t.spikes = list.ToArray();
            BoxCollider bc = root.AddComponent<BoxCollider>();
            bc.isTrigger = true; bc.center = new Vector3(0, 0.6f, 0); bc.size = new Vector3(size.x, 1.2f, size.y);
            t.hz = root.AddComponent<Hazard>();
            t.hz.kind = Hazard.Kind.Damage; t.hz.active = false;
            return t;
        }

        void Update()
        {
            float t = Mathf.Repeat(Time.time + offset, cycle);
            bool warning = t < warn;
            bool isUp = t >= warn && t < warn + up;
            float h = isUp ? 1f : (t >= warn + up && t < warn + up + 0.2f ? 1f - (t - warn - up) / 0.2f : 0.05f);
            if (t >= warn && t < warn + 0.12f) h = Mathf.Lerp(0.05f, 1f, (t - warn) / 0.12f);
            for (int i = 0; i < spikes.Length; i++) spikes[i].localScale = new Vector3(1, Mathf.Max(0.05f, h), 1);
            hz.active = h > 0.5f;
            baseR.sharedMaterial = warning ? warnMat : off;
        }
    }
}
