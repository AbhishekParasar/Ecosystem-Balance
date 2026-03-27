using UnityEngine;
using System.Collections;

public class MushroomGrowth : MonoBehaviour
{
    public float growthDuration = 10f; // Time in seconds for full growth
    public Vector3 finalScale = new Vector3(1f, 1f, 1f); // Maximum size
    public Vector3 initialScale = new Vector3(0.1f, 0.1f, 0.1f); // Starting size
    private Coroutine growthCoroutine;

    void OnEnable()
    {
        transform.localScale = initialScale; // Reset to initial scale when enabled
        growthCoroutine = StartCoroutine(GrowMushroom());
    }

    void OnDisable()
    {
        transform.localScale = initialScale; // Reset to initial scale when disabled
        if (growthCoroutine != null)
        {
            StopCoroutine(growthCoroutine); // Stop the growth process if still running
        }
    }

    IEnumerator GrowMushroom()
    {
        float elapsedTime = 0f;

        while (elapsedTime < growthDuration)
        {
            transform.localScale = Vector3.Lerp(initialScale, finalScale, elapsedTime / growthDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.localScale = finalScale; // Ensure final scale is reached
    }
}
