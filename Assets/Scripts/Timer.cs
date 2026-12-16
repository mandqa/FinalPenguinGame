using UnityEngine;
using TMPro;
using Unity.Cinemachine;
using UnityEngine.UI;
using System.Collections;

public class Timer : MonoBehaviour
{
    [SerializeField] private TMP_Text TimerText;

    [SerializeField] private Transform Player;
    
   // [SerializeField] private Dialogue dialogue;

    [SerializeField] private Transform[] SpawnPoints;
    [SerializeField] private CinemachineImpulseSource impulseSource;

    //avalanche effects
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Image AvalancheOverlay;
    [SerializeField] private ParticleSystem SnowParticles;

    [SerializeField] private float avalancheDuration = 2.5f;
    [SerializeField] private float shakeDuration = 2.5f;
    [SerializeField] private float shakeStrength = 2f;
    [SerializeField] private float shakeInterval = 0.12f;
    private float timeRemaining = 60f;

    private bool timerRunning = false;
    
    public Slider TimerSlider;
    [SerializeField] GameObject timerSliderVisibility;
    
    [SerializeField] private StatusBarManager statusBarManager;
    
    [SerializeField] private MGCameraViews mgViews;
    
    private Transform[] currentSpawnPoints;
    
    [SerializeField] RecipeUI recipeUI;
    [SerializeField] private BoatProgress boatProgress;
	[SerializeField] private AudioSource avalancheSound;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        TimerText.gameObject.SetActive(false); //hides timer when game starts
        timerSliderVisibility.SetActive(false);
        TimerSlider.maxValue = timeRemaining;
        
        UpdateTimerDisplay();
        SetOverlayAlpha(0f);
    }

    // Update is called once per frame
    private void Update()
    {
        if (!timerRunning)
            return;
        //subtracts time as game runs
        timeRemaining -= Time.deltaTime;
        TimerSlider.value = timeRemaining;
        if (timeRemaining <= 0)
        {
            //resets timer back to 60
            timeRemaining = 60f;
            //stops timer from counting down
            timerRunning = false;
            timerSliderVisibility.SetActive(false);
            //start avalanche instead of instant respawn
            StartCoroutine(AvalancheSequence());
            return;
        }
        
        FillSliderColor();
        UpdateTimerDisplay();
    }

    void FillSliderColor()
    {
        Color currentColor;

        if (timeRemaining <= 15f)
        {
            float t = Mathf.InverseLerp(15f, 0f, timeRemaining);
            currentColor = Color.Lerp(Color.orange, Color.darkRed, t);
        }
        else if (timeRemaining <= 30f)
        {
            float t = Mathf.InverseLerp(30f, 15f, timeRemaining);
            currentColor = Color.Lerp(Color.softYellow, Color.orange, t);
        }
        else if (timeRemaining <= 40f)
        {
            float t = Mathf.InverseLerp(40f, 30f, timeRemaining);
            currentColor = Color.Lerp(Color.lightSeaGreen, Color.softYellow, t);
        }
        else
        {
            currentColor = Color.lightSeaGreen;
        }

        TimerSlider.fillRect.GetComponent<Image>().color = currentColor;
    }

    public void StartTimer(Transform[] newSpawnPoints)
    {
        //prevents timer from resetting if already running
        if(timerRunning) return;
        currentSpawnPoints = newSpawnPoints;
        timeRemaining = 60f;
        timerRunning = true;

        TimerText.gameObject.SetActive(true); //shows
        timerSliderVisibility.SetActive(true);
        UpdateTimerDisplay();
    }

    //moves player to random spawn point
    private void RespawnPlayer()
    {
        Transform[] points = SpawnPoints;

        if (currentSpawnPoints != null && currentSpawnPoints.Length > 0)
        {
            points = currentSpawnPoints;
        }

        if (points.Length == 0)
        {
            return;
        }

        //picks rand spawn point from array
        int randomSpawn = Random.Range(0, points.Length);
        //moves player to pos selected spawn point
        Player.position = points[randomSpawn].position;
    }

    private void UpdateTimerDisplay()
    {
        //rounds remaining time up to whole num
        int seconds = Mathf.CeilToInt(timeRemaining);

        //displays text
        TimerText.text = $"{seconds}";
    }

    private IEnumerator AvalancheSequence()
    {
        recipeUI.HideRecipe();

		if(avalancheSound != null)
		{
			avalancheSound.Play();
		}
        
        playerMovement.FreezePlayer();
        playerMovement.SetDead();
        boatProgress.HideForAvalanche();
        mgViews.AbortMinigame();
        TimerText.gameObject.SetActive(false);
        //trigger camera shake
        if(impulseSource != null && Player != null)
        {
            impulseSource.transform.position = Player.position;
            StartCoroutine(ShakeAvalanche());
        }

        if (SnowParticles != null)
            SnowParticles.Play();
        //gradually cover screen with snow
        float elapsed = 0f;
        while (elapsed < avalancheDuration)
        {
            elapsed += Time.deltaTime;
            
            float alpha = Mathf.Clamp01(elapsed / avalancheDuration);
            SetOverlayAlpha(alpha);
            yield return null;
        }

        SetOverlayAlpha(1f);
        yield return new WaitForSeconds(0.5f);
        
        RespawnPlayer();
        playerMovement.SetAlive();
        
        statusBarManager.ResetBars();
        statusBarManager.statusBarImageVisibility.SetActive(false);
        
        
        foreach (Dialogue npc in FindObjectsByType<Dialogue>(FindObjectsSortMode.None))
        {
            npc.ResetDialogue();
        }
        
        if (SnowParticles != null)
        {
            SnowParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        yield return new WaitForSeconds(0.3f);

        elapsed = 0f;
        while (elapsed < avalancheDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = 1f-Mathf.Clamp01(elapsed / avalancheDuration);
            SetOverlayAlpha(alpha);
            yield return null;
        }

        SetOverlayAlpha(0f);

        playerMovement.UnfreezePlayer();
    }

    
    private IEnumerator ShakeAvalanche()
    {
        Camera cam = Camera.main;

        if (cam == null) yield break;

        float elapsed = 0f;

        // keep shaking until the duration ends
        while (elapsed < shakeDuration)
        {
            //pick random horizontal and vertical directions
            float x = Random.Range(-1f, 1f);
            float y = Random.Range(-1f, 1f);

            Vector3 randomDirection =
                (cam.transform.right * x +
                 cam.transform.up * y).normalized;

            // send a random shake impulse
            float strength = shakeStrength * Random.Range(0.7f, 1.3f);

            impulseSource.GenerateImpulse(randomDirection * strength);

            // wait before the next shake
            yield return new WaitForSeconds(shakeInterval);

            elapsed += shakeInterval;
        }
    }

    private void SetOverlayAlpha(float alpha)
    {
        if (AvalancheOverlay == null)
            return;
        Color color = AvalancheOverlay.color;
        color.a = alpha;
        AvalancheOverlay.color = color;
    }

    public void StopTimer()
    {
        timerRunning = false;
        timeRemaining = 60f;
        TimerText.gameObject.SetActive(false);
        timerSliderVisibility.SetActive(false);
    }
}
