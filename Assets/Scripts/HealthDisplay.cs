using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Để dùng Text

public class HealthDisplay : MonoBehaviour
{
    public PlayerHealth playerRef; // Cần tham chiếu tới Player
    public Text healthTextComp;
    public GameObject gameOverPanel; // Tham chiếu tới chữ Game Over

    // 1. Đăng ký lắng nghe khi Object bật
    private void OnEnable()
    {
        if (playerRef != null)
        {
            playerRef.OnHealthChanged += UpdateHealthUI;
            playerRef.OnPlayerDeath += ShowGameOver;
        }
    }

    // 2. Hủy đăng ký khi Object tắt (Rất quan trọng để tránh lỗi)
    private void OnDisable()
    {
        if (playerRef != null)
        {
            playerRef.OnHealthChanged -= UpdateHealthUI;
            playerRef.OnPlayerDeath -= ShowGameOver;
        }
    }

    // Hàm xử lý khi máu thay đổi
    void UpdateHealthUI(int currentHealth)
    {
        healthTextComp.text = "HP: " + currentHealth;

        // Đổi màu chữ nếu máu thấp
        if (currentHealth < 30) healthTextComp.color = Color.red;
        else healthTextComp.color = Color.green;
    }

    // Hàm xử lý khi chết
    void ShowGameOver()
    {
        if (gameOverPanel != null) 
        {
            gameOverPanel.SetActive(true);
            
            // Tìm Text trong panel để hiển thị thông báo thua (nếu có)
            Text panelText = gameOverPanel.GetComponentInChildren<Text>();
            if (panelText != null)
            {
                panelText.text = "YOU LOSE!";
            }
        }
        
        // Dừng game lại
        Time.timeScale = 0f;
    }
}
