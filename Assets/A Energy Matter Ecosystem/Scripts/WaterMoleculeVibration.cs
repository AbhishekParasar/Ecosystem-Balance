using UnityEngine;

public class WaterMoleculeVibration : MonoBehaviour
{
    [Header("Prefab Settings")]
    [SerializeField] private GameObject moleculePrefab;
    [SerializeField] private int moleculeCount = 10;

    [Header("Vibration Settings")]
    [SerializeField] private float vibrationIntensity = 0.02f;
    [SerializeField] private float vibrationSpeed = 5.0f;

    [Header("Flow Settings")]
    [SerializeField] private float flowSpeed = 1.0f;   // Speed of gas-like motion
    [SerializeField] private float flowMagnitude = 1.0f; // Max allowed movement from start position
    [SerializeField] private float cohesionStrength = 0.5f; // Pulls molecules back toward the center

    [Header("Rotation Settings")]
    [SerializeField] private float rotationIntensity = 2.0f;

    private GameObject[] molecules;
    private Vector3[] originalPositions;
    private float[] noiseOffsetsX, noiseOffsetsY, noiseOffsetsZ;

    void Start()
    {
        if (moleculePrefab == null)
        {
            Debug.LogError("Molecule Prefab is not assigned!");
            return;
        }

        molecules = new GameObject[moleculeCount];
        originalPositions = new Vector3[moleculeCount];
        noiseOffsetsX = new float[moleculeCount];
        noiseOffsetsY = new float[moleculeCount];
        noiseOffsetsZ = new float[moleculeCount];

        for (int i = 0; i < moleculeCount; i++)
        {
            Vector3 spawnPosition = transform.position + Random.insideUnitSphere * 0.5f;
            molecules[i] = Instantiate(moleculePrefab, spawnPosition, Random.rotation, transform);

            originalPositions[i] = molecules[i].transform.position;

            noiseOffsetsX[i] = Random.Range(0f, 100f);
            noiseOffsetsY[i] = Random.Range(0f, 100f);
            noiseOffsetsZ[i] = Random.Range(0f, 100f);
        }
    }

    void LateUpdate()
    {
        Vector3 centerOfMass = Vector3.zero;

        // Calculate center of all molecules
        for (int i = 0; i < moleculeCount; i++)
        {
            if (molecules[i] != null)
            {
                centerOfMass += molecules[i].transform.position;
            }
        }
        centerOfMass /= moleculeCount;

        for (int i = 0; i < moleculeCount; i++)
        {
            if (molecules[i] == null) continue;

            // Smooth vibration using Perlin noise
            Vector3 vibration = new Vector3(
                (Mathf.PerlinNoise(Time.time * vibrationSpeed, noiseOffsetsX[i]) - 0.5f) * vibrationIntensity,
                (Mathf.PerlinNoise(Time.time * vibrationSpeed, noiseOffsetsY[i]) - 0.5f) * vibrationIntensity,
                (Mathf.PerlinNoise(Time.time * vibrationSpeed, noiseOffsetsZ[i]) - 0.5f) * vibrationIntensity
            );

            // Natural gas-like movement with Perlin Noise
            Vector3 flow = new Vector3(
                (Mathf.PerlinNoise(Time.time * flowSpeed, noiseOffsetsX[i]) - 0.5f) * flowMagnitude,
                (Mathf.PerlinNoise(Time.time * flowSpeed, noiseOffsetsY[i]) - 0.5f) * flowMagnitude,
                (Mathf.PerlinNoise(Time.time * flowSpeed, noiseOffsetsZ[i]) - 0.5f) * flowMagnitude
            );

            // Keep molecules from drifting too far from the center
            Vector3 cohesionForce = (centerOfMass - molecules[i].transform.position) * cohesionStrength * Time.deltaTime;

            // Final position update
            molecules[i].transform.position = originalPositions[i] + vibration + flow + cohesionForce;

            // Randomized smooth rotation
            molecules[i].transform.Rotate(
                rotationIntensity * (Random.value - 0.5f) * Time.deltaTime * 10f,
                rotationIntensity * (Random.value - 0.5f) * Time.deltaTime * 10f,
                rotationIntensity * (Random.value - 0.5f) * Time.deltaTime * 10f
            );
        }
    }
}
