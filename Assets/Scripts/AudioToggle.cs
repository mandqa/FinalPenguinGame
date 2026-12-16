using UnityEngine;
using UnityEngine.UI;

public class AudioToggle : MonoBehaviour
{
    public Image buttonImage;

    public Sprite onSprite;

    public Sprite offSprite;

    public bool isMusicButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateSprite();
    }

    public void Toggle()
    {
        MainMenuAudioManager.Instance.PlayClickSound();
        if (isMusicButton)
        {
            MainMenuAudioManager.Instance.ToggleMusic();
        }
        else
        {
            MainMenuAudioManager.Instance.ToggleSound();
        }

        UpdateSprite();
    }

    void UpdateSprite()
    {
        bool isOn = isMusicButton ? MainMenuAudioManager.Instance.musicOn : MainMenuAudioManager.Instance.soundOn;
        buttonImage.sprite = isOn ? onSprite : offSprite;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
