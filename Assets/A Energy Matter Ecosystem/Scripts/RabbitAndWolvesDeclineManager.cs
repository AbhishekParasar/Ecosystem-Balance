using System.Collections;

using UnityEngine;

public class WolfDeclinRabbitAndWolvesDeclineManagereScenerio : MonoBehaviour
{
    public GameObject RabitDeclineGroup;
    public GameObject WolfDeclineGroup;
    public float delay=4;
    public void OnEnable()
    {
        StartCoroutine(startScenerio());
    }
    public IEnumerator startScenerio()
    {
        RabitDeclineGroup.SetActive(true);
        WolfDeclineGroup.SetActive(false);
        yield return new WaitForSeconds(delay);
        WolfDeclineGroup.SetActive(true);
        RabitDeclineGroup.SetActive(false);

    }
   

}
