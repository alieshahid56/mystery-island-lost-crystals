using System.Collections;
using UnityEngine;

namespace MysteryIsland
{
    public class PressurePlate : MonoBehaviour
    {
        public PuzzleGate gate;
        public Transform plate;
        bool down;

        void OnTriggerEnter(Collider o)
        {
            if (down || o.GetComponentInParent<PlayerController>() == null) return;
            down = true;
            AudioManager.Play("plate");
            FX.Burst(transform.position + Vector3.up * 0.2f, new Color(0.4f, 1f, 0.5f), 18, 3f, 0.25f, 0.8f, 0.2f);
            if (plate != null)
            {
                plate.localPosition += Vector3.down * 0.12f;
                Renderer r = plate.GetComponent<Renderer>();
                if (r != null) r.sharedMaterial = Mats.Emissive(new Color(0.3f, 1f, 0.45f), 1.5f);
            }
            if (gate != null) gate.Press();
        }
    }
}
