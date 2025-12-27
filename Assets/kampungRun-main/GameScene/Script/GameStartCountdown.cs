using UnityEngine;
using TMPro;
using System.Collections;

public class GameStartCountdown : MonoBehaviour
{
    public TextMeshProUGUI countdownText;
    public MonoBehaviour playerMovement;  // drag your PlayerMovement script here
    public Animator playerAnimator;       // drag your player Animator here

    void Start()
    {
        // Freeze player
        playerMovement.enabled = false;
        if (playerAnimator != null)
            playerAnimator.speed = 0f;

        StartCoroutine(CountdownRoutine());
    }

    IEnumerator CountdownRoutine()
    {
        countdownText.gameObject.SetActive(true);

        int count = 3;
        while (count > 0)
        {
            countdownText.text = count.ToString();
            yield return new WaitForSeconds(1f);
            count--;
        }

        countdownText.text = "GO!";
        yield return new WaitForSeconds(0.5f);

        countdownText.gameObject.SetActive(false);

        // Start player and animation
        playerMovement.enabled = true;
        if (playerAnimator != null)
            playerAnimator.speed = 1f;
    }
}
