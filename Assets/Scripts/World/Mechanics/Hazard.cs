using System.Collections;
using UnityEngine;

namespace MysteryIsland
{
    public class Hazard : MonoBehaviour
    {
        public enum Kind { Damage, Respawn }
        public Kind kind = Kind.Damage;
        public bool active = true;
        public Color fxColor = new Color(0.5f, 0.8f, 1f, 0.9f);

        void OnTriggerEnter(Collider o) { Check(o); }
        void OnTriggerStay(Collider o) { Check(o); }

        void Check(Collider o)
        {
            if (!active) return;
            PlayerController p = o.GetComponentInParent<PlayerController>();
            if (p == null) return;
            GameManager gm = GameManager.Instance;
            if (gm == null || gm.Respawning || gm.LevelComplete) return;
            if (kind == Kind.Damage) gm.DamagePlayer(transform.position);
            else
            {
                AudioManager.Play("splash", 0.8f);
                FX.Burst(p.transform.position + Vector3.up * 0.3f, fxColor, 30, 5f, 0.35f, 0.8f, 1.2f);
                gm.RespawnPlayer();
            }
        }
    }
}
