using UnityEngine;

namespace MysteryIsland
{
    public class Rotator : MonoBehaviour
    {
        public Vector3 axis = Vector3.up;
        public float speed = 45f;
        void Update() { transform.Rotate(axis, speed * Time.deltaTime, Space.Self); }
    }
}
