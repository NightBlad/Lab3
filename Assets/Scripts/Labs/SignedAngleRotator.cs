using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SignedAngleRotator : MonoBehaviour
{
    public Transform target;

    void Update()
    {
        if (target == null) return;

        Vector3 targetDir = target.position - transform.position;

        // Tính góc giữa hướng mặt nhân vật (forward) và hướng tới target
        float angle = Vector3.SignedAngle(transform.forward, targetDir, Vector3.up);

        Debug.Log($"Góc hiện tại: {angle}");
        // Nếu angle > 0: Target bên phải
        // Nếu angle < 0: Target bên trái
    }

    // Gizmos hỗ trợ hiển thị
    private void OnDrawGizmos()
    {
        if (target == null) return;
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, target.position);
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, transform.forward * 3);
    }
}
