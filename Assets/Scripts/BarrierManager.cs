using UnityEngine;

public class BarrierManager : MonoBehaviour
{
    [SerializeField] private BoatProgress boatProgress;

    [SerializeField] GameObject[] barriers;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        barriers[0].SetActive(true);
        barriers[1].SetActive(true);
        barriers[2].SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        CheckForParts();   
    }

    void CheckForParts()
    {
        if (boatProgress.partsObtained == 1)
        {
            barriers[0].SetActive(false);
        }
        else if (boatProgress.partsObtained == 2)
        {
            barriers[1].SetActive(false);
        }
        else if (boatProgress.partsObtained == 3)
        {
            barriers[2].SetActive(false);
        }
    }
}
