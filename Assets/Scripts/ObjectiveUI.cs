using UnityEngine;
using TMPro;

public class ObjectiveUI : MonoBehaviour
{
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private string startObjective = "Talk to the rat";
    [SerializeField] private GameObject textBG;
    
    private RecipeManager readingRecipe;

    string deliverText;
    
    [SerializeField] RecipeUI recipeWindow;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Show(startObjective);
    }

    // Update is called once per frame
    void Update()
    {
        if (readingRecipe != null && readingRecipe.MeetsRequirements())
        {
            Show(deliverText);
        }
    }

    public void Show(string text)
    {
        readingRecipe = null;
        objectiveText.text = text;
    }
    
    public void ShowRecipe(RecipeManager recipe)
    {
        objectiveText.text = recipe.makeObjective;
        readingRecipe = recipe;
        deliverText = recipe.deliverObjective;
    }

    public void ShowObjectiveUI(bool visible)
    {
        if (visible)
        {
            objectiveText.gameObject.SetActive(true);
            textBG.SetActive(true);
        }
        else
        {
            objectiveText.gameObject.SetActive(false);
            textBG.SetActive(false);
        }
    }
}
