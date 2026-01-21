using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events; // Bắt buộc để dùng UnityEvent

public class PlayerHealthEvent : MonoBehaviour
{
    public int health = 100;

    // Định nghĩa Event có tham số int để hiện trên Inspector
    [System.Serializable]
    public class IntEvent : UnityEvent<int> { }

    [Header("Events")]
    public IntEvent onHealthChanged; // Event cập nhật máu
    public UnityEvent onDeath;       // Event chết

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K)) // Phím K để test Lab 6
        {
            TakeDamage(20);
        }
    }

    void TakeDamage(int damage)
    {
        health -= damage;

        // Gọi Event trên Inspector
        onHealthChanged?.Invoke(health);

        if (health <= 0)
        {
            onDeath?.Invoke();
        }
    }
}
