using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System; // Bắt buộc để dùng Action

public class PlayerHealth : MonoBehaviour
{
    [Header("Settings")]
    public int maxHealth = 100;
    private int currentHealth;

    // 1. Khai báo sự kiện
    // Action<int>: Sự kiện có gửi kèm tham số là số nguyên (máu hiện tại)
    public event Action<int> OnHealthChanged;

    // Action: Sự kiện không có tham số (chết)
    public event Action OnPlayerDeath;

    void Start()
    {
        currentHealth = maxHealth;
        // Cập nhật UI ngay khi vào game
        OnHealthChanged?.Invoke(currentHealth);
    }

    void Update()
    {
        // Nhấn Space để tự trừ máu
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TakeDamage(20);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        // 2. Bắn sự kiện thay đổi máu
        OnHealthChanged?.Invoke(currentHealth);
        
        // Play hit sound
        if (AudioManager.Instance != null && currentHealth > 0)
        {
            AudioManager.Instance.PlayHit();
        }

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            // 3. Bắn sự kiện chết
            OnPlayerDeath?.Invoke();
            
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayDeath();
                
            if (GameManager.Instance != null)
                GameManager.Instance.SetState(GameManager.GameState.GameOver);

            Debug.Log("Player Die!");
        }
    }
}
