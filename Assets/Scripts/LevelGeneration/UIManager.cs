using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Game UI")]
    public TMP_Text levelText;
    public TMP_Text scoreText;
    public TMP_Text timeText;

    [Header("Panels")]
    public GameObject gameOverUI;
    public TMP_Text gameOverLevelText;
    public TMP_Text gameOverScoreText;
    public GameObject pauseUI;

    [Header("Buttons")]
    public Button retryButton;

    private void Start()
    {
        // Hide panels on start
        HideGameOverUI();
        HidePauseUI();
    }

    // === GAME UI ===
    public void UpdateLevel(int level)
    {
        if (levelText != null)
            levelText.text = "Level " + level;
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    public void UpdateTime(float time)
    {
        if (timeText != null)
            timeText.text = "Time: " + Mathf.CeilToInt(time);
    }

    // === GAME OVER UI ===
    public void ShowGameOverUI(int level, int score)
    {
        if (gameOverUI != null)
            gameOverUI.SetActive(true);
        if (gameOverLevelText != null)
            gameOverLevelText.text = "Level Reached: " + level;
        if (gameOverScoreText != null)
            gameOverScoreText.text = "Score: " + score;
    }

    public void HideGameOverUI()
    {
        if (gameOverUI != null)
            gameOverUI.SetActive(false);
    }

    // === PAUSE UI ===
    public void ShowPauseUI()
    {
        if (pauseUI != null)
            pauseUI.SetActive(true);
    }

    public void HidePauseUI()
    {
        if (pauseUI != null)
            pauseUI.SetActive(false);
    }

    // === BUTTON SETUP ===
    public void SetupRetryButton(System.Action onRetry)
    {
        if (retryButton != null)
        {
            retryButton.onClick.RemoveAllListeners();
            retryButton.onClick.AddListener(() => onRetry?.Invoke());
        }
    }

    public void ClearRetryButton()
    {
        if (retryButton != null)
            retryButton.onClick.RemoveAllListeners();
    }
}