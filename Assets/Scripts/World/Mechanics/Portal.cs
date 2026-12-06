using System.Collections;
using UnityEngine;

namespace MysteryIsland
{
    public class Portal : MonoBehaviour
    {
        [SerializeField] Renderer discRenderer;
        [SerializeField] System.Collections.Generic.List<Renderer> gems = new System.Collections.Generic.List<Renderer>();
        [SerializeField] Material gemOn, gemOff;
        [SerializeField] Light glow;
        [SerializeField] int required = 5;
        Material discMat;
        bool unlocked; int shown = -1; float warnT;

        void Start()
        {
            if (discRenderer != null) discMat = discRenderer.material;
        }

        public static Portal Create(Transform parent, Vector3 pos, float yaw, int required)
        {
            GameObject root = new GameObject("Portal");
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            root.transform.rotation = Quaternion.Euler(0, yaw, 0);
            Material stone = Mats.Lit(new Color(0.5f, 0.5f, 0.55f), 0.2f);
            Material trim = Mats.Lit(new Color(0.35f, 0.35f, 0.42f), 0.2f);
            float cy = 2.8f, R = 2.5f;
            int n = 20;
            for (int i = 0; i < n; i++)
            {
                float ang = i * 360f / n;
                float rad = ang * Mathf.Deg2Rad;
                GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.DestroyImmediate(b.GetComponent<Collider>());
                b.transform.SetParent(root.transform, false);
                b.transform.localPosition = new Vector3(Mathf.Cos(rad) * R, cy + Mathf.Sin(rad) * R, 0);
                b.transform.localRotation = Quaternion.Euler(0, 0, ang + 90f);
                b.transform.localScale = new Vector3(0.75f, 0.62f, 0.9f);
                b.GetComponent<Renderer>().sharedMaterial = (i % 2 == 0) ? stone : trim;
            }
            GameObject baseSlab = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseSlab.transform.SetParent(root.transform, false);
            baseSlab.transform.localPosition = new Vector3(0, 0.2f, 0);
            baseSlab.transform.localScale = new Vector3(7f, 0.4f, 2.4f);
            baseSlab.GetComponent<Renderer>().sharedMaterial = trim;
            for (int s = -1; s <= 1; s += 2)
            {
                GameObject foot = GameObject.CreatePrimitive(PrimitiveType.Cube);
                foot.transform.SetParent(root.transform, false);
                foot.transform.localPosition = new Vector3(s * 2.5f, 0.9f, 0);
                foot.transform.localScale = new Vector3(1.1f, 1.0f, 1.1f);
                foot.GetComponent<Renderer>().sharedMaterial = stone;
            }
            Portal p = root.AddComponent<Portal>();
            p.required = required;
            Material discAsset = Mats.TransparentInstance(new Color(0.4f, 0.45f, 0.55f, 0.5f), ProcTex.Swirl(), 0.5f);
            GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Object.DestroyImmediate(disc.GetComponent<Collider>());
            disc.name = "Disc";
            disc.transform.SetParent(root.transform, false);
            disc.transform.localPosition = new Vector3(0, cy, 0);
            disc.transform.localRotation = Quaternion.Euler(90, 0, 0);
            disc.transform.localScale = new Vector3(4.6f, 0.01f, 4.6f);
            disc.GetComponent<Renderer>().sharedMaterial = discAsset;
            p.discRenderer = disc.GetComponent<Renderer>();
            Rotator rot = disc.AddComponent<Rotator>(); rot.axis = Vector3.up; rot.speed = 60f;
            p.gemOn = Mats.Emissive(new Color(0.3f, 0.95f, 1f), 2.2f, 0.8f);
            p.gemOff = Mats.Lit(new Color(0.22f, 0.24f, 0.3f), 0.3f);
            for (int i = 0; i < required; i++)
            {
                float f = required > 1 ? i / (float)(required - 1) : 0.5f;
                float rad = Mathf.Lerp(200f, -20f, f) * Mathf.Deg2Rad;
                GameObject g = new GameObject("Gem" + i);
                g.transform.SetParent(root.transform, false);
                g.transform.localPosition = new Vector3(Mathf.Cos(rad) * (R + 0.05f), cy + Mathf.Sin(rad) * (R + 0.05f), -0.55f);
                g.AddComponent<MeshFilter>().sharedMesh = MeshUtil.Crystal(6, 0.16f, 0.14f, 0.16f);
                MeshRenderer mr = g.AddComponent<MeshRenderer>();
                mr.sharedMaterial = p.gemOff;
                p.gems.Add(mr);
            }
            BoxCollider bc = root.AddComponent<BoxCollider>();
            bc.isTrigger = true; bc.center = new Vector3(0, cy, 0); bc.size = new Vector3(3.6f, 4.8f, 1.6f);
            p.glow = root.AddComponent<Light>();
            p.glow.type = LightType.Point; p.glow.range = 14f; p.glow.intensity = 0.4f; p.glow.color = new Color(0.5f, 0.6f, 0.9f);
            p.glow.transform.position = pos + Vector3.up * cy + root.transform.forward * -1.2f;
            return p;
        }

        void Update()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null) return;
            if (gm.Crystals != shown)
            {
                shown = gm.Crystals;
                for (int i = 0; i < gems.Count; i++) gems[i].sharedMaterial = i < shown ? gemOn : gemOff;
            }
            if (!unlocked && gm.Crystals >= required)
            {
                unlocked = true;
                FX.Burst(transform.position + Vector3.up * 2.8f, new Color(0.5f, 1f, 1f), 60, 7f, 0.4f, 1.4f, 0f);
                FX.Emitter(transform, new Vector3(0, 2.8f, 0), new Color(0.6f, 0.9f, 1f, 0.9f), 0.25f, 1.6f, 0.8f, 30f, 1.8f, -0.05f, 120);
            }
            if (warnT > 0f) warnT -= Time.deltaTime;
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 3f);
            Color c = unlocked ? Color.Lerp(new Color(0.3f, 0.85f, 1f, 0.85f), new Color(0.8f, 0.45f, 1f, 0.85f), pulse) : new Color(0.35f, 0.4f, 0.5f, 0.45f);
            if (discMat != null)
            {
                discMat.color = c;
                if (discMat.HasProperty("_BaseColor")) discMat.SetColor("_BaseColor", c);
                if (unlocked) Mats.SetEmission(discMat, c * (1.2f + pulse));
            }
            if (glow != null) { glow.color = unlocked ? c : new Color(0.5f, 0.55f, 0.7f); glow.intensity = unlocked ? 1.6f + pulse : 0.4f; }
        }

        void OnTriggerEnter(Collider o)
        {
            if (o.GetComponentInParent<PlayerController>() == null) return;
            GameManager gm = GameManager.Instance;
            if (gm == null) return;
            if (unlocked) { AudioManager.Play("portalOpen", 0.7f); gm.CompleteLevel(); }
            else if (warnT <= 0f)
            {
                warnT = 3f;
                UIManager.Say("The portal is sealed. Collect " + (required - gm.Crystals) + " more crystal" + (required - gm.Crystals == 1 ? "" : "s") + "!", 3.5f);
            }
        }
    }
}
