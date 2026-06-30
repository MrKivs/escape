using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameMode { Endless, Maze }
    [Header("Game Mode")]
    public GameMode currentMode = GameMode.Endless;

    [Header("Scoring")]
    public int mangoScore = 0;
    public TextMeshProUGUI scoreText;

    [Header("Maze Settings")]
    public float mazeTimeLimit = 60f;
    private float currentMazeTime;
    public TextMeshProUGUI timerText;

    [Header("Fatigue Effect (Maze Mode)")]
    public Image fatigueOverlay;
    public float maxFatigueAlpha = 0.8f;

    [Header("Game State")]
    public bool isGameOver = false;
    public GameObject gameOverPanel;

    void Awake()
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

    void Start()
    {
        currentMazeTime = mazeTimeLimit;
        UpdateUI();

        if (fatigueOverlay != null)
        {
            Color c = fatigueOverlay.color;
            c.a = 0f;
            fatigueOverlay.color = c;
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    void Update()
    {
        if (isGameOver) return;

        if (currentMode == GameMode.Maze)
        {
            HandleMazeTimer();
        }
    }

    private void HandleMazeTimer()
    {
        currentMazeTime -= Time.deltaTime;
        
        if (currentMazeTime <= 0)
        {
            currentMazeTime = 0;
            GameOver("Time's Up! You didn't escape the maze.");
        }

        UpdateTimerUI();
        UpdateFatigueEffect();
    }

    public void AddMango(int amount = 1)
    {
        mangoScore += amount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Mangoes: " + mangoScore;
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = "Time: " + Mathf.Ceil(currentMazeTime).ToString() + "s";
        }
    }

    private void UpdateFatigueEffect()
    {
        if (fatigueOverlay != null)
        {
            // As time gets closer to 0, alpha increases
            float fatigueRatio = 1f - (currentMazeTime / mazeTimeLimit);
            Color c = fatigueOverlay.color;
            // Easing for a dramatic effect at the end
            c.a = Mathf.Lerp(0, maxFatigueAlpha, fatigueRatio * fatigueRatio);
            fatigueOverlay.color = c;
        }
    }

    public void GameOver(string reason = "Caught by the Farmer!")
    {
        if (isGameOver) return;

        isGameOver = true;
        Debug.Log("Game Over: " + reason);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // Optional: stop time
        // Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
