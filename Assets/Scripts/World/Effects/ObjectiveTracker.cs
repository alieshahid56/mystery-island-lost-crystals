using System.Collections.Generic;
using UnityEngine;

namespace MysteryIsland
{
    [System.Serializable]
    public class ObjectiveStage
    {
        [TextArea(1, 3)] public string text = "";
        [Tooltip("Stage is done when this flag is set (empty = unused)")] public string doneFlag = "";
        [Tooltip("-1 = unused, -2 = all level crystals, otherwise number of crystals")] public int doneCrystals = -1;
    }

    /// <summary>Shows the current objective in the HUD. Stages are checked in order; use {c} {r} {plates} in the text.</summary>
    public class ObjectiveTracker : MonoBehaviour
    {
        public List<ObjectiveStage> stages = new List<ObjectiveStage>();
        public string finalText = "Enter the portal!";

        public void Add(string text, string doneFlag, int doneCrystals)
        {
            stages.Add(new ObjectiveStage { text = text, doneFlag = doneFlag, doneCrystals = doneCrystals });
        }

        bool Done(ObjectiveStage s, GameManager gm)
        {
            if (!string.IsNullOrEmpty(s.doneFlag) && gm.HasFlag(s.doneFlag)) return true;
            if (s.doneCrystals == -2 && gm.Crystals >= gm.RequiredCrystals) return true;
            if (s.doneCrystals >= 0 && gm.Crystals >= s.doneCrystals) return true;
            return false;
        }

        void Update()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null) return;
            string cur = finalText;
            for (int i = 0; i < stages.Count; i++)
                if (!Done(stages[i], gm)) { cur = stages[i].text; break; }
            gm.Objective = cur.Replace("{c}", gm.Crystals.ToString()).Replace("{r}", gm.RequiredCrystals.ToString()).Replace("{plates}", gm.Plates.ToString());
        }
    }
}
