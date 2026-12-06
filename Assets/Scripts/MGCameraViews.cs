using UnityEngine;
using Unity.Cinemachine;

public class MGCameraViews : MonoBehaviour
{
    public CinemachineCamera playerCam;
    //public CinemachineCamera[] minigameCams;
    
    //triggers for rat
    /*public MGTriggers fishTriggerRat;
    public MGTriggers bushTriggerRat;
    public MGTriggers iceTriggerRat;
    //triggers for seal
    public MGTriggers fishTriggerSeal;
    public MGTriggers bushTriggerSeal;
    public MGTriggers iceTriggerSeal;
    //triggers for polar bear
    public MGTriggers fishTriggerBear;
    public MGTriggers bushTriggerBear;
    public MGTriggers iceTriggerBear;*/
    
    [SerializeField] FishingMiniGame fmg;
    [SerializeField] IceCube iceGame;
    [SerializeField] PointerController bushGame;
    [SerializeField] PlayerMovement pm;
    
    private bool isInMinigameView = false;
    private string activeMG = "";

    private MGTriggers[] triggers;
    private MGTriggers activeTrigger;

    void Start()
    {
        triggers = FindObjectsByType<MGTriggers>(FindObjectsSortMode.None);
        ResetToPlayerCamera();
    }

    void Update()
    {
        if (!isInMinigameView && Input.GetKeyDown(KeyCode.E))
        {
            MGTriggers trigger = FindTriggerInRange();

            if (trigger != null)
            {
                StartMinigame(trigger);
            }
        }

        if (isInMinigameView)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ForceEndActive();
                EndMinigame();
            }
            else if (activeMG == "Fish" && fmg.endFishing)
            {
                EndMinigame();
            }
            else if (activeMG == "Ice" && iceGame.endIce)
            {
                EndMinigame();
            }
            else if (activeMG == "Bush" && bushGame.endBush)
            {
                EndMinigame();
            }
        }
    }

    MGTriggers FindTriggerInRange()
    {
        foreach (MGTriggers trigger in triggers)
        {
            if (trigger.canInteract)
            {
                return trigger;
            }
        }

        return null;
    }

    void StartMinigame(MGTriggers trigger)
    {
        pm.FreezePlayer();
        activeTrigger = trigger;
        activeMG = trigger.thisMG;

        if (activeMG == "Fish")
        {
            fmg.StartFishing(trigger.hookPowerMultiplier, trigger.hookSizeMultiplier);
        }
        else if (activeMG == "Shave Ice")
        {
            iceGame.StartIce(trigger.iceClicksMultiplier);
        }
        else if (activeMG == "Shake Bush")
        {
            bushGame.StartQTE(trigger.bushSpeedMultiplier);
        }

        if (trigger.minigameCam != null)
        {
            trigger.minigameCam.Priority = 20;
        }

        isInMinigameView = true;

    }
    public void AbortMinigame()
    {
        if (!isInMinigameView)
        {
            return;
        }

        ForceEndActive();
        ResetToPlayerCamera();
        activeTrigger.HideInstruction();
        activeMG = "";
    }

    void ForceEndActive()
    {
        if (activeMG == "Fish")
        {
            fmg.ForceEnd();
        }
        else if (activeMG == "Shave Ice")
        {
            iceGame.ForceEnd();
        }
        else if (activeMG == "Shake Bush")
        {
            bushGame.ForceEnd();
        }
    }

    void EndMinigame()
    {
        ResetToPlayerCamera();
        pm.UnfreezePlayer();
        activeTrigger.ShowPrompt();
        activeMG = "";
    }

    void ResetToPlayerCamera()
    {
        foreach (MGTriggers trigger in triggers)
        {
            if (trigger.minigameCam != null)
            {
                trigger.minigameCam.Priority = 5;
            }
        }

        playerCam.Priority = 10;
        isInMinigameView = false;
    }
}