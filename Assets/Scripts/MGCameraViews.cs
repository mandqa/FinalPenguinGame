using UnityEngine;
using Unity.Cinemachine;

public class MGCameraViews : MonoBehaviour
{
    public CinemachineCamera playerCam;
    public CinemachineCamera[] minigameCams;

    public MGTriggers fishTrigger;
    public MGTriggers bushTrigger;
    public MGTriggers iceTrigger;

    [SerializeField] FishingMiniGame fmg;
    [SerializeField] IceCube iceGame;
    [SerializeField] PointerController bushGame;
    [SerializeField] PlayerMovement pm;

    private bool isInMinigameView = false;
    private string activeMG = "";
    private MGTriggers activeTrigger;

    void Start()
    {
        ResetToPlayerCamera();
    }

    void Update()
    {
        if (!isInMinigameView && Input.GetKeyDown(KeyCode.E))
        {
            if (fishTrigger.canInteract)
            {
                pm.FreezePlayer();
                fmg.StartFishing();
                activeMG = "Fish";
                activeTrigger = fishTrigger;
                SwitchToMinigameCamera(0);
            }
            else if (iceTrigger.canInteract)
            {
                pm.FreezePlayer();
                iceGame.StartIce();
                activeMG = "Ice";
                activeTrigger = iceTrigger;
                SwitchToMinigameCamera(2);
            }
            else if (bushTrigger.canInteract)
            {
                pm.FreezePlayer();
                bushGame.StartQTE();
                activeMG = "Bush";
                activeTrigger = bushTrigger;
                SwitchToMinigameCamera(3);
            }
        }

        if (isInMinigameView)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ForceEndActive();
                EndMinigame(activeTrigger);
            }
            else if (activeMG == "Fish" && fmg.endFishing)
            {
                EndMinigame(fishTrigger);
            }
            else if (activeMG == "Ice" && iceGame.endIce)
            {
                EndMinigame(iceTrigger);
            }
            else if (activeMG == "Bush" && bushGame.endBush)
            {
                EndMinigame(bushTrigger);
            }
        }
    }

    public void AbortMinigame()
    {
        if (!isInMinigameView)
        {
            return;
        }

        ForceEndActive();
        ResetToPlayerCamera();
        activeMG = "";
    }

    void ForceEndActive()
    {
        if (activeMG == "Fish")
        {
            fmg.ForceEnd();
        }
        else if (activeMG == "Ice")
        {
            iceGame.ForceEnd();
        }
        else if (activeMG == "Bush")
        {
            bushGame.ForceEnd();
        }
    }

    void EndMinigame(MGTriggers trigger)
    {
        ResetToPlayerCamera();
        pm.UnfreezePlayer();
        trigger.ShowPrompt();
        activeMG = "";
    }

    void SwitchToMinigameCamera(int camIndex)
    {
        if (camIndex < minigameCams.Length)
        {
            minigameCams[camIndex].Priority = 20;
        }

        isInMinigameView = true;
    }

    void ResetToPlayerCamera()
    {
        for (int i = 0; i < minigameCams.Length; i++)
        {
            minigameCams[i].Priority = 5;
        }

        playerCam.Priority = 10;
        isInMinigameView = false;
    }
}