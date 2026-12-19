using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public Vector3 lookOffset = new Vector3(0f, 1.4f, 0f);

    [Header("Framing")]
    public float distance = 4.8f;
    public float height = 2.2f;
    public float followSmoothTime = 0.08f;

    [Header("Orbit Settings")]
    public float mouseSensitivity = 2.5f;
    public float minPitch = -10f;
    public float maxPitch = 55f;
    public bool requireRightMouseToOrbit = true;

    private float yaw;
    private float pitch = 12f;
    private Vector3 currentVelocity;

    void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }

        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = NormalizeAngle(angles.x);
    }

    void LateUpdate()
    {
        if (target == null) return;

        bool canOrbit = !requireRightMouseToOrbit || Input.GetMouseButton(1);
        if (canOrbit)
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focusPoint = target.position + lookOffset;
        Vector3 desiredPosition = focusPoint - (rotation * Vector3.forward * distance) + Vector3.up * (height * 0.25f);

        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref currentVelocity, followSmoothTime);
        transform.LookAt(focusPoint);
    }

    private static float NormalizeAngle(float angle)
    {
        if (angle > 180f) angle -= 360f;
        return angle;
    }
}
