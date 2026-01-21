using UnityEngine;
using UnityEngine.UI;
using TMPro; // Assuming using TextMeshPro

public class HUDController : MonoBehaviour
{
    public Slider healthSlider;
    public TextMeshProUGUI scoreText;
    public PlayerHealth playerHealth;

    private void Start()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += UpdateHealthUI;
            healthSlider.maxValue = playerHealth.maxHealth;
            healthSlider.value = playerHealth.maxHealth;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged += UpdateScoreUI;
        }
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged -= UpdateHealthUI;

        if (GameManager.Instance != null)
            GameManager.Instance.OnScoreChanged -= UpdateScoreUI;
    }

    [Header("Health Visuals")]
    public Image fillImage;
    public Color healthyColor = Color.green;
    public Color criticalColor = Color.red;
    [Range(0f, 1f)] public float criticalThreshold = 0.3f; // 30%

    private void UpdateHealthUI(int currentHealth)
    {
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;

            // Change color based on health percentage
            if (fillImage != null && playerHealth != null)
            {
                float percentage = (float)currentHealth / playerHealth.maxHealth;
                fillImage.color = percentage <= criticalThreshold ? criticalColor : healthyColor;
            }
        }
    }

    private void UpdateScoreUI(float score)
    {
        if (scoreText != null)
            scoreText.text = $"Time: {score:F1}s";
    }
}
