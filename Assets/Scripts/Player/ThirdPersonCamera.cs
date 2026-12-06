using UnityEngine;

namespace MysteryIsland
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        public static ThirdPersonCamera I;
        public Transform target;
        public float distance = 7f, minDistance = 3f, maxDistance = 12f, height = 1.7f;

        float yaw, pitch = 18f, currentDist = 7f;
        Vector3 pivot;
        bool init;

        void Awake() { I = this; }

        void Start() { if (target != null) Snap(target.eulerAngles.y); }

        public void Snap(float newYaw)
        {
            yaw = newYaw; pitch = 18f;
            if (target != null) { pivot = target.position + Vector3.up * height; init = true; }
        }

        void LateUpdate()
        {
            if (target == null) return;
            GameManager gm = GameManager.Instance;
            bool canLook = gm == null || !(gm.Paused || gm.LevelComplete || gm.DialogueOpen);
            if (canLook && Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 l = GameInput.Look;
                yaw += l.x;
                pitch = Mathf.Clamp(pitch - l.y, -20f, 70f);
                distance = Mathf.Clamp(distance - GameInput.Zoom * 1.5f, minDistance, maxDistance);
            }
            Vector3 want = target.position + Vector3.up * height;
            if (!init) { pivot = want; init = true; }
            float dt = Time.unscaledDeltaTime;
            pivot = Vector3.Lerp(pivot, want, 1f - Mathf.Exp(-22f * dt));
            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 dir = rot * Vector3.back;
            float dist = distance;
            RaycastHit hit;
            int mask = ~((1 << 2) | (1 << 5));
            if (Physics.SphereCast(pivot, 0.3f, dir, out hit, distance, mask, QueryTriggerInteraction.Ignore))
                dist = Mathf.Max(0.8f, hit.distance - 0.1f);
            currentDist = dist < currentDist ? dist : Mathf.Lerp(currentDist, dist, 1f - Mathf.Exp(-5f * dt));
            transform.position = pivot + dir * currentDist;
            transform.rotation = rot;
        }
    }
}
