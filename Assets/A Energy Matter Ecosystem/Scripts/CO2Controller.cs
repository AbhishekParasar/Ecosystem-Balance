using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // Import TextMeshPro namespace

public class CO2Controller : MonoBehaviour
{
    public GameObject[] plants;  // List of plants in the scene
    public List<GameObject> mushrooms; // List of mushrooms to activate later
    public GameObject co2Sources;
    public Toggle co2Toggle;  // UI Toggle reference
    public TMP_Text co2Label; // TMP Text Label reference
    public GameObject popupPanel;  // UI Panel for one-time popup

    public List<GameObject> popups;
    public List<GameObject> scenrio;

    private bool isCO2Removed = false;  // Initially, CO2 is present
    private bool hasPopupShown = false; // Track if popup has been shown
    private int currentIndex = 0; // Track the current index for popups and scenarios
    public Button _togglebutton;
    private void Start()
    {
        isCO2Removed = false;

        if (co2Toggle != null)
        {
            co2Toggle.isOn = true; // Ensure toggle starts as "ON"
            co2Toggle.onValueChanged.AddListener(delegate { ToggleCO2(); });
        }
        if (_togglebutton != null)
        {
            _togglebutton.interactable = true;
            _togglebutton.onClick.AddListener(RemoveCO2viaButton);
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

        UpdateCO2Label();
    }

    public void ToggleCO2()
    {
        if (isCO2Removed)
        {
            ShowCO2();
        }
        else
        {
            RemoveCO2();
        }
    }

    public void RemoveCO2()
    {
        co2Sources.SetActive(false);
        isCO2Removed = true;

        if (co2Toggle != null)
        {
            co2Toggle.isOn = false; // Update UI toggle
        }

        UpdateCO2Label(); // Update label text

        // Show popup only the first time CO2 is removed
        if (!hasPopupShown && popupPanel != null)
        {
            popupPanel.SetActive(true);
            hasPopupShown = true; // Mark as shown
        }

        StartCoroutine(KillPlantsOneByOne());
    }
    public void RemoveCO2viaButton()
    {

        _togglebutton.interactable = false;
        co2Sources.SetActive(false);
        popupPanel.SetActive(true);
        StartCoroutine(KillPlantsOneByOne());
    }

    public void ShowCO2()
    {
        co2Sources.SetActive(true);
        isCO2Removed = false;

        if (co2Toggle != null)
        {
            co2Toggle.isOn = true; // Update UI toggle
        }

        UpdateCO2Label(); // Update label text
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

    private void UpdateCO2Label()
    {
        if (co2Label != null)
        {
            co2Label.text = isCO2Removed ? "Carbon-dioxide Removed" : "Carbon-dioxide Present";
        }
    }

    private float GetAnimationLength(Animator animator, string animationName)
    {
        if (animator.runtimeAnimatorController == null)
        {
            // Debug.LogError("Animator Controller is missing in " + animator.gameObject.name);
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
        StopAllCoroutines();
        _togglebutton.interactable = true;
        //ToggleCO2();
        isCO2Removed = false;
        hasPopupShown = false;
        currentIndex = 0;
        if (co2Sources != null)
            co2Sources.SetActive(true);
        if (co2Toggle != null)
        {
            co2Toggle.onValueChanged.RemoveAllListeners();
            co2Toggle.isOn = true; // Ensure toggle starts as "ON"
            co2Toggle.onValueChanged.AddListener(delegate { ToggleCO2(); });
        }
        UpdateCO2Label();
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
        Debug.Log("CO2 fully reset");
    }
    private void OnDisable()
    {
        Reset();
    }
}
