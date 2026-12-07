using UnityEngine;
using System.Collections;
using UnityEngine.Events;
using UnityEngine.UI;

public class BoatProgress : MonoBehaviour
{
    [SerializeField] private Image[] pieces;
    [SerializeField] private CanvasGroup popupGroup;
    [SerializeField] private UnityEvent allPartObtained;
    
    [SerializeField] private float dimAlpha = 0.3f;
    [SerializeField] private float fadeTime = 0.5f;
    [SerializeField] private float holdTime = 2f;
    
    public int partsObtained = 0;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        popupGroup.alpha = 0f;
    }

    public void ObtainPart()
    {
        if (partsObtained >= pieces.Length)
        {
            return;
        }

        int newIndex = partsObtained;
        partsObtained++;
        StartCoroutine(ShowPopup(newIndex));
    }

    private IEnumerator ShowPopup(int newIndex)
    {
        for (int i = 0; i < pieces.Length; i++)
        {
            if (i < newIndex)
            {
                SetAlpha(pieces[i], 1f);
            }
            else
            {
                
                SetAlpha(pieces[i], dimAlpha);
                
            }
        }

        yield return FadeGroup(0f, 1f);
        yield return new WaitForSeconds(0.5f);
        yield return FadePiece(pieces[newIndex], dimAlpha, 1f);
        yield return new WaitForSeconds(holdTime);
        yield return FadeGroup(1f, 0f);

        if (newIndex == pieces.Length - 1)
        {
            allPartObtained.Invoke();
        }
    }

    private IEnumerator FadeGroup(float from, float to)
    {
        float timer = 0f;

        while (timer < fadeTime)
        {
            timer += Time.deltaTime;
            popupGroup.alpha = Mathf.Lerp(from, to, timer / fadeTime);
            yield return null;
        }

        popupGroup.alpha = to;
    }

    private IEnumerator FadePiece(Image piece, float from, float to)
    {
        float timer = 0f;

        while (timer < fadeTime)
        {
            timer += Time.deltaTime;
            SetAlpha(piece, Mathf.Lerp(from, to, timer / fadeTime));
            yield return null;
        }

        SetAlpha(piece, to);
    }

    private void SetAlpha(Image image, float alpha)
    {
        Color c = image.color;
        c.a = alpha;
        image.color = c;
    }
}