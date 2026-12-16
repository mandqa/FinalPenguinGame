using System.Collections;
using UnityEngine;

public class BerrySpawner : MonoBehaviour
{
    [SerializeField] private GameObject berryPrefab;
    [SerializeField] private CircleCollider2D bushCircle;
    [SerializeField] private BoxCollider2D cupInside;
    [SerializeField] private Transform maskContainer;

    [SerializeField] private float popDuration = 0.3f;
    [SerializeField] private float holdTime = 1f;
    [SerializeField] private float flyDuration = 0.6f;
    [SerializeField] private float dropWidth = 0.7f;
    [SerializeField] private float dropHeight = 0.8f;

    public void SpawnBerries(int count, bool lands)
    {
        for (int i = 0; i < count; i++)
        {
            StartCoroutine(BerryRoutine(lands));
        }
    }

    private IEnumerator BerryRoutine(bool lands)
    {
        GameObject berry = Instantiate(berryPrefab, transform);
        Transform berryTransform = berry.transform;
        Rigidbody2D berryBody = berry.GetComponent<Rigidbody2D>();
        berryBody.simulated = false;

        Vector3 startScale = berryTransform.localScale;

        Vector3 bushCenter = bushCircle.bounds.center;
        float bushRadius = bushCircle.bounds.extents.x;
        Vector2 randomOffset = Random.insideUnitCircle * bushRadius;
        Vector3 popSpot = bushCenter + new Vector3(randomOffset.x, randomOffset.y, 0f);

        berryTransform.position = bushCenter;
        yield return MoveBerry(berryTransform, popSpot, startScale, popDuration);

        yield return new WaitForSeconds(holdTime - popDuration);

        Bounds cup = cupInside.bounds;
        float dropX = Random.Range(cup.center.x - cup.extents.x * dropWidth, cup.center.x + cup.extents.x * dropWidth);
        float dropY = cup.center.y + cup.extents.y * dropHeight;
        Vector3 dropSpot = new Vector3(dropX, dropY, cup.center.z);

        Vector3 endScale = Vector3.zero;

        if (lands)
        {
            float cupScale = cupInside.transform.lossyScale.x / transform.lossyScale.x;
            endScale = startScale * cupScale;
        }

        yield return MoveBerry(berryTransform, dropSpot, endScale, flyDuration);

        if (lands)
        {
            berryTransform.SetParent(maskContainer, true);
            berryBody.simulated = true;

            AudioManager.Instance.PlaySFX(AudioManager.Instance.berryCupSound);
        }
        else
        {
            Destroy(berry);
        }
    }

    private IEnumerator MoveBerry(Transform berry, Vector3 targetPos, Vector3 targetScale, float duration)
    {
        Vector3 startPos = berry.position;
        Vector3 startScale = berry.localScale;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, timer / duration);
            berry.position = Vector3.Lerp(startPos, targetPos, t);
            berry.localScale = Vector3.Lerp(startScale, targetScale, t);
            yield return null;
        }

        berry.position = targetPos;
        berry.localScale = targetScale;
    }
}