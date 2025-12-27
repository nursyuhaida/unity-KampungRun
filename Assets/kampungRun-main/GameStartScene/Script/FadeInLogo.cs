using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeInLogo : MonoBehaviour
{
    public CanvasGroup canvasGroup;  // Reference to the CanvasGroup of the logo
    public float fadeDuration = 2f;  // Duration of the fade

    void Start()
    {
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        float time = 0f;
        while (time < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, time / fadeDuration);
            time += Time.deltaTime;
            yield return null;
        }
        canvasGroup.alpha = 1f; // Ensure it's fully visible
    }
}
