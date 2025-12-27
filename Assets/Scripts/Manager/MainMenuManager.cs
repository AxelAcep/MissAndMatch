using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject tutorialPanel;

    void Start()
    {
        // Setup awal: Main Menu tampil, Tutorial hidden
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);
    }

    // Dipanggil dari Button START di Main Menu
    public void OnStartButtonClicked()
    {
        Debug.Log("Start button clicked - Opening Tutorial");

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        if (tutorialPanel != null)
            tutorialPanel.SetActive(true);
    }

    // Dipanggil dari Button di Tutorial Panel
    public void OnPlayButtonClicked()
    {
        Debug.Log("Play button clicked - Loading LoopScene");

        // Ganti ke scene game
        SceneManager.LoadScene("LoopScene");
    }

    // Optional: Button untuk quit game (kalau mau)
    public void OnQuitButtonClicked()
    {
        Debug.Log("Quit button clicked");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}