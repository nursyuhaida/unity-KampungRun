using UnityEngine;
using UnityEngine.UI;

public class MusicToggle : MonoBehaviour
{
    public GameObject soundOnIcon;
    public GameObject soundOffIcon;
    public AudioSource bgMusic;

    private bool isMusicOn = true;

    public void ToggleSound()
    {
        isMusicOn = !isMusicOn;

        soundOnIcon.SetActive(isMusicOn);
        soundOffIcon.SetActive(!isMusicOn);

        if (isMusicOn)
            bgMusic.Play();
        else
            bgMusic.Pause();  // or bgMusic.Stop();
    }
}
