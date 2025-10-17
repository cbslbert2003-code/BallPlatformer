using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("References")]
    public BallController ballController;

    [Header("Game State")]
    public bool isGameStarted = false;
    public bool isGameOver = false;
    public bool isPaused = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Time.timeScale = 0f;
        isGameStarted = false;
        isGameOver = false;
        isPaused = false;
    }

    public void StartGame()
    {
        if (isGameStarted) return;

        ScoreManager scoreManager = FindFirstObjectByType<ScoreManager>();
        if (scoreManager != null)
        {
            scoreManager.ResetScore();
        }

        if (ballController != null)
        {
            ballController.StartRunning();
        }

        isGameStarted = true;
        isGameOver = false;
        isPaused = false;
        Time.timeScale = 1f;
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        isGameStarted = false;
        isPaused = false;
        Time.timeScale = 0f;
    }

    public void PauseGame()
    {
        if (isPaused || !isGameStarted || isGameOver) return;

        isPaused = true;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        if (!isPaused || !isGameStarted || isGameOver) return;

        isPaused = false;
        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        isGameOver = false;
        isGameStarted = false;
        isPaused = false;
        Time.timeScale = 1f;

        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }
}