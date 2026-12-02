using UnityEngine;
using UnityEngine.UI;

public class ScrollerUI : MonoBehaviour
{
    [SerializeField] private RawImage _img;

    [SerializeField] private float x = 0.1f;
    [SerializeField] private float y = 0f;

    void Update()
    {
        _img.uvRect = new Rect(
            _img.uvRect.position + new Vector2(x, y) * Time.deltaTime,
            _img.uvRect.size
        );
    }
}
