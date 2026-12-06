using UnityEngine;

namespace MysteryIsland
{
    public class Scroller : MonoBehaviour
    {
        public Vector2 speed = new Vector2(0.02f, 0.01f);
        Renderer r; Vector2 off;
        void Start() { r = GetComponent<Renderer>(); }
        void Update()
        {
            if (r == null) return;
            off += speed * Time.deltaTime;
            r.material.mainTextureOffset = off;
        }
    }
}
