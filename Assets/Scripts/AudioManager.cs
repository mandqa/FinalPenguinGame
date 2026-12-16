using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    //audio sources
    public AudioSource audioSource;

    public AudioSource gameplayMusicSource;
    public AudioSource fishingMusicSource;
    
    //music settings

    public bool musicOn = true;
    public bool soundOn = true;
    
    //minigame sounds
    public AudioClip iceShavingSound;
    public AudioClip snowWalkSound;
    public AudioClip bushShakeSound;
    public AudioClip berryCupSound;
    public AudioClip boatProgressSound;

    public AudioClip walkingSound;
    public AudioClip sprintingSound;
    
    private void Awake()
    {
        Instance = this;
        if(audioSource == null)
        audioSource = GetComponent<AudioSource>();
    }
    public void Start()
    {
        audioSource.mute = !soundOn;
        if (fishingMusicSource != null)
            fishingMusicSource.mute = !soundOn;
        gameplayMusicSource.mute = !musicOn;

        PlayGamePlayMusic();
    }

    public void ToggleMusic()
    {
        musicOn = !musicOn;
        gameplayMusicSource.mute = !musicOn;
    }

    public void ToggleSound()
    {
        soundOn = !soundOn;
        audioSource.mute = !soundOn;

        if (fishingMusicSource != null)
            fishingMusicSource.mute = !soundOn;
    }
    public void PlayGamePlayMusic()
    {
        if (!gameplayMusicSource.isPlaying)
        {
            gameplayMusicSource.Play();
        }
    }
    
    //sound effects
    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (soundOn && clip != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
    }
    //fishing reel sound
    public void SetFishingReel(bool playing)
    {
        if (fishingMusicSource == null)
            return;
        if (playing && soundOn)
        {
            if (!fishingMusicSource.isPlaying)
            {
                fishingMusicSource.loop = true;
                fishingMusicSource.Play();
            }
        }
        else
        {
            fishingMusicSource.Stop();
        }
    }
    
    
}
