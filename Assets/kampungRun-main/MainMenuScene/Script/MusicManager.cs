using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;
    private AudioSource audioSource;

    void Awake()
    {
        // Singleton pattern
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        SceneManager.sceneLoaded += OnSceneLoaded;

        // Restore saved state
        if (PlayerPrefs.GetInt("Music", 1) == 1)
            audioSource.Play();
        else
            audioSource.Stop();
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // No music control on scene load anymore
    }

    public void ToggleMusic()
    {
        bool isMusicOn = PlayerPrefs.GetInt("Music", 1) == 1;
        isMusicOn = !isMusicOn; // Toggle the state

        if (isMusicOn)
        {
            if (!audioSource.isPlaying)
                audioSource.Play(); // Start or resume music
            PlayerPrefs.SetInt("Music", 1);
        }
        else
        {
            audioSource.Stop(); // Stop music completely
            PlayerPrefs.SetInt("Music", 0);
        }

        PlayerPrefs.Save();
    }

    public bool IsMusicOn()
    {
        return PlayerPrefs.GetInt("Music", 1) == 1;
    }
}
