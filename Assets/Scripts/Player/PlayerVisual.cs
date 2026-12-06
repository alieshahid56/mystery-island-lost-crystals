using UnityEngine;

namespace MysteryIsland
{
    /// <summary>Shows the hero. The hero model is saved in the scene (child "Humanoid"). If a Mixamo prefab exists at
    /// Resources/Character/Player it replaces the placeholder at start (Animator params: Speed float, Grounded bool).</summary>
    public class PlayerVisual : MonoBehaviour
    {
        PlayerController pc;
        HumanoidRig rig;
        Animator anim;
        Transform modelRoot;
        Renderer[] renderers;
        float phase, squash;

        /// <summary>Builds the placeholder explorer (called by the scene builder; also used as a fallback).</summary>
        public void BuildPlaceholder()
        {
            HumanoidStyle s = new HumanoidStyle();
            s.shirt = new Color(0.16f, 0.62f, 0.42f);
            s.pants = new Color(0.42f, 0.3f, 0.2f);
            s.hair = new Color(0.22f, 0.12f, 0.06f);
            s.accent = new Color(0.86f, 0.66f, 0.32f);
            s.hat = 1; s.backpack = true;
            rig = HumanoidBuilder.Build(transform, s);
            modelRoot = rig.root;
        }

        void Start()
        {
            pc = GetComponent<PlayerController>();
            Transform existing = transform.Find("Humanoid");
            GameObject prefab = Resources.Load<GameObject>("Character/Player");
            if (prefab != null)
            {
                if (existing != null) Destroy(existing.gameObject);
                GameObject go = Instantiate(prefab, transform);
                go.name = "MixamoModel";
                go.transform.localPosition = Vector3.zero;
                go.transform.localRotation = Quaternion.identity;
                foreach (Collider c in go.GetComponentsInChildren<Collider>()) Destroy(c);
                anim = go.GetComponentInChildren<Animator>();
                if (anim != null) anim.applyRootMotion = false;
                modelRoot = go.transform;
            }
            else if (existing != null)
            {
                rig = HumanoidRig.FromRoot(existing);
                modelRoot = existing;
            }
            else BuildPlaceholder();
            renderers = modelRoot.GetComponentsInChildren<Renderer>();
            pc.OnLand += () => { squash = 1f; };
        }

        void Update()
        {
            if (pc == null || modelRoot == null) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            float spd = pc.PlanarVelocity.magnitude;
            if (anim != null)
            {
                anim.SetFloat("Speed", spd, 0.08f, dt);
                anim.SetBool("Grounded", pc.Grounded);
            }
            else if (rig != null)
            {
                phase += dt * Mathf.PI * 2f * spd / 2.3f;
                int air = pc.Grounded ? 0 : (pc.VerticalSpeed > 0.5f ? 1 : -1);
                HumanoidBuilder.Animate(rig, phase, Mathf.Clamp01(spd / 7f), air, Time.time, 0f, dt);
            }
            squash = Mathf.MoveTowards(squash, 0f, dt * 5f);
            float sy = 1f - squash * 0.14f;
            modelRoot.localScale = new Vector3(1f + squash * 0.07f, sy, 1f + squash * 0.07f);

            bool visible = !pc.IsInvulnerable || Mathf.FloorToInt(Time.time * 14f) % 2 == 0;
            for (int i = 0; i < renderers.Length; i++) if (renderers[i] != null) renderers[i].enabled = visible;
        }
    }
}
