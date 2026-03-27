using UnityEngine;
using System.Collections;

public class Rabbit : MonoBehaviour
{
    public float normalSpeed = 1.2f;
    public float speed;
    public float energy = 100f;
    public float energyDepletion = 1.5f;
    public float vision = 15f;
    public float hungerThreshold = 50f;

    private GameObject targetGrass;
    private Vector3 initialPosition;
    private Quaternion initialRotation;
    public float roamingRadius = 15f;

    private bool isHungry = false;
    private float searchTime = 0f;
    private float maxSearchTime = 5f;

    private string state = "patrolling";
    public float stopDistance = 0.5f; // Distance to stop near the grass
    public float eatingDuration = 4f; // Time taken to eat the grass

    public GameObject mushroomPrefab; // Mushroom prefab to spawn on death

    void Start()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        speed = normalSpeed;
    }

    void Update()
    {
        KeepWithinBounds();
        energy -= energyDepletion * Time.deltaTime;

        if (energy <= 0)
        {
            Debug.Log("Rabbit died of starvation");
            SpawnMushroom();
            gameObject.SetActive(false); // Disable instead of destroy
            return;
        }

        CheckHunger();

        switch (state)
        {
            case "find_food":
                speed = normalSpeed * 1.5f;
                FindFood();
                break;
            case "chasing":
                MoveToGrass();
                break;
            case "eating":
                // Eating handled in coroutine
                break;
            case "searching":
                SearchForFood();
                break;
            case "patrolling":
                speed = normalSpeed;
                Patrol();
                break;
            default:
                state = "patrolling";
                break;
        }
    }

    void CheckHunger()
    {
        isHungry = energy <= hungerThreshold;
        if (isHungry && state == "patrolling")
        {
            state = "find_food";
        }
    }

    void FindFood()
    {
        Debug.Log("Rabbit is searching for grass...");
        GameObject[] grasses = GameObject.FindGameObjectsWithTag("Grass");
        float closestDist = roamingRadius;
        GameObject closestGrass = null;

        foreach (GameObject grass in grasses)
        {
            float dist = Vector3.Distance(transform.position, grass.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                closestGrass = grass;
            }
        }

        if (closestGrass != null)
        {
            targetGrass = closestGrass;
            state = "chasing";
        }
        else
        {
            state = "searching";
            searchTime = 0f;
        }
    }

    void SearchForFood()
    {
        searchTime += Time.deltaTime;

        if (searchTime >= maxSearchTime)
        {
            Debug.Log("Rabbit gave up searching and resumed patrolling.");
            state = "patrolling";
            return;
        }

        Patrol();
        FindFood();
    }

    void MoveToGrass()
    {
        if (targetGrass == null)
        {
            state = "find_food";
            return;
        }

        float distanceToGrass = Vector3.Distance(transform.position, targetGrass.transform.position);

        if (distanceToGrass > stopDistance)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetGrass.transform.position, speed * Time.deltaTime);
            transform.LookAt(targetGrass.transform.position);
        }
        else
        {
            state = "eating";
            StartCoroutine(EatGrass());
        }
    }

    IEnumerator EatGrass()
    {
        Debug.Log("Rabbit is eating the grass...");
        yield return new WaitForSeconds(eatingDuration);

        if (targetGrass != null)
        {
            //   Destroy(targetGrass);
            targetGrass.SetActive(false);

            targetGrass = null;
            energy = Mathf.Min(energy + 30f, 100f);
        }

        isHungry = false;
        state = "patrolling";
    }

    void Patrol()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
        transform.Rotate(0, Random.Range(-30, 30) * Time.deltaTime, 0);
    }

    void KeepWithinBounds()
    {
        if (Vector3.Distance(transform.position, initialPosition) > roamingRadius)
        {
            Vector3 directionToCenter = (initialPosition - transform.position).normalized;
            transform.LookAt(transform.position + directionToCenter);
            transform.position += directionToCenter * Time.deltaTime * speed;
        }
    }

    void SpawnMushroom()
    {
        if (mushroomPrefab != null)
        {
            Instantiate(mushroomPrefab, transform.position, Quaternion.identity);
            Debug.Log("Mushroom spawned at rabbit's death location.");
        }
        else
        {
            Debug.LogWarning("Mushroom prefab is not assigned.");
        }
    }
    void OnDisable()
    {
        ResetRabbitState();
    }

    void ResetRabbitState()
    {
        // Reset state variables
        state = "patrolling";  // Reset to initial state
        energy = 100f;         // Restore full energy
        isHungry = false;      // Reset hunger status
        searchTime = 0f;       // Reset search timer
        targetGrass = null;    // Remove any targeted grass

        // Reset position and rotation
        transform.position = initialPosition;
        transform.rotation = initialRotation; // Reset rotation
    }
}
