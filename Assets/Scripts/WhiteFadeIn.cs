using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WhiteFadeIn : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float fadeDuration = 2f;
    public GameObject fadeExitPanel;

    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private bool startWhite = false;

    private void Start()
    {
        if (startWhite)
        {
            StartCoroutine(FadeFromWhite());
        }
        else
        {
            canvasGroup.alpha = 0f;
            fadeExitPanel.SetActive(false);
        }
    }

    public void FreezePlayerNow()
    {
        if (playerMovement != null)
        {
            playerMovement.FreezePlayer();
        }
    }

    public void PlayAndLoad(string sceneName)
    {
        StartCoroutine(FadeToWhiteThenLoad(sceneName));
    }

    private IEnumerator FadeToWhiteThenLoad(string sceneName)
    {
        FreezePlayerNow();
        fadeExitPanel.SetActive(true);
        yield return Fade(0f, 1f);

        if (!string.IsNullOrEmpty(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    private IEnumerator FadeFromWhite()
    {
        fadeExitPanel.SetActive(true);
        canvasGroup.alpha = 1f;
        yield return Fade(1f, 0f);
        fadeExitPanel.SetActive(false);
    }

    private IEnumerator Fade(float from, float to)
    {
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(from, to, timer / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = to;
    }
}