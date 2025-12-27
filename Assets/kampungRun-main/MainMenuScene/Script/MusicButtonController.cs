using UnityEngine;

public class MusicButtonController : MonoBehaviour
{
    public GameObject musicOnIcon;
    public GameObject musicOffIcon;

    private void Start()
    {
        UpdateIcons();
    }

    public void ToggleMusic()
    {
        MusicManager.instance.ToggleMusic();
        UpdateIcons();
    }

    private void UpdateIcons()
    {
        bool isOn = MusicManager.instance.IsMusicOn();
        musicOnIcon.SetActive(isOn);
        musicOffIcon.SetActive(!isOn);
    }
}
