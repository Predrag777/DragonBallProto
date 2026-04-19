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
    [SerializeField] float clipZoomInSpeed = 10f;
    [SerializeField] float clipZoomOutSpeed = 3f;

    [Header("Lock-On")]
    [SerializeField] float lockOnRange = 30f;

    float yaw;
    float pitch;
    float currentDist;

    Transform lockedTarget;
    public Transform LockedTarget => lockedTarget;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
        currentDist = distance;
    }

    void LateUpdate()
    {
        if (targetPlayer == null) return;

        // Lock-on toggle
        if (Input.GetMouseButtonDown(1))
        {
            if (lockedTarget != null)
                lockedTarget = null;
            else
                lockedTarget = FindClosestEnemy();
        }

        // Validate locked target is still alive
        if (lockedTarget != null)
        {
            EnemyController ec = lockedTarget.GetComponent<EnemyController>();
            if (ec == null || ec.health <= 0)
                lockedTarget = null;
        }

        if (lockedTarget != null)
        {
            // Lock-on camera: look at midpoint between player and enemy
            Vector3 pivotPoint = targetPlayer.position + offset;
            Vector3 dirToEnemy = (lockedTarget.position - targetPlayer.position).normalized;
            Vector3 desiredPosition = pivotPoint - dirToEnemy * distance + Vector3.up * 2f;

            // Anti-clipping (skip while attacking)
            float actualDistance = distance;
            if (!CombatControl.IsAttacking &&
                Physics.SphereCast(pivotPoint, clipPadding, (desiredPosition - pivotPoint).normalized,
                out RaycastHit hit, distance, collisionMask))
            {
                actualDistance = Mathf.Max(hit.distance, minDistance);
                desiredPosition = pivotPoint + (desiredPosition - pivotPoint).normalized * actualDistance;
            }

            transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * 5f);
            Vector3 lookPoint = (targetPlayer.position + lockedTarget.position) * 0.5f + Vector3.up * 1f;
            transform.LookAt(lookPoint);

            // Update yaw/pitch so free look resumes smoothly
            yaw = transform.eulerAngles.y;
            pitch = transform.eulerAngles.x;
            if (pitch > 180f) pitch -= 360f;
            return;
        }

        // Mouse input for free look
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minVerticalAngle, maxVerticalAngle);

        // Desired camera position
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivotPoint2 = targetPlayer.position + offset;
        Vector3 desiredPosition2 = pivotPoint2 - rotation * Vector3.forward * distance;

        // Anti-clipping: raycast from pivot to desired position (skip while attacking)
        float targetDist = distance;
        if (!CombatControl.IsAttacking &&
            Physics.SphereCast(pivotPoint2, clipPadding, (desiredPosition2 - pivotPoint2).normalized,
            out RaycastHit hit2, distance, collisionMask))
        {
            targetDist = Mathf.Max(hit2.distance, minDistance);
        }

        // Smooth: zoom in fast, zoom out slow
        float speed = targetDist < currentDist ? clipZoomInSpeed : clipZoomOutSpeed;
        currentDist = Mathf.Lerp(currentDist, targetDist, speed * Time.deltaTime);

        Vector3 finalPosition = pivotPoint2 - rotation * Vector3.forward * currentDist;

        transform.position = finalPosition;
        transform.LookAt(pivotPoint2);
    }

    Transform FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform closest = null;
        float closestDist = lockOnRange;

        foreach (GameObject enemy in enemies)
        {
            EnemyController ec = enemy.GetComponent<EnemyController>();
            if (ec == null || ec.health <= 0) continue;

            float dist = Vector3.Distance(targetPlayer.position, enemy.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                closest = enemy.transform;
            }
        }
        return closest;
    }
}
