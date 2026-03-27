using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MushroomController : MonoBehaviour
{
    public GameObject[] mushrooms; // Assign in Inspector
    public float delayBetweenDeath = 10f; // Time between each mushroom dying
    private Coroutine killRoutine; // Store the coroutine reference

    void OnEnable()
    {
        killRoutine = StartCoroutine(KillMushrooms());
    }

    IEnumerator KillMushrooms()
    {
        foreach (GameObject mushroom in mushrooms)
        {
            if (mushroom == null) continue; // Ensure no null reference

            Animator animator = mushroom.GetComponent<Animator>();

            if (animator != null)
            {
                Debug.Log("Playing Die animation for: " + mushroom.name);
                animator.SetBool("Die", true); // Trigger die animation

                // Get the animation clip length
                float animationLength = GetAnimationLength(animator, "Die");
                yield return new WaitForSeconds(animationLength); // Wait for animation to finish
                mushroom.SetActive(false); // Hide mushroom after animation
            }
            else
            {
                Debug.Log("Animator not found on: " + mushroom.name);
            }

            yield return new WaitForSeconds(delayBetweenDeath); // Wait before next mushroom
        }
    }

    float GetAnimationLength(Animator animator, string stateName)
    {
        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == stateName)
            {
                return clip.length;
            }
        }
        return 1f; // Default wait time if animation not found
    }

    void OnDisable()
    {
        if (killRoutine != null)
        {
            StopCoroutine(killRoutine); // Stop the coroutine when disabled
            killRoutine = null;
        }

        // Reset mushrooms to their original state
        foreach (GameObject mushroom in mushrooms)
        {
            if (mushroom != null)
            {
                mushroom.SetActive(true); // Reactivate mushrooms
                Animator animator = mushroom.GetComponent<Animator>();
                if (animator != null)
                {
                    animator.SetBool("Die", false); // Reset animation state
                }
            }
        }
    }
}
