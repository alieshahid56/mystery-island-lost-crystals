using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target & Framing")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 pivotOffset = new Vector3(0f, 1.6f, 0f);
    [SerializeField] private float distance = 5f;
    [SerializeField] private float mouseSensitivity = 3f;
    [SerializeField] private Vector2 pitchLimits = new Vector2(-20f, 65f);

    [Header("Obstacle Avoidance")]
    [SerializeField] private LayerMask obstacleMask = ~0;
    [SerializeField] private float cameraRadius = 0.3f;
    [SerializeField] private float collisionBuffer = 0.15f;
    [SerializeField] private float smoothSpeed = 14f;

    private float yaw;
    private float pitch = 15f;
    private float currentDistance;

    private void Start()
    {
        currentDistance = distance;
        if (target != null)
        {
            yaw = target.eulerAngles.y;
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, pitchLimits.x, pitchLimits.y);

        Vector3 pivot = target.position + pivotOffset;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desiredDir = rotation * Vector3.back;

        float targetDistance = ComputeSafeDistance(pivot, desiredDir, distance);
        currentDistance = Mathf.Lerp(currentDistance, targetDistance, Time.deltaTime * smoothSpeed);

        transform.position = pivot + desiredDir * currentDistance;
        transform.LookAt(pivot);
    }

    private float ComputeSafeDistance(Vector3 pivot, Vector3 direction, float maxDistance)
    {
        if (Physics.SphereCast(pivot, cameraRadius, direction, out RaycastHit hit, maxDistance, obstacleMask, QueryTriggerInteraction.Ignore))
        {
            return Mathf.Max(hit.distance - collisionBuffer, 0.5f);
        }
        return maxDistance;
    }
}
