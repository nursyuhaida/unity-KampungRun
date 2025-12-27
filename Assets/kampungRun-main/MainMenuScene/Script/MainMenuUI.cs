using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public void PlayGame() => SceneManager.LoadScene("GameScene");
    public void OpenShop() => SceneManager.LoadScene("Achievement");
    public void OpenTop() => SceneManager.LoadScene("Leaderboard");
    public void OpenOptions() => SceneManager.LoadScene("Options");
    public void OpenTutorial() => SceneManager.LoadScene("Tutorial");
}
