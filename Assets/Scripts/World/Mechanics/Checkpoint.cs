using System.Collections;
using UnityEngine;

namespace MysteryIsland
{
    public class Checkpoint : MonoBehaviour
    {
        bool active;
        [SerializeField] Renderer cloth;
        [SerializeField] Transform clothT;
        [SerializeField] float yaw;
        [SerializeField] string id;

        public static Checkpoint Create(Transform parent, Vector3 pos, float yaw, string id)
        {
            GameObject root = new GameObject("Checkpoint_" + id);
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            BoxCollider bc = root.AddComponent<BoxCollider>();
            bc.isTrigger = true; bc.center = new Vector3(0, 1.5f, 0); bc.size = new Vector3(5f, 3f, 5f);
            Mk(root.transform, PrimitiveType.Cylinder, new Vector3(0, 1.4f, 0), new Vector3(0.12f, 1.4f, 0.12f), Mats.Lit(new Color(0.75f, 0.75f, 0.8f), 0.7f, 0.6f));
            Mk(root.transform, PrimitiveType.Sphere, new Vector3(0, 2.85f, 0), Vector3.one * 0.25f, Mats.Lit(new Color(1f, 0.85f, 0.3f), 0.8f, 0.8f));
            Mk(root.transform, PrimitiveType.Cylinder, new Vector3(0, 0.08f, 0), new Vector3(1.2f, 0.08f, 1.2f), Mats.Lit(new Color(0.5f, 0.5f, 0.55f), 0.2f));
            GameObject c = Mk(root.transform, PrimitiveType.Cube, new Vector3(0.6f, 2.4f, 0), new Vector3(1.1f, 0.7f, 0.05f), Mats.Emissive(new Color(0.9f, 0.3f, 0.2f), 0.8f));
            Checkpoint cp = root.AddComponent<Checkpoint>();
            cp.cloth = c.GetComponent<Renderer>(); cp.clothT = c.transform; cp.yaw = yaw; cp.id = id;
            return cp;
        }

        static GameObject Mk(Transform p, PrimitiveType t, Vector3 lp, Vector3 ls, Material m)
        {
            GameObject g = GameObject.CreatePrimitive(t);
            Object.DestroyImmediate(g.GetComponent<Collider>());
            g.transform.SetParent(p, false);
            g.transform.localPosition = lp; g.transform.localScale = ls;
            g.GetComponent<Renderer>().sharedMaterial = m;
            return g;
        }

        void Update()
        {
            if (clothT != null) clothT.localRotation = Quaternion.Euler(0, Mathf.Sin(Time.time * 3f) * 8f, 0);
        }

        void OnTriggerEnter(Collider o)
        {
            if (o.GetComponentInParent<PlayerController>() == null) return;
            GameManager gm = GameManager.Instance;
            if (gm == null) return;
            gm.SetCheckpoint(transform.position + Vector3.up * 0.2f, yaw);
            if (active) return;
            active = true;
            gm.SetFlag("cp:" + id);
            cloth.sharedMaterial = Mats.Emissive(new Color(0.3f, 1f, 0.45f), 1.6f);
            AudioManager.Play("checkpoint");
            FX.Burst(transform.position + Vector3.up * 2.4f, new Color(0.4f, 1f, 0.5f), 30, 4f, 0.3f, 1f, 0.2f);
            UIManager.Say("Checkpoint reached! Hearts restored.", 2.5f);
        }
    }
}
