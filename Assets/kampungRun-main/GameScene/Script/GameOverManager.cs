using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverPanel;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI distanceText;
    public TextMeshProUGUI coinText;

    private GameHUD gameHUD;

    void Start()
    {
        gameHUD = FindObjectOfType<GameHUD>();
        gameOverPanel.SetActive(false);
    }

    public void ShowGameOver()
    {
        // Save total coins to PlayerPrefs
    int currentTotal = PlayerPrefs.GetInt("TotalCoins", 0);
    int earnedThisRun = int.Parse(gameHUD.coinText.text.Replace("Coins: ", ""));
    PlayerPrefs.SetInt("TotalCoins", currentTotal + earnedThisRun);
    PlayerPrefs.Save();

        Time.timeScale = 0;
        gameOverPanel.SetActive(true);

        if (gameHUD != null)
        {
            scoreText.text = gameHUD.scoreText.text;
            distanceText.text = gameHUD.distanceText.text;
            coinText.text = gameHUD.coinText.text;
        }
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
