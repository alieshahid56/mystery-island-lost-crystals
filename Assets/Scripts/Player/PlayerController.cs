using UnityEngine;

namespace MysteryIsland
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public float walkSpeed = 5.5f;
        public float sprintSpeed = 9f;
        public float acceleration = 38f;
        public float airControl = 0.55f;
        public float jumpHeight = 1.75f;
        public float gravity = -27f;
        public float rotateSpeed = 14f;
        public float coyoteTime = 0.12f;
        public float jumpBuffer = 0.14f;

        CharacterController cc;
        Transform cam;
        Vector3 planarVel;
        float vy, coyote, buffer, invuln, stepTimer;
        MovingPlatform ridingNow, ridingPrev;

        public bool Grounded { get; private set; }
        public bool Sprinting { get; private set; }
        public bool IsInvulnerable { get { return invuln > 0f; } }
        public Vector3 PlanarVelocity { get { return planarVel; } }
        public float VerticalSpeed { get { return vy; } }
        public System.Action OnJump;
        public System.Action OnLand;

        void Awake()
        {
            cc = GetComponent<CharacterController>();
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            GameManager gm = GameManager.Instance;
            bool blocked = gm != null && gm.InputBlocked;
            if (invuln > 0f) invuln -= dt;
            if (cam == null && Camera.main != null) cam = Camera.main.transform;

            Vector2 inp = blocked ? Vector2.zero : GameInput.Move;
            Vector3 fwd = Vector3.forward, right = Vector3.right;
            if (cam != null)
            {
                fwd = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
                right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
            }
            Vector3 wish = right * inp.x + fwd * inp.y;
            Sprinting = !blocked && GameInput.Sprint && wish.sqrMagnitude > 0.01f;
            float top = Sprinting ? sprintSpeed : walkSpeed;
            float acc = Grounded ? acceleration : acceleration * airControl;
            planarVel = Vector3.MoveTowards(planarVel, wish * top, acc * dt);
            if (wish.sqrMagnitude > 0.01f)
            {
                Quaternion tr = Quaternion.LookRotation(wish.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, tr, 1f - Mathf.Exp(-rotateSpeed * dt));
            }

            if (Grounded && ridingPrev != null) cc.Move(ridingPrev.Delta);

            if (Grounded) coyote = coyoteTime; else coyote -= dt;
            if (!blocked && GameInput.JumpDown) buffer = jumpBuffer; else buffer -= dt;
            if (buffer > 0f && coyote > 0f)
            {
                vy = Mathf.Sqrt(-2f * gravity * jumpHeight);
                buffer = 0f; coyote = 0f; Grounded = false;
                AudioManager.Play("jump", 0.7f, Random.Range(0.95f, 1.1f));
                if (OnJump != null) OnJump();
            }

            if (Grounded && vy <= 0f) vy = -4f;
            else
            {
                vy += gravity * dt;
                if (vy > 0f && !blocked && !GameInput.JumpHeld) vy += gravity * dt;
                if (vy < -45f) vy = -45f;
            }

            ridingNow = null;
            CollisionFlags fl = cc.Move((planarVel + Vector3.up * vy) * dt);
            bool nowGrounded = cc.isGrounded;
            if ((fl & CollisionFlags.Above) != 0 && vy > 0f) vy = 0f;
            if (nowGrounded && !Grounded && vy < -8f)
            {
                AudioManager.Play("land", 0.6f);
                if (OnLand != null) OnLand();
            }
            Grounded = nowGrounded;
            ridingPrev = ridingNow;

            float spd = planarVel.magnitude;
            if (Grounded && spd > 1.5f)
            {
                stepTimer += dt * spd;
                if (stepTimer > 2.6f) { stepTimer = 0f; AudioManager.Play("step", 0.35f, Random.Range(0.85f, 1.15f)); }
            }
        }

        void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (hit.normal.y > 0.5f)
            {
                MovingPlatform mp = hit.collider.GetComponentInParent<MovingPlatform>();
                if (mp != null) ridingNow = mp;
            }
        }

        public void Teleport(Vector3 pos, float yaw)
        {
            cc.enabled = false;
            transform.position = pos;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            cc.enabled = true;
            planarVel = Vector3.zero; vy = 0f;
            ridingPrev = null; ridingNow = null;
            invuln = 1.2f;
            if (ThirdPersonCamera.I != null) ThirdPersonCamera.I.Snap(yaw);
        }

        public void Knockback(Vector3 source)
        {
            Vector3 dir = transform.position - source;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = -transform.forward;
            planarVel = dir.normalized * 7f;
            vy = 6f;
            Grounded = false;
            invuln = 1.5f;
        }
    }
}
