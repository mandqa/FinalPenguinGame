using UnityEngine;
using TMPro;
using System.Collections;

public class Dialogue : MonoBehaviour
{
    [SerializeField] private GameObject InteractPrompt;
    [SerializeField] private GameObject DialogueBox;
    [SerializeField] private TMP_Text DialogueText;
	[SerializeField] private TMP_Text SpeakerName;
    [SerializeField] private GameObject NextLinePrompt;
    [SerializeField] private string[] DialogueLines;
    [SerializeField] private string[] RepeatDialogueLines;
	[SerializeField] private string CharacterName;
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

    [SerializeField] MGTriggers[] myTriggers;
    bool cleared = false;

    [SerializeField] Transform[] respawnPoints;

    bool inLimbo = false;
    
    [SerializeField] private ObjectiveUI objectiveUI;
    [SerializeField] NPCSpriteManager spriteManager;

    bool introPlaying = false;
    
    [SerializeField] private NPCVoice voice;
    
    // Update is called once per frame
    private void Update()
    {
        if (canInteract && !isInteracting && Input.GetKeyDown(KeyCode.Space))
        {
            StartDialogue();
        }

        if (isInteracting && NextLinePrompt.activeInHierarchy && Input.GetKeyDown(KeyCode.Space))
        {
            NextLine();
        }
    }

    public void BeginAttempt()
    {
        timer.StartTimer(respawnPoints);

        foreach (MGTriggers trigger in myTriggers)
        {
            trigger.unlock();
        }
    }

    private void StartDialogue()
    {
        canInteract = false;
        InteractPrompt.SetActive(false);
        isInteracting = true;
        
        playerMovement.FreezePlayer();
        
        DialogueText.text = "";
		SpeakerName.text = CharacterName;
        NextLinePrompt.SetActive(false);
        DialogueBox.SetActive(true);
        boatProgress.SetMiniVisible(false);
        objectiveUI.ShowObjectiveUI(false);

        if (!cleared)
        {
            statusBarManager.statusBarImageVisibility.SetActive(false);
        }

        introPlaying = false;
        //testing recipe dialogue
        if (cleared)
        {
            currentDialogueLines = recipe.clearedLines;
            spriteManager.setSprite(spriteManager.smugSprite);
        }
        else if (inLimbo && recipe.limboDialogue.Length > 0)
        {
            int pick = Random.Range(0, recipe.limboDialogue.Length);
            currentDialogueLines = new string[] { recipe.limboDialogue[pick] };
            spriteManager.setSprite(spriteManager.sadSprite);
           
        }
        else if (firstdialogueFinished)
        {
            lastResultPassed = recipe.MeetsRequirements();

            if (lastResultPassed)
            {
                timer.StopTimer();
                currentDialogueLines = recipe.passLine;
                spriteManager.setSprite(spriteManager.happyPassSprite);
            }
            else
            {
                currentDialogueLines = new string[] { recipe.failLine };
                spriteManager.setSprite(spriteManager.disappointedSprite);
            }
        }
        else
        {
            currentDialogueLines = DialogueLines;
            introPlaying = true;
            spriteManager.setSprite(spriteManager.firstInteractionSprite);
        }
        lineIndex = 0;
        StartCoroutine(WriteLine());
    }
    
    private IEnumerator WriteLine()
    {
        string line = currentDialogueLines[lineIndex];
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            bool startsWord = !char.IsWhiteSpace(c) && (i == 0 || char.IsWhiteSpace(line[i - 1]));

            if (startsWord && voice != null)
            {
                voice.PlayNext();
            }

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
            if (introPlaying)
            {
                spriteManager.setSprite(spriteManager.defaultSprite);
            }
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
            
            spriteManager.setSprite(spriteManager.defaultSprite);
            
            
            InteractPrompt.SetActive(true);
            boatProgress.SetMiniVisible(true);
            objectiveUI.ShowObjectiveUI(true);

            if (cleared)
            {
                return;
            }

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
                if (inLimbo)
                {
                    boatProgress.ShowAfterLimbo();
                }

                inLimbo = false;
                recipeUI.ShowRecipeButton();
                objectiveUI.ShowRecipe(recipe);

                if (!recipe.MeetsRequirements())
                {
                    recipeUI.dialogueSetup(this);
                }
                else
                {
                    BeginAttempt();
                }
            }
            else if (lastResultPassed)
            {
                statusBarManager.ResetBars();
                recipeUI.RecipeButton.SetActive(false);
                recipeUI.RecipeWindow.SetActive(false);
                boatProgress.ObtainPart();
                cleared = true;
                objectiveUI.Show(recipe.clearedObjective);
                LockTriggers();
            }
        }
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player") && !isInteracting)
        {
            canInteract = true;
            InteractPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            canInteract = false;
            InteractPrompt.SetActive(false);
        }

    }

    void LockTriggers()
    {
        foreach (MGTriggers trigger in myTriggers)
        {
            trigger.Lock();
        }
    }

    void Start()
    {
        LockTriggers();
    }

    public void ResetDialogue()
    {
        StopAllCoroutines();
        
        spriteManager.setSprite(spriteManager.defaultSprite);
        if (firstdialogueFinished && !cleared)
        {
            inLimbo = true;
            objectiveUI.Show(recipe.talkObjective);
        }
        
        objectiveUI.ShowObjectiveUI(true);
        //original dialogue to play again
        firstdialogueFinished = false;
        //reset dialogue progress
        lineIndex = 0;
        currentDialogueLines = DialogueLines;
        //close any dialogue ui
        DialogueBox.SetActive(false);
        NextLinePrompt.SetActive(false);
        InteractPrompt.SetActive(false);
        recipeUI.HideRecipe();

        isInteracting = false;
        canInteract = false;
        LockTriggers();
    }
    
}
