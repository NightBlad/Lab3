using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState
    {
        Menu,
        Playing,
        GameOver
    }

    public GameState CurrentState { get; private set; }
    public float Score { get; private set; }

    public event Action<GameState> OnStateChanged;
    public event Action<float> OnScoreChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        SetState(GameState.Menu);
    }

    private void Update()
    {
        if (CurrentState == GameState.Playing)
        {
            Score += Time.deltaTime;
            OnScoreChanged?.Invoke(Score);
        }
    }

    public void SetState(GameState newState)
    {
        Debug.Log($"GameManager: Changing state from {CurrentState} to {newState}");
        CurrentState = newState;
        OnStateChanged?.Invoke(CurrentState);

        if (newState == GameState.Playing)
        {
            Score = 0;
            Time.timeScale = 1f;
        }
        else
        {
            // Pause game in Menu or GameOver
            Time.timeScale = 0f;
        }
    }

    public void StartGame()
    {
        SetState(GameState.Playing);
        // Chỉ reload scene khi chuyển từ GameOver về Playing (Restart)
        // Nếu đang ở Menu, chúng ta chỉ cần bắt đầu chơi luôn
    }

    public void RestartGame()
    {
        SetState(GameState.Playing);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        SetState(GameState.Menu);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
