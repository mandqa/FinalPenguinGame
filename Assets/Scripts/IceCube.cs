using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class IceCube : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private GameObject iceMiniGameUI;
    [SerializeField] private bool regrowAfterBreak = false;
    public bool endIce;

    [SerializeField] private IceParticle particlePrefab;
    [SerializeField] private RectTransform particleParent;

    [SerializeField] private int minParticles = 3;
    [SerializeField] private int maxParticles = 5;

    [SerializeField] private int clicksToBreak = 10;
    [SerializeField] private float shrinkDuration = 0.15f;
    [SerializeField] private float regrowDuration = 3f;

    [SerializeField, Range(0f, 0.5f)] private float regrowStartScale = 0.1f;
    
    [SerializeField] private BowlMover DaBowl;
    [SerializeField] private float endDelay = 1f;

    private Vector3 baseScale;
    private int clicks;
    private bool canClick = true;
    private Coroutine scaleRoutine;

    int baseClicksToBreak;
    
    [SerializeField] private float spawnSpread = 25f;
    
    private void Awake()
    {
        baseScale = transform.localScale;
        baseClicksToBreak = clicksToBreak;
    }

    public void StartIce(float clicksMultiplier)
    {
        DaBowl.MoveToGame();
        iceMiniGameUI.SetActive(true);

        clicksToBreak = Mathf.Max(1, Mathf.RoundToInt(baseClicksToBreak * clicksMultiplier));

        if (scaleRoutine != null)
        {
            StopCoroutine(scaleRoutine);
            scaleRoutine = null;
        }

        transform.localScale = baseScale;
        clicks = 0;
        canClick = true;
        endIce = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!canClick)
        {
            return;
        }

        SpawnParticles(eventData);

        clicks++;

        if (clicks >= clicksToBreak)
        {
            canClick = false;
			AudioManager.Instance.PlaySFX(AudioManager.Instance.iceShavingSound);

            if (regrowAfterBreak)
            {
                StartScale(BreakAndRegrow());
            }
            else
            {
                StartScale(BreakAndEnd());
            }
        }
        else
        {
            float targetFactor = 1f - (float)clicks / clicksToBreak;
            StartScale(ScaleTo(targetFactor, shrinkDuration));
        }
    }

    private void SpawnParticles(PointerEventData eventData)
    {
		AudioManager.Instance.PlaySFX(AudioManager.Instance.iceShavingSound);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(particleParent, eventData.position, eventData.pressEventCamera, out Vector2 localPoint);

        float scale = particleParent.lossyScale.x;

        Vector3[] corners = new Vector3[4];
        particleParent.GetWorldCorners(corners);
        float killY = corners[0].y - 100f * scale;

        int count = Random.Range(minParticles, maxParticles + 1);
        float startAngle = Random.Range(0f, 360f);

        for (int i = 0; i < count; i++)
        {
            float angle = (startAngle + (360f / count) * i) * Mathf.Deg2Rad;
            float distance = spawnSpread * Random.Range(0.6f, 1f);
            Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;

            IceParticle p = Instantiate(particlePrefab, particleParent);
            p.killY = killY;

            p.GetComponent<RectTransform>().anchoredPosition = localPoint + offset;
        }
    }

    private void StartScale(IEnumerator routine)
    {
        if (scaleRoutine != null)
        {
            StopCoroutine(scaleRoutine);
        }

        scaleRoutine = StartCoroutine(routine);
    }

    private IEnumerator ScaleTo(float factor, float duration)
    {
        Vector3 from = transform.localScale;
        Vector3 to = baseScale * factor;

        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            transform.localScale = Vector3.Lerp(from, to, t / duration);
            yield return null;
        }

        transform.localScale = to;
    }

    private IEnumerator BreakAndEnd()
    {

        yield return ScaleTo(0f, shrinkDuration);
        yield return new WaitForSeconds(endDelay);

        scaleRoutine = null;
        endIce = true;
        DaBowl.MoveToStatus();
        iceMiniGameUI.SetActive(false);
    }

    private IEnumerator BreakAndRegrow()
    {
        yield return ScaleTo(0f, shrinkDuration);

        Vector3 from = baseScale * regrowStartScale;
        Vector3 to = baseScale;

        for (float t = 0f; t < regrowDuration; t += Time.deltaTime)
        {
            transform.localScale = Vector3.Lerp(from, to, t / regrowDuration);
            yield return null;
        }

        transform.localScale = to;
        clicks = 0;
        canClick = true;
        scaleRoutine = null;
    }
    
    public void ForceEnd()
    {
        if (scaleRoutine != null)
        {
            StopCoroutine(scaleRoutine);
            scaleRoutine = null;
        }

        canClick = false;

        foreach (IceParticle p in particleParent.GetComponentsInChildren<IceParticle>())
        {
            if (!p.inCup)
            {
                Destroy(p.gameObject);
            }
        }

        endIce = true;
        DaBowl.MoveToStatus();
        iceMiniGameUI.SetActive(false);
    }
}