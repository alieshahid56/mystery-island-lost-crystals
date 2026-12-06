using UnityEngine;

namespace MysteryIsland
{
    public class Drifter : MonoBehaviour
    {
        public Vector3 velocity = new Vector3(2f, 0, 0);
        public float range = 260f;
        Vector3 start;
        void Start() { start = transform.position; }
        void Update()
        {
            transform.position += velocity * Time.deltaTime;
            if ((transform.position - start).magnitude > range) transform.position = start - velocity.normalized * range * 0.5f;
        }
    }
}
