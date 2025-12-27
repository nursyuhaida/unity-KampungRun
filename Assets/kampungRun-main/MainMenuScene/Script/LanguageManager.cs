using UnityEngine;
using TMPro;

public class LanguageManager : MonoBehaviour
{
    public TMP_Dropdown languageDropdown;

    public TextMeshProUGUI welcomeText, toText, optionsText;
    public TextMeshProUGUI musicOnText, musicOffText;
    public TextMeshProUGUI tutorialOnText, tutorialOffText;
    public TextMeshProUGUI languageText, shopText, leaderboardText;
    public TextMeshProUGUI turnLeftText, turnRightText, jumpText;
    public TextMeshProUGUI swipeDownText, swipeUpText;
    public TextMeshProUGUI slightLeftText, slightRightText;
     public TextMeshProUGUI playText;

    void Start()
    {
        string savedLang = PlayerPrefs.GetString("Language", "English");
        languageDropdown.value = savedLang == "Malay" ? 1 : 0;
        UpdateLanguage(savedLang);
    }

    public void OnLanguageDropdownChanged(int index)
    {
        string lang = index == 0 ? "English" : "Malay";
        PlayerPrefs.SetString("Language", lang);
        UpdateLanguage(lang);
    }

    void UpdateLanguage(string lang)
    {
        bool isMalay = lang == "Malay";

        welcomeText.text = isMalay ? "Selamat Datang" : "Welcome";
        toText.text = isMalay ? "Ke" : "To";
        optionsText.text = isMalay ? "Pilihan" : "Options";
        musicOnText.text = isMalay ? "Muzik: Hidup" : "Music: On";
        musicOffText.text = isMalay ? "Muzik: Mati" : "Music: Off";
        tutorialOnText.text = isMalay ? "Tutorial: Hidup" : "Tutorial: On";
        tutorialOffText.text = isMalay ? "Tutorial: Mati" : "Tutorial: Off";
        languageText.text = isMalay ? "Bahasa" : "Language";
        shopText.text = isMalay ? "Kedai" : "Shop";
        leaderboardText.text = isMalay ? "Papan Skor" : "Leaderboard";
        turnLeftText.text = isMalay ? "Belok Kiri" : "Turn Left";
        turnRightText.text = isMalay ? "Belok Kanan" : "Turn Right";
        jumpText.text = isMalay ? "Lompat" : "Jump";
        swipeDownText.text = isMalay ? "Leret ke Bawah" : "Swipe Down";
        swipeUpText.text = isMalay ? "Leret ke Atas" : "Swipe Up";
        slightLeftText.text = isMalay ? "Sedikit Kiri" : "Slight Left";
        slightRightText.text = isMalay ? "Sedikit Kanan" : "Slight Right";
        playText.text          = isMalay ? "Main"               : "Play";
    }
}
