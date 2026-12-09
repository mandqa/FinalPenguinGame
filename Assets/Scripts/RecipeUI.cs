using UnityEngine;
using TMPro;

public class RecipeUI : MonoBehaviour
{
    
    [SerializeField] RecipeManager ratRecipe;
    [SerializeField] RecipeManager sealRecipe;
    [SerializeField] RecipeManager bearRecipe;

    private RecipeManager currentRecipe;

    [SerializeField] BoatProgress bp;
    
    public TMP_Text requirementText;
    public TMP_Text forNPCText;
    public TMP_Text detailText;
    
    [SerializeField] public GameObject RecipeWindow;
    [SerializeField] public GameObject RecipeButton;
    
    [SerializeField] ObjectiveUI objectiveUI;
    [SerializeField] MGCameraViews mgCameraViews;

    Dialogue pendingNPC;

    public bool windowOpen = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentRecipe = ratRecipe;
        requirementText.text = "Fishiness > "+currentRecipe.requiredFishiness+"%\n" +
                               "Sugar Content > "+currentRecipe.requiredSweetness+"%\n"+
                               "Ice Content > "+currentRecipe.requiredIce+"%";
    }

    public void dialogueSetup(Dialogue npc)
    {
        pendingNPC = npc;
    }

    public void OnRecipeClosed()
    {
        if (pendingNPC == null)
        {
            return;
        }
        Dialogue npc = pendingNPC;
        pendingNPC = null;
        npc.BeginAttempt();
    }
    
    void Update()
    {
        windowOpen = RecipeWindow.activeInHierarchy;
        checkRecipeHolder();
        writeRecipe();

        if (windowOpen)
        {
            objectiveUI.ShowObjectiveUI(false);
        }
        else if(!windowOpen && !mgCameraViews.isInMinigameView)
        {
            objectiveUI.ShowObjectiveUI(true);
        }
    }

    void checkRecipeHolder()
    {
        if (bp.partsObtained == 0)
        {
            currentRecipe = ratRecipe;
            forNPCText.text = "An Icy Treat";
            detailText.text = "Go shave off some ice!!!";
        }
        else if (bp.partsObtained == 1)
        {
            currentRecipe = sealRecipe;
            forNPCText.text = "A Fishy Treat";
            detailText.text = "Try going fishing!!!";
        }
        else if (bp.partsObtained == 2)
        {
            currentRecipe = bearRecipe;
            forNPCText.text = "A Filling Treat";
            detailText.text = "Seems like there's a berry bush...";
        }
    }

    void writeRecipe()
    {
        string text = "";

        if (currentRecipe.requiredFishiness > 0)
        {
            text += "Fulfill Fishiness > " + currentRecipe.requiredFishiness + "%\n";
        }

        if (currentRecipe.requiredSweetness > 0)
        {
            text += "Fulfill Sugar Content > " + currentRecipe.requiredSweetness + "%\n";
        }

        if (currentRecipe.requiredIce > 0)
        {
            text += "Fulfill Ice Content > " + currentRecipe.requiredIce + "%";
        }

        requirementText.text = text;
    }

    public void HideRecipe()
    {
        RecipeWindow.SetActive(false);
        RecipeButton.SetActive(false);
        pendingNPC = null;
    }

    public void ShowRecipeButton()
    {
        RecipeButton.SetActive(true);
    }
}
