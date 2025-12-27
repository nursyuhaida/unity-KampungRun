using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SimpleAchievements : MonoBehaviour
{
    [System.Serializable]
    public class BadgeUI
    {
        public Image badgeImage;
        public TextMeshProUGUI badgeText;
        public string badgeName;          // Shown when unlocked
        public string lockedMessage;      // Shown when locked (NEW)
        public int badgeIndex;
        public Sprite badgeSprite;
    }

    public BadgeUI[] badges;

    void Start()
    {
        DisplayBadges();
    }

    void DisplayBadges()
    {
        foreach (var badge in badges)
        {
            int unlocked = PlayerPrefs.GetInt("badge_unlocked_" + badge.badgeIndex, 0);
            bool isUnlocked = unlocked == 1;

            if (isUnlocked)
            {
                badge.badgeImage.gameObject.SetActive(true);
                badge.badgeImage.sprite = badge.badgeSprite;
                badge.badgeText.text = badge.badgeName;
            }
            else
            {
                badge.badgeImage.gameObject.SetActive(false); // Hide image if locked
                badge.badgeText.text = badge.lockedMessage;   // Show custom locked message
            }
        }
    }
}
