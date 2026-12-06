using UnityEngine;
using TMPro;
using Unity.Cinemachine;



public class MGTriggers : MonoBehaviour
{
    [SerializeField] GameObject EInteractPrompt;
    [SerializeField] GameObject instructionPrompt;
    
    public TMP_Text EInteractText;
    public TMP_Text InstructionText;
    
    [SerializeField] public string thisMG;

    public bool canInteract;
    
    public CinemachineCamera minigameCam;
    
    //fishing difficulty
    public float hookPowerMultiplier = 1f;
    public float hookSizeMultiplier = 1f;
    
    //bush difficulty
    public float bushSpeedMultiplier = 1f;
    
    //Ice diff
    public float iceClicksMultiplier = 1f;

    bool locked = false;

    void Update()
    {
        if (canInteract && Input.GetKeyDown(KeyCode.E))
        {
            StartMiniGame();
        }

        if (EInteractPrompt.activeInHierarchy)
        {
            instructionPrompt.SetActive(false);
        }
    }

    void StartMiniGame()
    {
        EInteractPrompt.SetActive(false);
        showInstruction();
    }

    public void ShowPrompt()
    {
        if (canInteract)
        {
            EInteractPrompt.SetActive(true);
        }
    }
    
    public void Lock()
    {
        locked = true;
        canInteract = false;
        EInteractPrompt.SetActive(false);
    }

    void showInstruction()
    {
        instructionPrompt.SetActive(true);
        if (thisMG == "Shake Bush")
        {
            InstructionText.text = "Press [Space] to Shake Bush\n[Esc] to Exit";
        }
        else if (thisMG == "Fish")
        {
            InstructionText.text = "Click to Fish\n[Esc] to Exit";
        }
        if (thisMG == "Shave Ice")
        {
            InstructionText.text = "Click to Mine\n[Esc] to Exit";
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player") && !locked)
        {
            canInteract = true;
            EInteractText.text = "Press [E] to " + thisMG;
            EInteractPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            canInteract = false;
            EInteractPrompt.SetActive(false);
        }
    }
}