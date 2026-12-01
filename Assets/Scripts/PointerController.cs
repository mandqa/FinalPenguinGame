using UnityEngine;
using TMPro;

public class PointerController : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    
    public RectTransform safeZone;
    public RectTransform yellowZone;
    public RectTransform redZone;

    public GameObject tempShadow;
    public Transform Canvas;
    
    public float moveSpeed = 100f;

    private float direction = 1f;
    private RectTransform pointerTransform;
    private Vector3 targetPosition;

    public int comboCounter;

    GameObject currentShadow;
    
    [SerializeField] private StatusBarManager statusBarManager;
    [SerializeField] GameObject bushUI;
    
    public bool endBush = false;

    public TMP_Text comboText;
    
    void Start()
    {
        pointerTransform = GetComponent<RectTransform>();
        targetPosition = pointB.position;
        comboCounter = 0;
        comboText.text = "Combo: " + comboCounter + "!";

    }

    public void StartQTE()
    {
        bushUI.SetActive(true);
    }

    void Update()
    {
        if (endBush != true)
        {
            pointerTransform.position =
                Vector3.MoveTowards(pointerTransform.position, targetPosition, moveSpeed * Time.deltaTime);

            if (Vector3.Distance(pointerTransform.position, pointA.position) < 0.1f)
            {
                targetPosition = pointB.position;
                direction = 1f;
            }
            else if (Vector3.Distance(pointerTransform.position, pointB.position) < 0.1f)
            {
                targetPosition = pointA.position;
                direction = -1f;
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                ShowTempShadow();
                CheckSuccess();
            }
            
            comboText.text = "Combo: " + comboCounter + "!";

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                endBush = true;
                bushUI.SetActive(false);
                if (currentShadow != null)
                {
                    Destroy(currentShadow);
                }
            }
        }
    }

    void ShowTempShadow()
    {
        if (currentShadow != null)
        {
            Destroy(currentShadow);
        }
        
        currentShadow = Instantiate(tempShadow, Canvas);
        RectTransform shadowTransform = currentShadow.GetComponent<RectTransform>();
        shadowTransform.position = pointerTransform.position;
    }

    void CheckSuccess()
    {
        if(RectTransformUtility.RectangleContainsScreenPoint(safeZone, pointerTransform.position, null))
        {
            Debug.Log("Green!");
            if(moveSpeed < 600f)
            {
                moveSpeed += 50f;
            }
            comboCounter++;
            statusBarManager.HealSugar(3f*comboCounter);
            
        }
        else if(RectTransformUtility.RectangleContainsScreenPoint(yellowZone, pointerTransform.position, null))
        {
            Debug.Log("Yellow!");
            comboCounter = 0;
            statusBarManager.HealSugar(2f);
        }
        else if (RectTransformUtility.RectangleContainsScreenPoint(redZone, pointerTransform.position, null))
        {
            Debug.Log("Red!");
            comboCounter = 0;
            statusBarManager.HealSugar(1f);
        }
        else
        {
            Debug.Log("Fail!");
            comboCounter = 0;
        }
    }
}
