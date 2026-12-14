using UnityEngine;
using System.Collections;
using UnityEngine.Events;

public class WhiteFadeIn : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float fadeDuration = 2f;

    public bool active = false;

    [SerializeField] public GameObject fadeExitPanel;
    [SerializeField] private PlayerMovement playerMovement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fadeExitPanel.SetActive(active);
    }

    IEnumerator FadeIn()
    {
        playerMovement.FreezePlayer();
        float timer = 0f;
        canvasGroup.alpha = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        if (active)
        {
            StartCoroutine(FadeIn());
        }
    }
}