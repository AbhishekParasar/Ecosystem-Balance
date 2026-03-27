using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // Import TextMeshPro namespace

public class MushroomScenerioController : MonoBehaviour
{
    public GameObject[] plants;  // List of plants in the scene
    public List<GameObject> mushrooms; // List of mushrooms to activate later
    public GameObject mushroomObject; // Mushroom object (for enabling/disabling)
    public Toggle waterToggle;  // UI Toggle reference
    public TMP_Text waterLabel; // TMP Text Label reference
    public GameObject popupPanel;  // UI Panel for one-time popup

    public List<GameObject> popups;
    public List<GameObject> scenrio;

    private bool isWaterRemoved = false;  // Initially, water is present
    private bool hasPopupShown = false; // Track if popup has been shown
    private int currentIndex = 0; // Track the current index for popups and scenarios
    public MushroomController mushroom;
    public Button _togglebutton;
    private void Start()
    {
        isWaterRemoved = false;

        if (waterToggle != null)
        {
            waterToggle.isOn = true; // Ensure toggle starts as "ON"
            waterToggle.onValueChanged.AddListener(delegate { ToggleWater(); });
        }
        if (_togglebutton != null)
        {
            _togglebutton.interactable = true;
            _togglebutton.onClick.AddListener(RemoveWaterviabutton);
        }
        if (popupPanel != null)
        {
            popupPanel.SetActive(false); // Hide popup at start
        }

        // Hide mushrooms initially
        foreach (GameObject mushroom in mushrooms)
        {
            if (mushroom != null)
                mushroom.SetActive(false);
        }

        UpdateWaterLabel();
    }

    public void ToggleWater()
    {
        if (isWaterRemoved)
        {
            AddWater();
        }
        else
        {
            RemoveWater();
        }
    }
    public void RemoveWaterviabutton()
    {
        _togglebutton.interactable = false;
        mushroomObject.SetActive(false);
        popupPanel.SetActive(true);

        StartCoroutine(KillPlantsOneByOne());
    }
    public void RemoveWater()
    {
        mushroomObject.SetActive(false);
        isWaterRemoved = true;

        if (waterToggle != null)
        {
            waterToggle.isOn = false; // Update UI toggle
        }

        UpdateWaterLabel(); // Update label text

        // Show popup only the first time water is removed
        if (!hasPopupShown && popupPanel != null)
        {
            popupPanel.SetActive(true);
            hasPopupShown = true; // Mark as shown
        }

      //  StartCoroutine(KillPlantsOneByOne());
    }
    public void KilLPlantInQueue()
    {
        StartCoroutine(KillPlantsOneByOne());
    }
       
    public void AddWater()
    {
        mushroomObject.SetActive(true);
        isWaterRemoved = false;

        if (waterToggle != null)
        {
            waterToggle.isOn = true; // Update UI toggle
        }

        UpdateWaterLabel(); // Update label text
        StartCoroutine(RegrowPlants());
    }

    private IEnumerator KillPlantsOneByOne()
    {
        int plantDeathCount = 0;
        int mushroomIndex = 0;

        foreach (GameObject plant in plants)
        {
            if (plant != null)
            {
                Animator plantAnimator = plant.GetComponent<Animator>();

                if (plantAnimator != null)
                {
                    plantAnimator.SetTrigger("Wilt"); // Play the Wilt animation
                    yield return new WaitForSeconds(GetAnimationLength(plantAnimator, "Wilt"));
                }

                plant.SetActive(false);
                plantDeathCount++;

                if (plantDeathCount % 3 == 0 && mushroomIndex < mushrooms.Count)
                {
                    ActivateMushroom(mushroomIndex);
                    mushroomIndex++;
                }
            }
            yield return new WaitForSeconds(4f);
        }
    }

    private void ActivateMushroom(int index)
    {
        if (index < mushrooms.Count && mushrooms[index] != null)
        {
            mushrooms[index].SetActive(true);
            Animator mushroomAnimator = mushrooms[index].GetComponent<Animator>();

            if (mushroomAnimator != null)
            {
                mushroomAnimator.SetTrigger("Spawn");
            }
        }
    }

    private IEnumerator RegrowPlants()
    {
        foreach (GameObject mushroom in mushrooms)
        {
            if (mushroom != null)
                mushroom.SetActive(false);
        }

        foreach (GameObject plant in plants)
        {
            if (plant != null)
            {
                plant.SetActive(true);
                Animator plantAnimator = plant.GetComponent<Animator>();

                if (plantAnimator != null)
                {
                    plantAnimator.SetTrigger("Grow");
                    yield return new WaitForSeconds(GetAnimationLength(plantAnimator, "Grow"));
                }
            }
        }
    }

    private void UpdateWaterLabel()
    {
        if (waterLabel != null)
        {
            waterLabel.text = isWaterRemoved ? "Mushroom Removed" : "Add Mushroom";
        }
    }

    private float GetAnimationLength(Animator animator, string animationName)
    {
        if (animator.runtimeAnimatorController == null)
        {
            Debug.LogError("Animator Controller is missing in " + animator.gameObject.name);
            return 3.0f;
        }

        RuntimeAnimatorController ac = animator.runtimeAnimatorController;
        foreach (AnimationClip clip in ac.animationClips)
        {
            if (clip.name == animationName)
            {
                return clip.length;
            }
        }
        return 3.0f;
    }

    public void ShowNextPopup()
    {
        if (currentIndex < popups.Count)
            popups[currentIndex].SetActive(false);
        if (currentIndex < scenrio.Count)
            scenrio[currentIndex].SetActive(false);

        currentIndex++;

        if (currentIndex >= popups.Count || currentIndex >= scenrio.Count)
            currentIndex = 0;

        if (currentIndex < popups.Count)
            popups[currentIndex].SetActive(true);
        if (currentIndex < scenrio.Count)
            scenrio[currentIndex].SetActive(true);

        //if (PopulationManager.Instance != null)
        //{
        //    PopulationManager.Instance.StartScenario(currentIndex);
        //}
        //else
        //{
        //    Debug.LogError("PopulationManager instance not found!");
        //}
    }

    private void UpdateVisibility()
    {
        for (int i = 0; i < popups.Count; i++)
            popups[i].SetActive(i == currentIndex);

        for (int i = 0; i < scenrio.Count; i++)
            scenrio[i].SetActive(i == currentIndex);
    }
    public void Reset()
    {
        // Stop all active coroutines to ensure no lingering animations
        StopAllCoroutines();
        _togglebutton.interactable = true;
        // Reset boolean flags
        isWaterRemoved = false;
        hasPopupShown = false;
        currentIndex = 0;

        // Ensure sunlight is ON
        if (mushroomObject != null)
            mushroomObject.SetActive(true);

        // Reset UI Toggle safely
        if (waterToggle != null)
        {
            waterToggle.onValueChanged.RemoveAllListeners(); // Remove old listeners
            waterToggle.isOn = true;
            waterToggle.onValueChanged.AddListener(delegate { ToggleWater(); });
        }
        UpdateWaterLabel();
        // Reset UI Label


        // Reset Popup Panel
        if (popupPanel != null)
            popupPanel.SetActive(false);

        // Hide all popups and scenarios
        for (int i = 0; i < popups.Count; i++)
        {
            if (popups[i] != null)
                popups[i].SetActive(false);
        }
        for (int i = 0; i < scenrio.Count; i++)
        {
            if (scenrio[i] != null)
                scenrio[i].SetActive(false);
        }

        // Activate only the first popup and scenario
        if (popups.Count > 0 && popups[0] != null)
            popups[0].SetActive(false);
        if (scenrio.Count > 0 && scenrio[0] != null)
            scenrio[0].SetActive(true);


        foreach (var gameObject in plants)
        {
            gameObject.SetActive(true);
        }


        Debug.Log("SunlightController has been fully reset!");
    }
    public void OnDisable()
    {
        Reset();
    }
}
