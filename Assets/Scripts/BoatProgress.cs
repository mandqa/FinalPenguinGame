using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BoatProgress : MonoBehaviour
{
    [SerializeField] private Image[] pieces;
    [SerializeField] private Transform boat;
    [SerializeField] private CanvasGroup boatGroup;
    [SerializeField] private CanvasGroup dimGroup;
    [SerializeField] private Transform bigAnchor;
    [SerializeField] private Transform miniAnchor;
    [SerializeField] private UnityEvent allPartObtained;

    [SerializeField] private float dimAlpha = 0.3f;
    [SerializeField] private float fadeTime = 0.5f;
    [SerializeField] private float moveTime = 0.7f;
    [SerializeField] private float holdTime = 2f;

    [SerializeField] WhiteFadeIn fadeIn;
    [SerializeField] int partsToFinish = 3;
    [SerializeField] string nextSceneName = "";

    public int partsObtained = 0;

    private bool hudAllowed = true;
    private bool animating = false;

    bool avalancheHidden = false;
    
    [SerializeField] private float finalHoldTime = 1.5f;

    private void Start()
    {
        dimGroup.alpha = 0f;
        boatGroup.alpha = 0f;
        SetPieceAlphas(0);
        PlaceAtMini();
    }

    private void Update()
    {
        if (!animating)
        {
            PlaceAtMini();
        }
    }

    public void ObtainPart()
    {
        if (partsObtained >= pieces.Length)
        {
            return;
        }

        int newIndex = partsObtained;
        partsObtained++;
        AudioManager.Instance.PlaySFX(AudioManager.Instance.boatProgressSound);
        StartCoroutine(ShowPopup(newIndex));
    }

    public void SetMiniVisible(bool visible)
    {
        hudAllowed = visible;
        UpdateBoatVisibility();
    }

    private void UpdateBoatVisibility()
    {
        if (animating)
        {
            return;
        }

        if (hudAllowed && partsObtained > 0 && !avalancheHidden)
        {
            boatGroup.alpha = 1f;
        }
        else
        {
            boatGroup.alpha = 0f;
        }
    }

    private IEnumerator ShowPopup(int newIndex)
    {
        animating = true;
        SetPieceAlphas(newIndex);

        if (partsObtained >= partsToFinish)
        {
            fadeIn.FreezePlayerNow();
        }

        if (newIndex == 0)
        {
            boat.position = bigAnchor.position;
            boat.localScale = bigAnchor.localScale;
            StartCoroutine(FadeGroup(dimGroup, 0f, 1f));
            yield return FadeGroup(boatGroup, 0f, 1f);
        }
        else
        {
            boatGroup.alpha = 1f;
            StartCoroutine(FadeGroup(dimGroup, 0f, 1f));
            yield return MoveBoat(bigAnchor);
        }

        yield return new WaitForSeconds(0.5f);
        yield return FadePiece(pieces[newIndex], dimAlpha, 1f);

        if (partsObtained >= partsToFinish)
        {
            allPartObtained.Invoke();
            yield return new WaitForSeconds(finalHoldTime);
            fadeIn.PlayAndLoad(nextSceneName);
            yield break;
        }

        yield return new WaitForSeconds(holdTime);

        StartCoroutine(FadeGroup(dimGroup, 1f, 0f));
        yield return MoveBoat(miniAnchor);

        animating = false;
        UpdateBoatVisibility();

        animating = false;
        UpdateBoatVisibility();

        if (newIndex == pieces.Length - 1)
        {
            allPartObtained.Invoke();
        }
    }

    private void LoadNextScene()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    private void PlaceAtMini()
    {
        boat.position = miniAnchor.position;
        boat.localScale = miniAnchor.localScale;
    }

    private void SetPieceAlphas(int obtainedCount)
    {
        for (int i = 0; i < pieces.Length; i++)
        {
            if (i < obtainedCount)
            {
                SetAlpha(pieces[i], 1f);
            }
            else
            {
                SetAlpha(pieces[i], dimAlpha);
            }
        }
    }

    private IEnumerator MoveBoat(Transform target)
    {
        Vector3 startPos = boat.position;
        Vector3 startScale = boat.localScale;
        float timer = 0f;

        while (timer < moveTime)
        {
            timer += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, timer / moveTime);
            boat.position = Vector3.Lerp(startPos, target.position, t);
            boat.localScale = Vector3.Lerp(startScale, target.localScale, t);
            yield return null;
        }

        boat.position = target.position;
        boat.localScale = target.localScale;
    }

    private IEnumerator FadeGroup(CanvasGroup group, float from, float to)
    {
        float timer = 0f;

        while (timer < fadeTime)
        {
            timer += Time.deltaTime;
            group.alpha = Mathf.Lerp(from, to, timer / fadeTime);
            yield return null;
        }

        group.alpha = to;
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
    
    public void HideForAvalanche()
    {
        avalancheHidden = true;
        UpdateBoatVisibility();
    }

    public void ShowAfterLimbo()
    {
        avalancheHidden = false;
        UpdateBoatVisibility();
    }
}