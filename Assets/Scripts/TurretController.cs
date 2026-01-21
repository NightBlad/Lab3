using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurretController : MonoBehaviour
{
    public enum RotationMode
    {
        LookAt,         // Instant look at
        RotateTowards,  // Constant speed
        Slerp           // Smooth easing
    }

    public Transform target;
    public RotationMode rotationMode = RotationMode.RotateTowards;

    // Speeds
    public float rotationSpeed = 120f; // degrees per second (for RotateTowards)
    [Range(0.1f, 20f)] public float smoothLerpSpeed = 8f; // factor (for Slerp)

    [Header("Input Mode")]
    public bool rotateTowardsMouse = true; // true: use mouse position, false: use target transform

    [Header("Raycast Settings (for mouse)")]
    public float maxRayDistance = 1000f;

    [Header("Attack Settings")]
    public float attackAngleThreshold = 5f; // Angle tolerance to consider "targeted"
    public int damageAmount = 10;
    public float damageInterval = 1f;

    private float lastDamageTime;

    void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        Vector3 targetDir;
        GameObject targetObj = null; // To store what we're aiming at

        if (rotateTowardsMouse)
        {
            Camera cam = Camera.main;
            if (cam == null) return;

            Ray ray = cam.ScreenPointToRay(Input.mousePosition);

            // Try hit any collider first
            if (Physics.Raycast(ray, out RaycastHit hit, maxRayDistance))
            {
                targetDir = hit.point - transform.position;
                targetObj = hit.collider.gameObject; // Store the hit object
            }
            else
            {
                // Fallback: intersect with a horizontal plane at turret height (Y)
                Plane plane = new Plane(Vector3.up, new Vector3(0f, transform.position.y, 0f));
                if (plane.Raycast(ray, out float enter))
                {
                    Vector3 pointOnPlane = ray.GetPoint(enter);
                    targetDir = pointOnPlane - transform.position;
                }
                else
                {
                    return; // no valid projection
                }
            }
        }
        else
        {
            if (target == null) return;
            targetDir = target.position - transform.position;
            targetObj = target.gameObject;
        }

        // keep rotation on Y axis only
        targetDir.y = 0f;
        if (targetDir == Vector3.zero) return;

        // Desired rotation
        Quaternion targetRotation = Quaternion.LookRotation(targetDir);

        // Current signed yaw angle difference
        float angle = Vector3.SignedAngle(transform.forward, targetDir, Vector3.up);
        Debug.Log($"Góc hiện tại: {angle:F2}°");

        switch (rotationMode)
        {
            case RotationMode.LookAt:
                // Instant snap to look at target on Y axis
                Vector3 lookAtPos = transform.position + targetDir;
                transform.LookAt(new Vector3(lookAtPos.x, transform.position.y, lookAtPos.z));
                break;

            case RotationMode.RotateTowards:
                // Constant speed toward target rotation
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
                break;

            case RotationMode.Slerp:
                // Smooth easing toward target rotation
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * smoothLerpSpeed);
                break;
        }

        // Check if targeted and deal damage
        if (Mathf.Abs(angle) <= attackAngleThreshold)
        {
            if (Time.time >= lastDamageTime + damageInterval)
            {
                TryDealDamage(targetObj);
                lastDamageTime = Time.time;
            }
        }
    }

    private void TryDealDamage(GameObject targetObj)
    {
        if (targetObj == null) return;

        // Play shoot sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayShoot();
        }

        // Try direct component access
        var health = targetObj.GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.TakeDamage(damageAmount);
            Debug.Log($"Gây {damageAmount} sát thương lên {targetObj.name}");
        }
    }

    private void OnDrawGizmos()
    {
        // Draw forward direction
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, transform.forward * 3);

        // Draw line to target when using target mode
        if (!rotateTowardsMouse && target != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, target.position);
        }
    }
}
