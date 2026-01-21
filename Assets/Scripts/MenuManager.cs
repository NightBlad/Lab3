using UnityEngine;
using TMPro;

public class MenuManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject hudPanel;
    public GameObject gameOverPanel;


    [Header("Game Over Info")]
    public TextMeshProUGUI finalScoreText;

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnStateChanged += HandleStateChanged;
            HandleStateChanged(GameManager.Instance.CurrentState);
        }
    }

    private void Update()
    {
        // Debug shortcut: Press Enter to Start
        if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameManager.GameState.Menu)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                OnStartButtonClick();
            }
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    private void HandleStateChanged(GameManager.GameState state)
    {
        mainMenuPanel.SetActive(state == GameManager.GameState.Menu);
        hudPanel.SetActive(state == GameManager.GameState.Playing);
        gameOverPanel.SetActive(state == GameManager.GameState.GameOver);



        if (state == GameManager.GameState.GameOver)
        {
            finalScoreText.text = $"Survival Time: {GameManager.Instance.Score:F1}s";
        }
    }

    public void OnStartButtonClick()
    {
        Debug.Log("MenuManager: Start Button Clicked!");
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
        if (GameManager.Instance != null) GameManager.Instance.StartGame();
        else Debug.LogError("MenuManager: GameManager.Instance is NULL!");
    }

    public void OnRestartButtonClick()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
        if (GameManager.Instance != null) GameManager.Instance.RestartGame();
    }

    public void OnMenuButtonClick()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
        if (GameManager.Instance != null) GameManager.Instance.GoToMenu();
    }
}
