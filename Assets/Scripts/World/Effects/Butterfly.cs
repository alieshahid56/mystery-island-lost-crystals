using UnityEngine;

namespace MysteryIsland
{
    public class Butterfly : MonoBehaviour
    {
        Vector3 center; float radius, speed, phase, height;
        Transform wingL, wingR;
        public static void Create(Transform parent, Vector3 pos, Color c)
        {
            GameObject go = new GameObject("Butterfly");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            Material m = Mats.Lit(c, 0.2f);
            for (int i = 0; i < 2; i++)
            {
                GameObject w = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.DestroyImmediate(w.GetComponent<Collider>());
                GameObject piv = new GameObject(i == 0 ? "WL" : "WR");
                piv.transform.SetParent(go.transform, false);
                w.transform.SetParent(piv.transform, false);
                w.transform.localPosition = new Vector3(i == 0 ? -0.1f : 0.1f, 0, 0);
                w.transform.localScale = new Vector3(0.2f, 0.01f, 0.15f);
                w.GetComponent<Renderer>().sharedMaterial = m;
            }
            go.AddComponent<Butterfly>();
        }
        void Start()
        {
            center = transform.position; radius = Random.Range(2f, 6f); speed = Random.Range(0.4f, 0.9f);
            phase = Random.value * 10f; height = Random.Range(0.6f, 1.6f);
            wingL = transform.Find("WL"); wingR = transform.Find("WR");
        }
        void Update()
        {
            float t = Time.time * speed + phase;
            Vector3 p = center + new Vector3(Mathf.Cos(t) * radius, height + Mathf.Sin(t * 2.3f) * 0.4f, Mathf.Sin(t * 1.3f) * radius);
            Vector3 d = p - transform.position;
            if (d.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(new Vector3(d.x, 0, d.z) + Vector3.forward * 0.001f);
            transform.position = p;
            float f = Mathf.Sin(Time.time * 22f + phase) * 55f;
            if (wingL != null) wingL.localRotation = Quaternion.Euler(0, 0, f);
            if (wingR != null) wingR.localRotation = Quaternion.Euler(0, 0, -f);
        }
    }
}
