using UnityEngine;

public class NPCSpriteManager : MonoBehaviour
{
    public Sprite defaultSprite;
    public Sprite happyPassSprite;
    public Sprite disappointedSprite;
    public Sprite sadSprite;
    public Sprite smugSprite;
    public Sprite firstInteractionSprite;
    private Sprite currentSprite;
    
    private SpriteRenderer spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentSprite = defaultSprite;
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = currentSprite;
    }

    void Update()
    {
        updateSprite();
    }

    public void setSprite(Sprite sprite)
    {
        currentSprite = sprite;
    }

    void updateSprite()
    {
        spriteRenderer.sprite = currentSprite;
    }
}
