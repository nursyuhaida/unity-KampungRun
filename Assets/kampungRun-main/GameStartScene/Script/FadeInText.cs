using TMPro;
using UnityEngine;
using System.Collections;

public class FadeInText : MonoBehaviour
{
    public TextMeshProUGUI tmpText;
    public float duration = 2f;

    void Start()
    {
        tmpText.alpha = 0;
        StartCoroutine(FadeText());
    }

    IEnumerator FadeText()
    {
        float elapsed = 0;
        while (elapsed < duration)
        {
            tmpText.alpha = Mathf.Lerp(0, 1, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        tmpText.alpha = 1;
    }
}
