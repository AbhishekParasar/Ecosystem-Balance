using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // Import TextMeshPro namespace

public class SunlightController : MonoBehaviour
{
    public List<GameObject> plants;  // List of plants in the scene
    public List<GameObject> mushrooms; // List of mushrooms to activate later
    public GameObject sunlightSources;
    public Toggle sunlightToggle;  // UI Toggle reference
    public TMP_Text sunlightLabel; // TMP Text Label reference
    public GameObject popupPanel;  // UI Panel for one-time popup
    public GameObject movetonextpopup;
    public List<GameObject> popups;
    public List<GameObject> scenrio;

    private bool isSunlightOff = false;  // Initially, sunlight is ON
    private bool hasPopupShown = false; // Track if popup has been shown
    private int currentIndex = 0; // Track the current index for popups and scenarios
    public Button _togglebutton;
    private void Start()
    {
        isSunlightOff = false;

        if (sunlightToggle != null)
        {
            sunlightToggle.isOn = true; // Ensure toggle starts as "ON"
            sunlightToggle.onValueChanged.AddListener(delegate { ToggleSunlight(); });
        }
        if(_togglebutton!=null)
        {
            _togglebutton.interactable = true;
            _togglebutton.onClick.AddListener(offSunlightoffOnbutton);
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

        UpdateSunlightLabel();
    }

    public void ToggleSunlight()
    {
        if (isSunlightOff)
        {
            ShowSunlightOn();
        }
        else
        {
            ShowSunlightOff();
        }
    }

    public void ShowSunlightOff()
    {
        sunlightSources.SetActive(false);
        isSunlightOff = true;

        if (sunlightToggle != null)
        {
            sunlightToggle.isOn = false; // Update UI toggle
        }

        UpdateSunlightLabel(); // Update label text

        // Show popup only the first time sunlight is turned off
        if (!hasPopupShown && popupPanel != null)
        {
            popupPanel.SetActive(true);
            hasPopupShown = true; // Mark as shown
        }

        StartCoroutine(KillPlantsOneByOne());
    }
   public void offSunlightoffOnbutton()
    {
        sunlightSources.SetActive(false);
        popupPanel.SetActive(true);
        StartCoroutine(KillPlantsOneByOne());
        _togglebutton.interactable = false;
    }

    public void ShowSunlightOn()
    {
        sunlightSources.SetActive(true);
        isSunlightOff = false;

        if (sunlightToggle != null)
        {
            sunlightToggle.isOn = true; // Update UI toggle
        }

        UpdateSunlightLabel(); // Update label text
        StartCoroutine(RegrowPlants());
    }

    private IEnumerator KillPlantsOneByOne()
    {
        int plantDeathCount = 0; // Counter to track how many plants have died
        int mushroomIndex = 0; // Track which mushroom to activate next

        foreach (GameObject plant in plants)
        {
            if (plant != null)
            {
                Animator plantAnimator = plant.transform.GetChild(0).GetComponent<Animator>();
                Debug.Log(plant.transform.GetChild(0).name + "Wilt ");
                Debug.Log("Animator Calling");
                if (plantAnimator != null)
                {
                    Debug.Log("Play wilt animation");
                    plantAnimator.SetTrigger("Wilt"); // Play the Wilt animation
                    yield return new WaitForSeconds(GetAnimationLength(plantAnimator, "Wilt")); // Wait for animation to finish
                }
                else
                {
                    Debug.Log("Plant animator not found");
                }

                plant.SetActive(false); // Hide the plant after animation
                plantDeathCount++; // Increment plant death counter


            }

            yield return new WaitForSeconds(3f); // Delay before affecting the next plant
        }
    }

    private void ActivateMushroom(int index)
    {
        if (index < mushrooms.Count && mushrooms[index] != null)
        {
            mushrooms[index].SetActive(true); // Activate mushroom
            Animator mushroomAnimator = mushrooms[index].GetComponent<Animator>();

            if (mushroomAnimator != null)
            {
                Debug.Log("Play spawn animation for mushroom");
                mushroomAnimator.SetTrigger("Spawn"); // Play mushroom spawn animation
            }
        }
    }

    private IEnumerator RegrowPlants()
    {
        // Deactivate mushrooms when plants regrow
        foreach (GameObject mushroom in mushrooms)
        {
            if (mushroom != null)
                mushroom.SetActive(false);
        }

        foreach (GameObject plant in plants)
        {
            if (plant != null)
            {
                plant.SetActive(true); // Reactivate plant
                Animator plantAnimator = plant.transform.GetChild(0).GetComponent<Animator>();
                Debug.Log(plant.transform.GetChild(0).name + "Grow ");
                if (plantAnimator != null)
                {
                    Debug.Log("Play grow animation");
                    plantAnimator.SetTrigger("Grow"); // Play the Grow animation
                    yield return new WaitForSeconds(GetAnimationLength(plantAnimator, "Grow"));
                }
            }
        }
    }

    private void UpdateSunlightLabel()
    {
        if (sunlightLabel != null)
        {
            sunlightLabel.text = isSunlightOff ? "Sunlight OFF" : "Sunlight ON";
        }
    }

    private void ClosePopup()
    {
        if (popupPanel != null)
        {
            popupPanel.SetActive(false);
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
            Debug.Log("Checking animation: " + clip.name);
            if (clip.name == animationName)
            {
                return clip.length;
            }
        }
        // Debug.LogError("Animation '" + animationName + "' not found in " + animator.gameObject.name);
        return 3.0f;
    }

    // Next button event to switch popups and scenarios
    public void ShowNextPopup()
    {
        // Disable current elements
        if (currentIndex < popups.Count)
            popups[currentIndex].SetActive(false);
        if (currentIndex < scenrio.Count)
            scenrio[currentIndex].SetActive(false);

        // Move to next index
        currentIndex++;

        // Check for overflow
        if (currentIndex >= popups.Count || currentIndex >= scenrio.Count)
            currentIndex = 0;  // Loop back to start

        // Enable next elements
        if (currentIndex < popups.Count)
            popups[currentIndex].SetActive(true);
        if (currentIndex < scenrio.Count)
            scenrio[currentIndex].SetActive(true);


    }

    private void UpdateVisibility()
    {
        // Show only the first index elements and hide others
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
        isSunlightOff = false;
        hasPopupShown = false;
        currentIndex = 0;

        // Ensure sunlight is ON
        if (sunlightSources != null)
            sunlightSources.SetActive(true);

        // Reset UI Toggle safely
        if (sunlightToggle != null)
        {
            sunlightToggle.onValueChanged.RemoveAllListeners(); // Remove old listeners
            sunlightToggle.isOn = true;
            sunlightToggle.onValueChanged.AddListener(delegate { ToggleSunlight(); });
        }

        // Reset UI Label
        UpdateSunlightLabel();

        // Reset Popup Panel
        if (popupPanel != null)
            popupPanel.SetActive(false);

        // Hide all popups and scenarios
        for (int i = 0; i < popups.Count; i++)
        {
            if (popups[i] != null)
                popups[i].SetActive(false);
        }
        movetonextpopup.SetActive(false);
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
