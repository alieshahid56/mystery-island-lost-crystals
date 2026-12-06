using System.Collections;
using UnityEngine;

namespace MysteryIsland
{
    public class LockedDoor : MonoBehaviour
    {
        public string keyId = "red";
        public Vector3 openOffset = new Vector3(0, -7.5f, 0);
        bool opened; float msgT;

        void Update()
        {
            if (opened) return;
            GameManager gm = GameManager.Instance;
            if (gm == null || gm.Player == null) return;
            Vector3 d = gm.Player.transform.position - transform.position;
            d.y = 0f;
            if (msgT > 0f) msgT -= Time.deltaTime;
            if (d.magnitude < 5.5f)
            {
                if (gm.HasKey(keyId)) StartCoroutine(Open(gm));
                else if (msgT <= 0f)
                {
                    msgT = 4f;
                    UIManager.Say("Locked. You need the " + (keyId == "gold" ? "Golden" : "Red") + " Key.", 3f);
                }
            }
        }

        IEnumerator Open(GameManager gm)
        {
            opened = true;
            gm.UseKey(keyId);
            gm.SetFlag("door:" + keyId);
            AudioManager.Play("door");
            UIManager.Say("The door grinds open...", 2.5f);
            Vector3 a = transform.position, b = a + openOffset;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / 2.2f;
                transform.position = Vector3.Lerp(a, b, Mathf.SmoothStep(0, 1, t));
                if (Random.value < 0.3f) FX.Burst(a + new Vector3(Random.Range(-2f, 2f), 0.2f, 0), new Color(0.8f, 0.7f, 0.5f, 0.6f), 3, 1.5f, 0.4f, 0.8f, -0.1f);
                yield return null;
            }
        }
    }
}
