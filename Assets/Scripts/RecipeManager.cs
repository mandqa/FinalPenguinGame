using UnityEngine;

public class RecipeManager : MonoBehaviour
{
    [SerializeField] StatusBarManager statusBarManager;

    [SerializeField] public float requiredFishiness = 10f;
    [SerializeField] public float requiredIce = 10f;
    [SerializeField] public float requiredSweetness = 10f;
    
    //what the NPC says after we give them the correct food
    [SerializeField] public string[] passLine = { };
    //what the NPC says if we bring them the incorrect requirement
    [SerializeField] public string failLine = "Go try again...ptooh...";
    //what thje NPC says after we're done and stuff
    [SerializeField] public string[] clearedLines = { "Go talk to my friends East!" };
    //what the NPC says after an avalanche and you haven't cleared them yet
    [SerializeField] public string[] limboDialogue = { "Go try again!" };


    [SerializeField] public string talkObjective = "Talk to the Rat";
    [SerializeField] public string makeObjective = "Go make the Rat's Treat";
    [SerializeField] public string deliverObjective = "Go talk to the rat to deliver the treat!";
    [SerializeField] public string clearedObjective = "Go East to Find the Rat's Friends";
    
    public bool MeetsRequirements()
    {
        bool fishyEnough = Mathf.RoundToInt(statusBarManager.fishiness) >= requiredFishiness;
        bool iceEnough = Mathf.RoundToInt(statusBarManager.ice) >= requiredIce;
        bool sweetEnough = Mathf.RoundToInt(statusBarManager.sugar) >= requiredSweetness;
        
        return  fishyEnough && iceEnough && sweetEnough;
        
    }
    
}
