using UnityEngine;

public class Fox : MonoBehaviour
{
    public float normalSpeed = 1.5f;
    public float speed;
    public float energy = 100f;
    public float energyDepletion = 2f;
    public float vision = 20f;
    public float hungerThreshold = 50f;

    private GameObject targetRabbit;
    private Vector3 initialPosition;
    private Quaternion initialRotation;
    public float roamingRadius = 20f;

    private bool isHungry = false;
    private float searchTime = 0f;
    private float maxSearchTime = 5f; // Time limit for finding food

    private string state = "patrolling";
    public GameObject mushroomPrefab;
    void Start()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        speed = normalSpeed;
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
    void Update()
    {
        KeepWithinBounds();
        energy -= energyDepletion * Time.deltaTime;

        if (energy <= 0)
        {
            Debug.Log("Fox died of starvation");
            SpawnMushroom();
            gameObject.SetActive(false);
            //  Destroy(gameObject);
            return;
        }

        CheckHunger(); // Regularly check hunger state

        // State Machine Logic
        switch (state)
        {
            case "find_food":
                speed = normalSpeed * 2f;
                FindFood();
                break;
            case "chasing":
                ChaseRabbit();
                break;
            case "eating":
                Eat();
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
        Debug.Log("Fox is searching for food...");
        GameObject[] rabbits = GameObject.FindGameObjectsWithTag("Rabbit");
        float closestDist = roamingRadius;
        GameObject closestRabbit = null;

        foreach (GameObject rabbit in rabbits)
        {
            float dist = Vector3.Distance(transform.position, rabbit.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                closestRabbit = rabbit;
            }
        }

        if (closestRabbit != null)
        {
            targetRabbit = closestRabbit;
            state = "chasing";
        }
        else
        {
            state = "searching"; // If no rabbit is found, start searching
            searchTime = 0f; // Reset search time
        }
    }

    void SearchForFood()
    {
        searchTime += Time.deltaTime;

        // If max search time is reached, give up and return to patrolling
        if (searchTime >= maxSearchTime)
        {
            Debug.Log("Fox gave up searching and resumed patrolling.");
            state = "patrolling";
            return;
        }

        // Keep moving randomly while searching
        Patrol();

        // Check again if food is available
        FindFood();
    }

    void ChaseRabbit()
    {
        if (targetRabbit == null)
        {
            state = "find_food";
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, targetRabbit.transform.position, speed * Time.deltaTime);
        transform.LookAt(targetRabbit.transform.position);

        if (Vector3.Distance(transform.position, targetRabbit.transform.position) <= 1f)
        {
            state = "eating";
        }
        else if (Vector3.Distance(transform.position, targetRabbit.transform.position) > roamingRadius)
        {
            Debug.Log("Fox lost track of the rabbit.");
            targetRabbit = null;
            state = "find_food";
        }
    }

    void Eat()
    {
        if (targetRabbit == null)
        {
            state = "find_food";
            return;
        }

        Debug.Log("Fox is eating the rabbit.");
        energy = Mathf.Min(energy + 40f, 100f);
        targetRabbit.gameObject.SetActive(false);

        targetRabbit = null;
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
    void ResetRabbitState()
    {
        // Reset state variables
        state = "patrolling";  // Reset to initial state
        energy = 100f;         // Restore full energy
        isHungry = false;      // Reset hunger status
        searchTime = 0f;       // Reset search timer
        targetRabbit=null;    // Remove any targeted grass

        // Reset position and rotation
        transform.position = initialPosition;
        transform.rotation = initialRotation; // Reset rotation
    }
}
