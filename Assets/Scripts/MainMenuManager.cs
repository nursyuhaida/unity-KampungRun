using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public TextMeshProUGUI coinText;       // Drag CoinText TMP UI here
    public Button changeSkinButton;        // Drag ChangeSkin button here
    public SkinManager skinManager;        // Reference to your SkinManager script

    private int coinCost = 200;

    void Start()
    {
        UpdateCoinDisplay();

        // Enable/disable button based on coins
        int coins = PlayerPrefs.GetInt("TotalCoins", 0);
        changeSkinButton.interactable = coins >= coinCost;
    }

    public void OnChangeSkinButtonPressed()
    {
        int coins = PlayerPrefs.GetInt("TotalCoins", 0);

        if (coins >= coinCost)
        {
            // Deduct coins
            PlayerPrefs.SetInt("TotalCoins", coins - coinCost);
            PlayerPrefs.SetInt("SelectedSkin", 1); // Optional: store skin choice
            PlayerPrefs.Save();

            skinManager.ChangeSkin(); // Apply the new skin
            UpdateCoinDisplay();

            // Disable button if coins drop below 200
            changeSkinButton.interactable = PlayerPrefs.GetInt("TotalCoins", 0) >= coinCost;
        }
    }

    void UpdateCoinDisplay()
    {
        int currentCoins = PlayerPrefs.GetInt("TotalCoins", 0);
        coinText.text = "Coins: " + currentCoins;
    }
}
