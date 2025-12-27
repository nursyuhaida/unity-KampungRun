using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PauseManager : MonoBehaviour
{
    public GameObject pausePanel;

    public TextMeshProUGUI pauseScoreText;
    public TextMeshProUGUI pauseDistanceText;
    public TextMeshProUGUI pauseCoinText;

    private GameHUD gameHUD;

    void Start()
    {
        gameHUD = FindObjectOfType<GameHUD>();
        pausePanel.SetActive(false);
    }

    public void TogglePause()
    {
        bool isPaused = Time.timeScale == 1;
        Time.timeScale = isPaused ? 0 : 1;
        pausePanel.SetActive(isPaused);

        if (isPaused && gameHUD != null)
        {
            pauseScoreText.text = gameHUD.scoreText.text;
            pauseDistanceText.text = gameHUD.distanceText.text;
            pauseCoinText.text = gameHUD.coinText.text;
        }
    }

    public void ResumeGame()
    {
        Time.timeScale = 1;
        pausePanel.SetActive(false);
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }
}
