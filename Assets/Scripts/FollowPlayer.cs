using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] Transform targetPlayer;

    [Header("Distance & Offset")]
    [SerializeField] float distance = 5f;
    [SerializeField] float minDistance = 1.5f;
    [SerializeField] Vector3 offset = new Vector3(0f, 1.5f, 0f);

    [Header("Rotation")]
    [SerializeField] float mouseSensitivity = 3f;
    [SerializeField] float minVerticalAngle = -30f;
    [SerializeField] float maxVerticalAngle = 60f;

    [Header("Clipping")]
    [SerializeField] float clipPadding = 0.3f;
    [SerializeField] LayerMask collisionMask = ~0;

    float yaw;
    float pitch;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }

    void LateUpdate()
    {
        if (targetPlayer == null) return;

        // Mouse input for free look
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minVerticalAngle, maxVerticalAngle);

        // Desired camera position
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivotPoint = targetPlayer.position + offset;
        Vector3 desiredPosition = pivotPoint - rotation * Vector3.forward * distance;

        // Anti-clipping: raycast from pivot to desired position
        float actualDistance = distance;
        if (Physics.SphereCast(pivotPoint, clipPadding, (desiredPosition - pivotPoint).normalized,
            out RaycastHit hit, distance, collisionMask))
        {
            actualDistance = Mathf.Max(hit.distance, minDistance);
        }

        Vector3 finalPosition = pivotPoint - rotation * Vector3.forward * actualDistance;

        transform.position = finalPosition;
        transform.LookAt(pivotPoint);
    }
}
