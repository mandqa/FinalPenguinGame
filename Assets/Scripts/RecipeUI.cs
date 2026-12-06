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
        }
        else if (bp.partsObtained == 1)
        {
            currentRecipe = sealRecipe;
        }
        else if (bp.partsObtained == 2)
        {
            currentRecipe = bearRecipe;
        }
    }

    void writeRecipe()
    {
        requirementText.text = "Fishiness > "+currentRecipe.requiredFishiness+"%\n" +
                               "Sugar Content > "+currentRecipe.requiredSweetness+"%\n"+
                               "Ice Content > "+currentRecipe.requiredIce+"%";
    }
}
