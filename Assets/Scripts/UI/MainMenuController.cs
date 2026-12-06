using UnityEngine;

namespace MysteryIsland
{
    /// <summary>Main menu scene: orbiting camera, menu music and cursor.</summary>
    public class MainMenuController : MonoBehaviour
    {
        public Transform cam;
        public Vector3 lookAt = new Vector3(0f, 3.2f, 0f);
        public float radius = 17f;

        void Awake()
        {
            Time.timeScale = 1f;
            GameInput.LockCursor(false);
            AudioManager.Ensure();
            AudioManager.StartTheme(3);
            UIF.EnsureEventSystem();
            GameManager.TotalCrystals = 0;
        }

        void Update()
        {
            if (cam == null) return;
            float a = Time.time * 0.12f;
            cam.position = new Vector3(Mathf.Cos(a) * radius, 5.5f + Mathf.Sin(Time.time * 0.3f), Mathf.Sin(a) * radius);
            cam.LookAt(lookAt);
        }
    }
}
