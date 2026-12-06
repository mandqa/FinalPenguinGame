using UnityEngine;
using TMPro;
using System.Collections;

public class Dialogue : MonoBehaviour
{
    [SerializeField] private GameObject InteractPrompt;
    [SerializeField] private GameObject DialogueBox;
    [SerializeField] private TMP_Text DialogueText;
    [SerializeField] private GameObject NextLinePrompt;
    [SerializeField] private string[] DialogueLines;
    [SerializeField] private string[] RepeatDialogueLines;
    [SerializeField] private float TypeSpeed = 0.0f;

    [SerializeField] private PlayerMovement playerMovement;

    [SerializeField] private Timer timer;
    
    private int lineIndex = 0;

    private bool isInteracting = false;
    private bool canInteract = false;

    private bool firstdialogueFinished = false;

    private string[] currentDialogueLines;

    [SerializeField] RecipeManager recipe;
    [SerializeField] private StatusBarManager statusBarManager;

    bool lastResultPassed;

    [SerializeField] RecipeUI recipeUI;
    
    [SerializeField] private BoatProgress boatProgress;
    private bool partGiven = false;
    
    // Update is called once per frame
    private void Update()
    {
        InteractPrompt.SetActive(canInteract);

        if (canInteract && !isInteracting && Input.GetKeyDown(KeyCode.Space))
            StartDialogue();

        if (isInteracting && NextLinePrompt.activeInHierarchy && Input.GetKeyDown(KeyCode.Space))
            NextLine();
    }

    private void StartDialogue()
    {
        canInteract = false;
        isInteracting = true;
        
        playerMovement.FreezePlayer();
        
        DialogueText.text = "";
        NextLinePrompt.SetActive(false);
        DialogueBox.SetActive(true);
        statusBarManager.statusBarImageVisibility.SetActive(false);
        
        
        //random dialogue system before recipe added
        /*if (firstdialogueFinished)
        {
            int randomIndex = Random.Range(0, RepeatDialogueLines.Length);
            currentDialogueLines = new string[]
            {
                RepeatDialogueLines[randomIndex]
            };
        }
        else
        {
            currentDialogueLines = DialogueLines;
        }*/
        
        //testing recipe dialogue
        if (firstdialogueFinished)
        {
            lastResultPassed = recipe.MeetsRequirements();
            string resultLine = lastResultPassed ? recipe.PassLine : recipe.FailLine;
            currentDialogueLines = new string[] { resultLine };
        }
        else
        {
            currentDialogueLines = DialogueLines;
        }
        lineIndex = 0;
        StartCoroutine(WriteLine());
    }
    
    private IEnumerator WriteLine()
    {
        foreach (char c in currentDialogueLines[lineIndex])
        {
            DialogueText.text += c;
            yield return new WaitForSeconds(TypeSpeed);
        }

        NextLinePrompt.SetActive(true);
    }

    private void NextLine()
    {
        if (lineIndex < currentDialogueLines.Length - 1)
        {
            DialogueText.text = "";
            NextLinePrompt.SetActive(false);

            lineIndex++;
            StartCoroutine(WriteLine());
        }
        // else
        // {
        //     DialogueBox.SetActive(false);
        //     NextLinePrompt.SetActive(false);
        //     isInteracting = false;
        //     playerMovement.UnfreezePlayer();
        //     firstdialogueFinished = true;
        //     
        //     canInteract = true;
        //
        //     timer.StartTimer();
        //     FoodStatusStuff.SetActive(true);
        //     
        // }
        else
        {
            DialogueBox.SetActive(false);
            NextLinePrompt.SetActive(false);
            isInteracting = false;
            playerMovement.UnfreezePlayer();
            canInteract = true;
            statusBarManager.statusBarImageVisibility.SetActive(true);

            if (!recipe.MeetsRequirements())
            {
                recipeUI.RecipeWindow.SetActive(true);
            }
            else
            {
                recipeUI.RecipeWindow.SetActive(false);
            }
            

            if (!firstdialogueFinished)
            {
                firstdialogueFinished = true;
                timer.StartTimer();
            }
            else if (lastResultPassed)
            {
                firstdialogueFinished = false;
                timer.StopTimer();
                statusBarManager.ResetBars();
                recipeUI.RecipeButton.SetActive(false);
                recipeUI.RecipeWindow.SetActive(false);

                if (!partGiven)
                {
                    partGiven = true;
                    boatProgress.ObtainPart();
                }
            }
        }
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player") && !isInteracting)
        {
            canInteract = true;
        }
    }

    private void OnTriggerExit(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            canInteract = false;
        }

    }

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void ResetDialogue()
    {
        //original dialogue to play again
        firstdialogueFinished = false;
        //reset dialogue progress
        lineIndex = 0;
        currentDialogueLines = DialogueLines;
        //close any dialogue ui
        DialogueBox.SetActive(false);
        NextLinePrompt.SetActive(false);
        InteractPrompt.SetActive(false);

        isInteracting = false;
        canInteract = false;
    }
    
}
