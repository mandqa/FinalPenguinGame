using UnityEngine;

public class RecipeManager : MonoBehaviour
{
    [SerializeField] StatusBarManager statusBarManager;

    [SerializeField] public float requiredFishiness = 10f;
    [SerializeField] public float requiredIce = 10f;
    [SerializeField] public float requiredSweetness = 10f;
    
    [SerializeField] private string passLine = "Delicious!!";
    [SerializeField] private string failLine = "Go try again...ptooh...";
    
    public string PassLine => passLine;
    public string FailLine => failLine;

    public bool MeetsRequirements()
    {
        bool fishyEnough = Mathf.RoundToInt(statusBarManager.fishiness) >= requiredFishiness;
        bool iceEnough = Mathf.RoundToInt(statusBarManager.ice) >= requiredIce;
        bool sweetEnough = Mathf.RoundToInt(statusBarManager.sugar) >= requiredSweetness;
        
        return  fishyEnough && iceEnough && sweetEnough;
        
    }
    
}
