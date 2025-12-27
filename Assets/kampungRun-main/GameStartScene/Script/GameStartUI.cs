using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameStartUI : MonoBehaviour
{
    public float delay = 3f;

    void Start()
    {
        StartCoroutine(LoadAfterDelay());
    }

    IEnumerator LoadAfterDelay()
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene("MainMenu");
    }
}
