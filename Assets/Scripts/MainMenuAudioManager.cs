using UnityEngine;
using UnityEngine.Video;

public class MainMenuAudioManager : MonoBehaviour
{
    public static MainMenuAudioManager Instance;
    public VideoPlayer videoPlayer;

    public AudioSource sfxSource;
    public AudioClip clickSound;

    public bool musicOn = true;

    public bool soundOn = true;

    public void ToggleMusic()
    {
        musicOn = !musicOn;
        videoPlayer.SetDirectAudioMute(0,!musicOn);
    }

    public void ToggleSound()
    {
        soundOn = !soundOn;
        sfxSource.mute = !soundOn;
    }

    public void PlayHoverSound(AudioClip clip, float volume)
    {
        if (soundOn && clip != null)
        {
            sfxSource.PlayOneShot(clip, volume);
        }
    }

    public void PlayClickSound()
    {
        if (soundOn && clickSound != null)
        {
            sfxSource.PlayOneShot(clickSound);
        }
    }
    public void Awake()
    {
        Instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        videoPlayer.SetDirectAudioMute(0, !musicOn);
        sfxSource.mute = !soundOn;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
