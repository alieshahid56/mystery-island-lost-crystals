using UnityEngine;

namespace MysteryIsland
{
    [DefaultExecutionOrder(-100)]
    public class MovingPlatform : MonoBehaviour
    {
        public Vector3 a, b;
        public float speed = 3f, pause = 0.6f, startU = 0f;
        public Vector3 Delta { get; private set; }
        float u, dwell; int dir = 1; float len;

        void Start()
        {
            len = Mathf.Max(0.01f, Vector3.Distance(a, b));
            u = startU; dir = 1;
            transform.position = Vector3.Lerp(a, b, Ease(u));
        }
        static float Ease(float x) { return x * x * (3f - 2f * x); }
        void Update()
        {
            float dt = Time.deltaTime;
            Vector3 old = transform.position;
            if (dwell > 0f) dwell -= dt;
            else
            {
                u += dir * speed / len * dt;
                if (u >= 1f) { u = 1f; dir = -1; dwell = pause; }
                else if (u <= 0f) { u = 0f; dir = 1; dwell = pause; }
            }
            transform.position = Vector3.Lerp(a, b, Ease(u));
            Delta = transform.position - old;
        }
    }
}
