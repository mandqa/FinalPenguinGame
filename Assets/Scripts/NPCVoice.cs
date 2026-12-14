using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class NPCVoice : MonoBehaviour
{
    [SerializeField] private AudioClip[] clips;

    private AudioSource audioSource;
    private int clipIndex = 0;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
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
    }
}