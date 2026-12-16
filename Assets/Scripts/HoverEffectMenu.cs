using UnityEngine;
using UnityEngine.EventSystems;

public class HoverEffectMenu : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    //hover settings
    public float hoverScale = 1.1f;

    public float hoverRotation = 3f;

    public float smoothSpeed = 12f;
    
    //transparency settings
    public float normalAlpha = 0.5f;
    public float hoverAlpha = 1f;
    public float fadeSpeed = 8f;
    
    private Vector3 originalScale;
    private Quaternion originalRotation;

    private Vector3 targetScale;
    private Quaternion targetRotation;

    private Vector3 scaleVelocity;
    
    private CanvasGroup canvasGroup;
    private float targetAlpha;

	//hover sound effect
	public AudioClip hoverSound;
	public float hoverVolume = 0.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalScale = transform.localScale;
        originalRotation = transform.localRotation;
        
        targetScale = originalScale;
        targetRotation = originalRotation;

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        canvasGroup.alpha = normalAlpha;
        targetAlpha = normalAlpha;
    }

    // Update is called once per frame
    void Update()
    {
        transform.localScale = Vector3.SmoothDamp(transform.localScale,targetScale,ref scaleVelocity, 1/ smoothSpeed);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation,
            1f - Mathf.Exp(-smoothSpeed * Time.unscaledDeltaTime));
        canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, targetAlpha,
            1f - Mathf.Exp(-fadeSpeed * Time.unscaledDeltaTime));
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //enlarge and title when hovering
        targetScale = originalScale * hoverScale;
        targetRotation = originalRotation * Quaternion.Euler(0, 0, hoverRotation);
        
        //fade when hovered
        targetAlpha = hoverAlpha;

		//play hover sound
		if(MainMenuAudioManager.Instance != null){
		MainMenuAudioManager.Instance.PlayHoverSound(hoverSound,hoverVolume);
		}
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //return to original apperance
        targetScale = originalScale;
        targetRotation = originalRotation;

        //fade when not hovered
        targetAlpha = normalAlpha;
    }
}
