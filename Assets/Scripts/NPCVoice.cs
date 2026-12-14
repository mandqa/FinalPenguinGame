using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class NPCVoice : MonoBehaviour
{
    [SerializeField] private AudioClip[] clips;

    [Header("Sprite Bounce Settings")]
    [SerializeField] private Transform spriteTransform; 
    [SerializeField] private float bounceScaleY = 1.2f;
    [SerializeField] private float bounceDuration = 0.1f; 

    private AudioSource audioSource;
    private int clipIndex = 0;
    private Vector3 originalScale;
    private Coroutine bounceCoroutine;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;


        if (spriteTransform == null)
        {
            spriteTransform = transform;
        }

        originalScale = spriteTransform.localScale;
    }

    public void PlayNext()
    {
        Debug.Log("bleep " + clipIndex);

        if (clips.Length == 0)
        {
            return;
        }

        audioSource.pitch = Random.Range(0.95f, 1.05f);
        audioSource.PlayOneShot(clips[Random.Range(0, clips.Length)]);
        clipIndex = (clipIndex + 1) % clips.Length;

        if (bounceCoroutine != null)
        {
            StopCoroutine(bounceCoroutine);
        }
        bounceCoroutine = StartCoroutine(BounceSprite());
    }

    private IEnumerator BounceSprite()
    {
        float halfDuration = bounceDuration / 2f;
        float startY = spriteTransform.localScale.y;
        float targetY = originalScale.y * bounceScaleY;

        float elapsed = 0f;
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float newY = Mathf.Lerp(startY, targetY, elapsed / halfDuration);
            spriteTransform.localScale = new Vector3(originalScale.x, newY, originalScale.z);
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float newY = Mathf.Lerp(targetY, originalScale.y, elapsed / halfDuration);
            spriteTransform.localScale = new Vector3(originalScale.x, newY, originalScale.z);
            yield return null;
        }

        spriteTransform.localScale = originalScale;
        bounceCoroutine = null;
    }
}