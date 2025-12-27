using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int coinCount = 0;
    public int lifeCount = 3;

    public TextMeshProUGUI coinText;
    public TextMeshProUGUI lifeText;


    void Awake()
    {
        // Singleton pattern
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        UpdateCoinUI();
        UpdateLifeUI();
    }

    public void AddCoins(int amount)
    {
        coinCount += amount;
        UpdateCoinUI();
    }

    public void AddLife()
    {
        lifeCount++;
        UpdateLifeUI();
    }

    public void LoseLife()
    {
        lifeCount--;
        UpdateLifeUI();
    }

    void UpdateCoinUI()
    {
        if (coinText != null)
            coinText.text = "Coins: " + coinCount.ToString();
    }

    void UpdateLifeUI()
    {
        if (lifeText != null)
            lifeText.text = "Lives: " + lifeCount.ToString();
    }
}