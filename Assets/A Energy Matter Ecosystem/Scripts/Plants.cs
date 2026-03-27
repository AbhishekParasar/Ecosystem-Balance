using System.Collections;
using UnityEngine;

public class Plants : MonoBehaviour
{
    public Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        animator.Play("Idle"); // Start with Idle state
    }

    public void StartWilting()
    {
        animator.SetTrigger("Wilting"); // Play wilting animation
    }
}