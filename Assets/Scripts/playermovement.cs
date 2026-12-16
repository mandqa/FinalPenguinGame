using UnityEngine;
using UnityEngine.Serialization;
using Unity.Cinemachine;
using UnityEngine.Audio;

public class PlayerMovement : MonoBehaviour
{
    public float groundDist;

    private bool canMove = true;

    public LayerMask terrainLayer;
    private Rigidbody rb;
    public SpriteRenderer sr;

    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;

    [SerializeField] private Transform cam;

    [SerializeField] private Sprite defaultSprite;

    [SerializeField] private Sprite backSprite;
    [SerializeField] private Sprite deadSprite;
    [SerializeField] private Sprite[] walkFrames;

    [SerializeField] private Sprite[] backWalkFrames;
    [SerializeField] private Sprite[] sprintFrames;
    [SerializeField] private float walkFrameRate = 8f;
    [SerializeField] private float sprintFrameRate = 12f;
    
    [SerializeField] private CinemachineInputAxisController cameraInput;
    
    [SerializeField] public MGCameraViews mgCameraViews;
    private float walkTimer = 0f;
    private bool isDead = false;
    private bool lastMovedBack = false;
    private Sprite[] activeCycle;
    
    [SerializeField] AudioManager audioManager;

    int sprintSoundCount = 0;
    

    public bool CanMove => canMove;

    void Start()
    {
        sr.sprite = defaultSprite;
        rb = gameObject.GetComponent<Rigidbody>();

        if (cam == null)
        {
            cam = Camera.main.transform;
        }
    }

    void Update()
    {
        if (!canMove)
        {
            return;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        float rawX = Input.GetAxisRaw("Horizontal");
        float rawZ = Input.GetAxisRaw("Vertical");

        bool isSprinting = Input.GetKey(KeyCode.LeftShift);
        float currentSpeed = isSprinting ? sprintSpeed : walkSpeed;

        Vector3 camForward = cam.forward;
        Vector3 camRight = cam.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = (camForward * z) + (camRight * x);
        moveDir = Vector3.ClampMagnitude(moveDir, 1f);
        rb.linearVelocity = new Vector3(moveDir.x * currentSpeed, rb.linearVelocity.y, moveDir.z * currentSpeed);

        UpdateSprite(rawX, rawZ, isSprinting);
    }

    private void UpdateSprite(float rawX, float rawZ, bool isSprinting)
    {
        bool pressingMove = Mathf.Abs(rawX) > 0.1f || Mathf.Abs(rawZ) > 0.1f;

        if (!pressingMove)
        {
            sprintSoundCount = 0;
            walkTimer = 0f;
            activeCycle = null;
            sr.sprite = GetIdleSprite();
        }
        else if (isSprinting && sprintFrames.Length > 0)
        {
            sprintSoundCount++;
            if (sprintSoundCount == 1)
            {
                audioManager.audioSource.PlayOneShot(audioManager.sprintingSound);
            }
            lastMovedBack = false;
            PlayCycle(sprintFrames, sprintFrameRate);
        }
        else if (rawZ < -0.1f && backWalkFrames.Length > 0)
        {
            sprintSoundCount = 0;
            lastMovedBack = true;
            PlayCycle(backWalkFrames, walkFrameRate);
        }
        else
        {
            sprintSoundCount = 0;
            lastMovedBack = false;
            PlayCycle(walkFrames, walkFrameRate);
        }

        if (pressingMove)
        {
            if (!audioManager.audioSource.isPlaying)
            {
                audioManager.audioSource.PlayOneShot(audioManager.walkingSound);
            }
        }
    }

    private Sprite GetIdleSprite()
    {
        if (lastMovedBack && backSprite != null)
        {
            return backSprite;
        }

        return defaultSprite;
    }

    private void PlayCycle(Sprite[] frames, float frameRate)
    {
        if (frames.Length == 0)
        {
            return;
        }

        if (frames != activeCycle)
        {
            activeCycle = frames;
            walkTimer = 0f;
        }

        walkTimer += Time.deltaTime * frameRate;
        int frame = (int)walkTimer % frames.Length;
        sr.sprite = frames[frame];
    }

    public void FreezePlayer()
    {
        canMove = false;
        rb.linearVelocity = Vector3.zero;

        if (mgCameraViews.isInMinigameView)
        {
            cameraInput.enabled = false;
        }

        if (!isDead)
        {
            sr.sprite = GetIdleSprite();
        }
    }

    public void UnfreezePlayer()
    {
        canMove = true;

        if (cameraInput != null)
        {
            cameraInput.enabled = true;
        }
    }
    public void SetDead()
    {
        isDead = true;
        sr.sprite = deadSprite;
    }

    public void SetAlive()
    {
        isDead = false;
        lastMovedBack = false;
        walkTimer = 0f;
        activeCycle = null;
        sr.sprite = defaultSprite;
    }
}