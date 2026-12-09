using UnityEngine;
using Unity.Cinemachine;

public class MGCameraViews : MonoBehaviour
{
    public CinemachineCamera playerCam;
    
    [SerializeField] FishingMiniGame fmg;
    [SerializeField] IceCube iceGame;
    [SerializeField] PointerController bushGame;
    [SerializeField] PlayerMovement pm;
    
    public bool isInMinigameView = false;
    private string activeMG = "";

    private MGTriggers[] triggers;
    private MGTriggers activeTrigger;
    
    [SerializeField] BoatProgress boatProgress;
    [SerializeField] ObjectiveUI objectiveUI;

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
        boatProgress.SetMiniVisible(false);
        objectiveUI.ShowObjectiveUI(false);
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
        boatProgress.SetMiniVisible(true);
        objectiveUI.ShowObjectiveUI(true);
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
        boatProgress.SetMiniVisible(true);
        objectiveUI.ShowObjectiveUI(true);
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