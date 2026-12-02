using UnityEngine;
using TMPro;

public class RecipeUI : MonoBehaviour
{
    [SerializeField] RecipeManager recipeManager;
    public TMP_Text requirementText;
    [SerializeField] public GameObject RecipeWindow;
    [SerializeField] public GameObject RecipeButton;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        requirementText.text = "Fishiness > "+recipeManager.requiredFishiness+"%\n" +
                               "Sugar Content > "+recipeManager.requiredSweetness+"%\n"+
                               "Ice Content > "+recipeManager.requiredIce+"%";
    }
    
    void Update()
    {
        
    }
}
