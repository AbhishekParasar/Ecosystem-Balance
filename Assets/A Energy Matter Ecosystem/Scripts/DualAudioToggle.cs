using UnityEngine;
using UnityEngine.UI;

public class DualAudioToggle : MonoBehaviour
{
    public AudioSource audioSource1;  
    public AudioSource audioSource2;  
    public Button muteButton;         
    public Sprite muteSprite;         
    public Sprite unmuteSprite;       

    private float previousVolume1 = 0.4f;
    private float previousVolume2 = 1f;
    private bool isMuted = false;
    private Image buttonImage;         

    void Start()
    {
        if (muteButton != null)
        {
            muteButton.onClick.AddListener(ToggleMute);
            buttonImage = muteButton.GetComponent<Image>(); 
            UpdateButtonSprite();
        }
    }

    public void ToggleMute()
    {
        
        if (audioSource1 != null && audioSource1.gameObject.activeInHierarchy)
        {
            ToggleAudio(audioSource1, ref previousVolume1);
        }
        if (audioSource2 != null && audioSource2.gameObject.activeInHierarchy)
        {
            ToggleAudio(audioSource2, ref previousVolume2);
        }

        isMuted = !isMuted;
        UpdateButtonSprite(); 
    }

    private void ToggleAudio(AudioSource audioSource, ref float previousVolume)
    {
        if (isMuted)
        {
            audioSource.volume = previousVolume; 
        }
        else
        {
            previousVolume = audioSource.volume; 
            audioSource.volume = 0; 
        }
    }

    private void UpdateButtonSprite()
    {
        if (buttonImage != null)
        {
            buttonImage.sprite = isMuted ? muteSprite : unmuteSprite;
        }
    }
}
