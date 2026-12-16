using UnityEngine;
using TMPro;

public class RecipeUI : MonoBehaviour
{
    [SerializeField] RecipeManager ratRecipe;
    [SerializeField] RecipeManager sealRecipe;
    [SerializeField] RecipeManager bearRecipe;

    private RecipeManager currentRecipe;

    [SerializeField] BoatProgress bp;

    public TMP_Text fishRequirementText;
    public TMP_Text sweetRequirementText;
    public TMP_Text IceRequirementText;

    [SerializeField] public GameObject RecipeWindow;
    [SerializeField] public GameObject RecipeButton;

    [SerializeField] ObjectiveUI objectiveUI;
    [SerializeField] MGCameraViews mgCameraViews;

    [SerializeField] public GameObject ratImages;
    [SerializeField] public GameObject sealImages;
    [SerializeField] public GameObject bearImages;

    Dialogue pendingNPC;

    public bool windowOpen = false;
    private bool windowWasOpen = false;

    void Start()
    {
        currentRecipe = ratRecipe;
        RefreshRecipe();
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

        if (windowOpen != windowWasOpen)
        {
            windowWasOpen = windowOpen;

            if (windowOpen)
            {
                objectiveUI.ShowObjectiveUI(false);
            }
            else if (!mgCameraViews.isInMinigameView)
            {
                objectiveUI.ShowObjectiveUI(true);
            }
        }
    }

    void checkRecipeHolder()
    {
        RecipeManager target = ratRecipe;

        if (bp.partsObtained == 1)
        {
            target = sealRecipe;
        }
        else if (bp.partsObtained >= 2)
        {
            target = bearRecipe;
        }

        if (target != currentRecipe)
        {
            currentRecipe = target;
            RefreshRecipe();
        }
    }

    void RefreshRecipe()
    {
        SetRequirement(fishRequirementText, "Fulfill Fishiness", currentRecipe.requiredFishiness);
        SetRequirement(sweetRequirementText, "Fulfill Sugar Content", currentRecipe.requiredSweetness);
        SetRequirement(IceRequirementText, "Fulfill Ice Content", currentRecipe.requiredIce);

        ratImages.SetActive(currentRecipe == ratRecipe);
        sealImages.SetActive(currentRecipe == sealRecipe);
        bearImages.SetActive(currentRecipe == bearRecipe);
    }

    void SetRequirement(TMP_Text label, string title, float required)
    {
        if (required > 0)
        {
            label.gameObject.SetActive(true);
            label.text = title + " > " + required+"%";
        }
        else
        {
            label.gameObject.SetActive(false);
        }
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