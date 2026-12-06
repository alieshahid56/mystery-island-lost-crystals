using UnityEngine;

namespace MysteryIsland
{
    [System.Serializable]
    public class DialogueStage
    {
        [Tooltip("Flag that must be set (empty = no requirement)")] public string requireFlag = "";
        [Tooltip("-1 = ignore, -2 = all level crystals collected, otherwise minimum crystals")] public int minCrystals = -1;
        [TextArea(2, 4)] public string[] lines;
    }

    /// <summary>A friendly guide. Dialogue stages are checked top to bottom; the first one whose conditions are met is spoken.
    /// Use {c} and {r} in a line for crystals collected / required.</summary>
    public class NPC : MonoBehaviour
    {
        public string npcName = "Guide";
        public float radius = 3.6f;
        public DialogueStage[] stages;

        HumanoidRig rig;
        float baseYaw, wave;

        public static NPC Create(Transform parent, Vector3 pos, float yaw, string name, HumanoidStyle style, DialogueStage[] stages)
        {
            GameObject go = new GameObject("NPC_" + name.Replace(" ", ""));
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(0, yaw, 0);
            CapsuleCollider cap = go.AddComponent<CapsuleCollider>();
            cap.height = 1.8f; cap.radius = 0.4f; cap.center = new Vector3(0, 0.9f, 0);
            NPC n = go.AddComponent<NPC>();
            n.npcName = name; n.stages = stages;
            HumanoidBuilder.Build(go.transform, style);
            if (style.glowEyes)
            {
                Light l = go.AddComponent<Light>();
                l.type = LightType.Point; l.color = new Color(0.4f, 1f, 0.9f); l.range = 7f; l.intensity = 1.1f;
            }
            return n;
        }

        void Start()
        {
            baseYaw = transform.eulerAngles.y;
            Transform h = transform.Find("Humanoid");
            if (h != null) rig = HumanoidRig.FromRoot(h);
        }

        string[] Pick()
        {
            GameManager gm = GameManager.Instance;
            if (stages == null || stages.Length == 0) return new string[] { "..." };
            for (int i = 0; i < stages.Length; i++)
            {
                DialogueStage s = stages[i];
                if (!string.IsNullOrEmpty(s.requireFlag) && !gm.HasFlag(s.requireFlag)) continue;
                if (s.minCrystals == -2 && gm.Crystals < gm.RequiredCrystals) continue;
                if (s.minCrystals >= 0 && gm.Crystals < s.minCrystals) continue;
                string[] outLines = new string[s.lines.Length];
                for (int k = 0; k < outLines.Length; k++)
                    outLines[k] = s.lines[k].Replace("{c}", gm.Crystals.ToString()).Replace("{r}", gm.RequiredCrystals.ToString());
                return outLines;
            }
            return stages[stages.Length - 1].lines;
        }

        void Update()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null || gm.Player == null) return;
            Vector3 d = gm.Player.transform.position - transform.position;
            d.y = 0f;
            bool near = d.magnitude < radius;
            if (near)
            {
                Quaternion look = Quaternion.LookRotation(d.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, 1f - Mathf.Exp(-6f * Time.deltaTime));
            }
            else transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, baseYaw, 0), 1f - Mathf.Exp(-2f * Time.deltaTime));
            wave = Mathf.MoveTowards(wave, (near && !gm.DialogueOpen) ? 1f : 0f, Time.deltaTime * 3f);
            if (rig != null) HumanoidBuilder.Animate(rig, 0f, 0f, 0, Time.time + GetInstanceID() % 7, wave, Time.deltaTime);

            if (near && !gm.DialogueOpen && !gm.InputBlocked && UIManager.I != null)
            {
                UIManager.I.SetPrompt("[E]  Talk to " + npcName);
                if (GameInput.InteractDown && Time.frameCount > UIManager.I.DialogueEndFrame + 1)
                {
                    AudioManager.Play("talk");
                    UIManager.I.StartDialogue(npcName, Pick());
                }
            }
        }
    }
}
