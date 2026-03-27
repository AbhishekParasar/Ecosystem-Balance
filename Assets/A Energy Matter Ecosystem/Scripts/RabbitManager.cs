

using TMPro;

using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class RabbitManager : MonoBehaviour
{
    public GameObject rabbitPrefab;
    public Transform spawnedParent;
    
    private List<GameObject> rabbits = new();
    private int activeRabbits = 0;
    public GameObject RabbitIncreasePopup;
    public GameObject RabbitDecreasePopup;
    public GameObject clickOnPlusPopup;
    public GameObject ClickOnMinusPopup;
    public GameObject MoveToNextSceneriopopup;

    private bool hasShownIncreasePopup = false;
    private bool hasShownDecreasePopup = false;

    public TMP_Text increaseCounterText;
    public TMP_Text decreaseCounterText;
    public int count = 0;

    public Button increaseButton;
    public Button decreaseButton;

    public GameObject objectPostion;
    public  float spawnRadius = 5f; // Radius for random spawn area
    public float heightOffset = 0.5f; // Adjust this to lift the rabbit above the surface

    private void OnEnable()
    {
        ResetPopups();
        AssignButtonListeners();
        hasShownIncreasePopup = false;
        hasShownDecreasePopup = false;
    }

    private void AssignButtonListeners()
    {
        increaseButton.onClick.RemoveAllListeners();
        decreaseButton.onClick.RemoveAllListeners();
        
        increaseButton.onClick.AddListener(SpawnRabbit);
        decreaseButton.onClick.AddListener(RemoveRabbit);
       
    }

    private void RemoveButtonListeners()
    {
        increaseButton.onClick.RemoveAllListeners();
        decreaseButton.onClick.RemoveAllListeners();
       
    }

    private void ResetPopups()
    {
        RabbitIncreasePopup.SetActive(false);
        RabbitDecreasePopup.SetActive(false);
        clickOnPlusPopup.SetActive(true);
        ClickOnMinusPopup.SetActive(false);
        MoveToNextSceneriopopup.SetActive(false);
    }

    public void SpawnRabbit()
    {
        // Calculate a random position within a circle around the objectPosition
        Vector2 randomOffset = Random.insideUnitCircle.normalized * Random.Range(spawnRadius, spawnRadius + 1f); // Slight randomization for gap
        Vector3 spawnPosition = new Vector3(
            objectPostion.transform.position.x + randomOffset.x,
            objectPostion.transform.position.y + heightOffset, // Add height offset
            objectPostion.transform.position.z + randomOffset.y
        );

        // Randomly choose left (270°) or right (90°) rotation on Y-axis
        float randomYRotation = Random.value > 0.5f ? 90f : 270f;
        Quaternion randomRotation = Quaternion.Euler(0, randomYRotation, 0);

        // Instantiate the rabbit prefab with random position, rotation, and set the parent
        GameObject newRabbit = Instantiate(rabbitPrefab, spawnPosition, randomRotation, spawnedParent);

        // Add the new rabbit to the list
        rabbits.Add(newRabbit);

        // Increment the active rabbit counter
        activeRabbits++;

        // Update the counter text
        increaseCounterText.text = activeRabbits.ToString();

        // Show the popup if it's the first time
        if (!hasShownIncreasePopup)
        {
            RabbitIncreasePopup.SetActive(true);
            hasShownIncreasePopup = true;
        }
    }
    public void RemoveRabbit()
    {
        if (rabbits.Count > 0)
        {
            GameObject rabbitToRemove = rabbits[^1];
            rabbits.RemoveAt(rabbits.Count - 1);
            Destroy(rabbitToRemove);
            activeRabbits--;

            decreaseCounterText.text = activeRabbits.ToString();

            if (!hasShownDecreasePopup)
            {
                RabbitDecreasePopup.SetActive(true);
                hasShownDecreasePopup = true;
            }
        }
    }

    public void ResetRabbits()
    {
        // Destroy all spawned rabbits and clear the list
        foreach (GameObject rabbit in rabbits)
        {
            if (rabbit != null)
            {
                Destroy(rabbit);
            }
        }
        rabbits.Clear();
        activeRabbits = 0;

        // Reset counters
        increaseCounterText.text = "";
        decreaseCounterText.text = "";

        // Reset button visibility and interaction
        increaseButton.gameObject.SetActive(true);
        increaseButton.interactable = true;
        decreaseButton.gameObject.SetActive(false);
        // Reset popups
        ResetPopups();

        // Reset popup flags
        hasShownIncreasePopup = false;
        hasShownDecreasePopup = false;
    }

    private void OnDisable()
    {
        RemoveButtonListeners();
        ResetRabbits();
    }
}



