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
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentRecipe = ratRecipe;
        requirementText.text = "Fishiness > "+currentRecipe.requiredFishiness+"%\n" +
                               "Sugar Content > "+currentRecipe.requiredSweetness+"%\n"+
                               "Ice Content > "+currentRecipe.requiredIce+"%";
    }
    
    void Update()
    {
        checkRecipeHolder();
        writeRecipe();
    }

    void checkRecipeHolder()
    {
        if (bp.partsObtained == 0)
        {
            currentRecipe = ratRecipe;
            forNPCText.text = "A Treat Fit for a Rat";
            detailText.text = "Utilize a Bit of Everything";
        }
        else if (bp.partsObtained == 1)
        {
            currentRecipe = sealRecipe;
            forNPCText.text = "A Fishy Treat for a Sleepy Seal";
            detailText.text = "Fish as Much as Possible!!!";
        }
        else if (bp.partsObtained == 2)
        {
            currentRecipe = bearRecipe;
            forNPCText.text = "A Filling Treat for a Bashful Bear?";
            detailText.text = "Seems Like They're a Bit Shy...";
        }
    }

    void writeRecipe()
    {
        requirementText.text = "Fishiness > "+currentRecipe.requiredFishiness+"%\n" +
                               "Sugar Content > "+currentRecipe.requiredSweetness+"%\n"+
                               "Ice Content > "+currentRecipe.requiredIce+"%";
    }

    public void HideRecipe()
    {
        RecipeWindow.SetActive(false);
        RecipeButton.SetActive(false);
    }

    public void ShowRecipeButton()
    {
        RecipeButton.SetActive(true);
    }
}
