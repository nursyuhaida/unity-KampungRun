using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class Badge
{
    public string badgeName;
    public int distanceRequired;
    public bool isUnlocked = false;
}

public class GameHUD : MonoBehaviour
{
    public TextMeshProUGUI distanceText;
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI scoreText;
    public Image[] heartImages;
    public Sprite fullHeart;
    public Sprite emptyHeart;
    public APISystem apiSystem;

    public int maxLives = 3;
    private int currentLives;

    private float distance;
    private int coins;
    private int score;

    // Badge system
    public List<Badge> distanceBadges = new List<Badge>();
    // public GameObject badgePopup;
    // public TextMeshProUGUI badgePopupText;


    void Start()
    {
        currentLives = maxLives;
        Debug.Log("GameHUD Start() called — Lives set to " + currentLives);
        UpdateHearts();
        LoadBadges();
    }

    void Update()
{
    distance += Time.deltaTime * 5f;
    distanceText.text = "Distance: " + Mathf.FloorToInt(distance) + "m";

    score = Mathf.FloorToInt(distance);
    scoreText.text = "Score: " + score;

    // Call this every frame to check unlock conditions
    CheckDistanceBadges();

    if (Input.GetKeyDown(KeyCode.C))
    {
        AddCoin(250);
    }
}


    void UpdateHearts()
    {
        for (int i = 0; i < heartImages.Length; i++)
        {
            if (i < currentLives)
                heartImages[i].sprite = fullHeart;
            else
                heartImages[i].sprite = emptyHeart;
        }
    }

    public void AddCoin(int amount)
    {
    coins += amount;
    coinText.text = "Coins: " + coins;
    }

    public void PauseGame()
    {
        Time.timeScale = 0;
    }

    public bool LoseLife()
    {
        currentLives--;
        UpdateHearts();

        Debug.Log("LoseLife called, lives left: " + currentLives);

        if (currentLives <= 0)
        {
            string username = PlayerPrefs.GetString("username", "Guest");

            int finalScore = score;
            string metricID = "scorepoint";

            apiSystem.Register(username, username, username, username);
            apiSystem.EnablePlayer(username);
            apiSystem.InsertPlayerActivity(username, metricID, "set", finalScore.ToString());

            Debug.Log("Final score sent to Tenenet: " + finalScore);
        }

        return currentLives <= 0;
    }

    public void GainLife()
    {
        if (currentLives < maxLives)
        {
            currentLives++;
            UpdateHearts();
            Debug.Log("Gained a life. Lives now: " + currentLives);
        }
    }

    public int GetCurrentLives()
    {
        return currentLives;
    }

    // Badge logic
    void CheckDistanceBadges()
    {
        int currentDistance = Mathf.FloorToInt(distance);
        for (int i = 0; i < distanceBadges.Count; i++)
        {
            var badge = distanceBadges[i];
            if (!badge.isUnlocked && currentDistance >= badge.distanceRequired)
            {
                badge.isUnlocked = true;
                Debug.Log(badge.badgeName);
                SaveBadgeUnlocked(i);
            }
        }
    }


    // void ShowBadgePopup(string badgeName)
    // {
    //     if (badgePopup != null && badgePopupText != null)
    //     {
    //         badgePopup.SetActive(true);
    //         badgePopupText.text = "🏅 Badge Unlocked!\n" + badgeName;
    //         Invoke("HideBadgePopup", 2f);
    //     }
    // }

    // void HideBadgePopup()
    // {
    //     if (badgePopup != null)
    //         badgePopup.SetActive(false);
    // }

    // Save unlocked badge by index
    void SaveBadgeUnlocked(int index)
    {
        PlayerPrefs.SetInt("badge_unlocked_" + index, 1);
        PlayerPrefs.Save();
    }

    // Load badge unlocked status
    void LoadBadges()
    {
        for (int i = 0; i < distanceBadges.Count; i++)
        {
            int unlocked = PlayerPrefs.GetInt("badge_unlocked_" + i, 0);
            distanceBadges[i].isUnlocked = (unlocked == 1);
        }
    }
    public float GetDistance()
    {
        return distance;
    }

}