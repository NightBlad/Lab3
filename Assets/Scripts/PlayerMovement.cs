using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    private Vector3 direction;

    void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        direction = new Vector3(h, 0, v);

        // Chuẩn hóa vector
        if (direction.magnitude > 1)
        {
            direction.Normalize();
        }

        transform.Translate(direction * speed * Time.deltaTime);
    }

    // Vẽ Gizmos để debug hướng
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        // Use TransformDirection to correctly show direction in world space relative to the object's rotation
        Gizmos.DrawRay(transform.position, transform.TransformDirection(direction) * 2);
    }
}
