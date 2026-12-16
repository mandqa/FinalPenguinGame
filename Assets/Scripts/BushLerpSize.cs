using UnityEngine;

public class BushLerpSize : MonoBehaviour
{
    public float lerpSpeed = 8f; 
    public float greenMultiplier = 1.5f;
    public float yellowMultiplier = 1.3f;
    public float redMultiplier = 1.1f;

    [SerializeField] private PointerController pointerController;

    private Vector3 originalScale;
    private Vector3 startScale;
    private Vector3 biggestScale;
    
    private float lerpProgress = 1f;
    private bool isExpanding = false;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        CheckInput();
        LerpBush();
    }

    void CheckInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.bushShakeSound);
            float sizeMultiplier = GetCurrentMultiplier();
            startScale = transform.localScale; 
            biggestScale = originalScale * sizeMultiplier;
            
            lerpProgress = 0f;
            isExpanding = true;
        }
    }

    void LerpBush()
    {
        if (lerpProgress >= 1f && !isExpanding) return;

        lerpProgress += Time.deltaTime * lerpSpeed;
        float t = Mathf.Clamp01(lerpProgress);

        if (isExpanding)
        {
            transform.localScale = Vector3.Lerp(startScale, biggestScale, t);

            if (lerpProgress >= 1f)
            {
                isExpanding = false;
                lerpProgress = 0f;
            }
        }
        else
        {
            transform.localScale = Vector3.Lerp(biggestScale, originalScale, t);
        }
    }

    float GetCurrentMultiplier()
    {
        if (pointerController.whichColor == "Green") return greenMultiplier;
        if (pointerController.whichColor == "Yellow") return yellowMultiplier;
        if (pointerController.whichColor == "Red") return redMultiplier;
        
        return 1f;
    }
}
