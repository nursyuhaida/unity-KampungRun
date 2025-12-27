using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class OptionsUI : MonoBehaviour
{
    public TextMeshProUGUI musicText;
    public TextMeshProUGUI tutorialText;

    private bool musicOn;
    private bool tutorialOn;

    void Start()
    {
        musicOn = PlayerPrefs.GetInt("Music", 1) == 1;
        tutorialOn = PlayerPrefs.GetInt("Tutorial", 1) == 1;

        ApplySettings();
    }

    public void ToggleMusic()
    {
        musicOn = !musicOn;
        PlayerPrefs.SetInt("Music", musicOn ? 1 : 0);
        AudioListener.volume = musicOn ? 1 : 0;
        ApplySettings();
    }

    public void ToggleTutorial()
    {
        tutorialOn = !tutorialOn;
        PlayerPrefs.SetInt("Tutorial", tutorialOn ? 1 : 0);
        ApplySettings();
    }

    void ApplySettings()
    {
        musicText.text = $"MUSIC: {(musicOn ? "ON" : "OFF")}";
        tutorialText.text = $"TUTORIAL: {(tutorialOn ? "ON" : "OFF")}";
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
