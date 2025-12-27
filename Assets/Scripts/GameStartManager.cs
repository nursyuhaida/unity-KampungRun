using UnityEngine;

public class GameStartManager : MonoBehaviour
{
    void Start()
    {
        PlayerPrefs.DeleteAll();     // ❌ Delete all saved keys (coins, skins, etc.)
        PlayerPrefs.Save();          // ✅ Make sure changes are written to disk
        Debug.Log("PlayerPrefs cleared at GameStart scene.");
    }
}
