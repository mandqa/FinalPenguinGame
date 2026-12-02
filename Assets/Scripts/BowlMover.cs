using System.Collections;
using UnityEngine;

public class BowlMover : MonoBehaviour
{
    [SerializeField] private Transform gamePosition;
    [SerializeField] private Transform statusPosition;
    [SerializeField] private Transform maskContainer;
    [SerializeField] private float moveDuration = 0.6f;

    private Coroutine moveRoutine;

    private void Start()
    {
        transform.position = statusPosition.position;
        transform.localScale = statusPosition.localScale;
    }

    public void MoveToGame()
    {
        StartMove(gamePosition);
    }

    public void MoveToStatus()
    {
        StartMove(statusPosition);
    }

    public void ClearContents()
    {
        for (int i = maskContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(maskContainer.GetChild(i).gameObject);
        }
    }

    private void StartMove(Transform target)
    {
        if (moveRoutine != null)
        {
            StopCoroutine(moveRoutine);
        }

        moveRoutine = StartCoroutine(MoveTo(target));
    }

    private IEnumerator MoveTo(Transform target)
    {
        SetPhysics(false);

        Vector3 startPos = transform.position;
        Vector3 startScale = transform.localScale;
        float timer = 0f;

        while (timer < moveDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, timer / moveDuration);
            transform.position = Vector3.Lerp(startPos, target.position, t);
            transform.localScale = Vector3.Lerp(startScale, target.localScale, t);
            yield return null;
        }

        transform.position = target.position;
        transform.localScale = target.localScale;
        SetPhysics(true);
        moveRoutine = null;
    }

    private void SetPhysics(bool on)
    {
        foreach (Rigidbody2D body in maskContainer.GetComponentsInChildren<Rigidbody2D>())
        {
            body.simulated = on;
        }
    }
}