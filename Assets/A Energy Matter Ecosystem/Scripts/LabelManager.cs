using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LabelManager : MonoBehaviour
{
    public List<GameObject> popups;
    public List<GameObject> mainpopups;
    public Button nextButton;
    
    public bool allObjectvisible;
    public GameObject PopupClickonLABEL;

    [SerializeField]
    private List<GameObject> _energyButtomsPopups;

    [SerializeField]
    private List<GameObject> _energyButtoms;

    [SerializeField]
    private List<GameObject> _matterButtoms;

    [SerializeField]
    public Button _energyNextButton;

    [SerializeField] private AudioSource energyTitleAudioSource;
    

    public void Start()
    {
        nextButton.gameObject.SetActive(false); // Hide next button initially
        _energyNextButton.gameObject.SetActive(false);
        foreach (GameObject g in _energyButtoms)
        {
            g.SetActive(true);
        }

        foreach (GameObject g in _matterButtoms)
        {
            g.SetActive(false);
        }
        CheckPopupsState();
        Invoke("EnableEnergyFlowNextStep", energyTitleAudioSource.clip.length);
    }

    void EnableEnergyFlowNextStep()
    {
        PopupClickonLABEL.SetActive(true);
    }    

    public void CheckPopupsState()
    {
        // Check if all Energy popups are active
        bool allActive = true;
        foreach (GameObject popup in _energyButtomsPopups)
        {
            if (!popup.activeSelf) // If any popup is inactive
            {
                allActive = false;
                break;
            }
        }

        // Set nextButton active if all popups are active
        _energyNextButton.gameObject.SetActive(allActive);
    }

    public void CheckAllPopupState()
    {
        // Check if all popups are active
        bool allActive = true;
        foreach (GameObject popup in popups)
        {
            if (!popup.activeSelf) // If any popup is inactive
            {
                allActive = false;
                break;
            }
        }

        // Set nextButton active if all popups are active
        nextButton.gameObject.SetActive(allActive);
    }

    public void Reset()
    {
        allObjectvisible = false;
        for (int i = 0; i < popups.Count; i++)
        {
            popups[i].SetActive(false);
        }
        for (int i = 0; i < mainpopups.Count; i++)
        {
            if (i == (mainpopups.Count))
          
            {
                mainpopups[i].SetActive(false);
            }
           

        }
        mainpopups[9].SetActive(true);
    }

    public void OnDisable()
    {
        Reset();
    }

    public void EnableMatterButtons()
    {
        foreach(GameObject g in _energyButtoms)
        {
            g.SetActive(false);
        }

        foreach (GameObject g in _matterButtoms)
        {
            g.SetActive(true);
        }

        _energyNextButton.gameObject.SetActive(false);
    }

    public void DisableMatterButtons()
    {
        foreach (GameObject g in _energyButtoms)
        {
            g.SetActive(false);
        }

        foreach (GameObject g in _matterButtoms)
        {
            g.SetActive(false);
        }

        _energyNextButton.gameObject.SetActive(false);
    }
}
