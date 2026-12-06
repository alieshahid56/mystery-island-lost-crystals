using System.Collections;
using UnityEngine;

namespace MysteryIsland
{
    public class PuzzleGate : MonoBehaviour
    {
        public int required = 2;
        public Vector3 openOffset = new Vector3(0, -7.5f, 0);
        int pressed; bool opened;
        public int Pressed { get { return pressed; } }

        public void Press()
        {
            pressed++;
            if (GameManager.Instance != null) GameManager.Instance.Plates = pressed;
            if (pressed >= required && !opened) StartCoroutine(Open());
            else UIManager.Say("Plate activated (" + pressed + "/" + required + ")", 2.5f);
        }

        IEnumerator Open()
        {
            opened = true;
            if (GameManager.Instance != null) GameManager.Instance.SetFlag("gate");
            AudioManager.Play("door");
            UIManager.Say("Both plates pressed! Stone grinds in the distance...", 3.5f);
            Vector3 a = transform.position, b = a + openOffset;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / 2.5f;
                transform.position = Vector3.Lerp(a, b, Mathf.SmoothStep(0, 1, t));
                yield return null;
            }
        }
    }
}
