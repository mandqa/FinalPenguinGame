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

    //private float direction = 1f;
    private RectTransform pointerTransform;
    private Vector3 targetPosition;

    public int comboCounter;

    GameObject currentShadow;
    
    [SerializeField] private StatusBarManager statusBarManager;
    [SerializeField] GameObject bushUI;
    
    public bool endBush = false;

    public TMP_Text comboText;

    float startMoveSpeed;
    
    [SerializeField] private BerrySpawner berrySpawner;

    public string whichColor = "";
    
    void Start()
    {
        pointerTransform = GetComponent<RectTransform>();
        targetPosition = pointB.position;
        comboCounter = 0;
        comboText.text = "Combo: " + comboCounter + "!";

    }

    void Awake()
    {
        startMoveSpeed = moveSpeed;
    }

    public void StartQTE(float speedMultiplier)
    {
        bushUI.SetActive(true);
        endBush = false;
        comboCounter = 0;
        moveSpeed = startMoveSpeed * speedMultiplier;
    }

    void Update()
    {
        if (endBush != true)
        {
            pointerTransform.position = Vector3.MoveTowards(pointerTransform.position, targetPosition, moveSpeed * Time.deltaTime);

            if (Vector3.Distance(pointerTransform.position, pointA.position) < 0.1f)
            {
                targetPosition = pointB.position;
                //direction = 1f;
            }
            else if (Vector3.Distance(pointerTransform.position, pointB.position) < 0.1f)
            {
                targetPosition = pointA.position;
                //direction = -1f;
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                ShowTempShadow();
                CheckSuccess();
            }
            
            comboText.text = "Combo: " + comboCounter + "!";
        }
    }

    void GainSugar(float sugar, int berries)
    {
        bool fits = statusBarManager.sugar < statusBarManager.maxSugar;

        statusBarManager.HealSugar(sugar);
        berrySpawner.SpawnBerries(berries, fits);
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
            //Debug.Log("Green!");
            whichColor = "Green";
            if(moveSpeed < 800f)
            {
                moveSpeed += 100;
            }
            comboCounter++;
            GainSugar(5f*comboCounter,3);
            
        }
        else if(RectTransformUtility.RectangleContainsScreenPoint(yellowZone, pointerTransform.position, null))
        {
            //Debug.Log("Yellow!");
            whichColor =  "Yellow";
            comboCounter = 0;
            GainSugar(3f,2);
        }
        else if (RectTransformUtility.RectangleContainsScreenPoint(redZone, pointerTransform.position, null))
        {
            //Debug.Log("Red!");
            whichColor = "Red";
            comboCounter = 0;
            GainSugar(1f,1);
        }
        else
        {
            //Debug.Log("Fail!");
            comboCounter = 0;
        }
    }
    
    public void ForceEnd()
    {
        endBush = true;
        bushUI.SetActive(false);

        if (currentShadow != null)
        {
            Destroy(currentShadow);
        }
    }
}
