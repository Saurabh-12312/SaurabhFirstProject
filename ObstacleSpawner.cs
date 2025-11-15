using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject[] obstaclePrefabs;
    [SerializeField] private float spawnRate = 1f; // Spawn interval in seconds
    [SerializeField] private float spawnDistance = 50f;
    [SerializeField] private int maxObstacles = 20;
    
    [Header("Lane Settings")]
    [SerializeField] private float laneWidth = 2.5f;
    [SerializeField] private int numberOfLanes = 3;
    [SerializeField] private float laneStartZ = 80f;
    
    [Header("Obstacle Settings")]
    [SerializeField] private float destroyDistanceZ = -10f; // Destroy obstacles behind this Z
    
    private float currentGameSpeed;
    private float timeSinceLastSpawn = 0f;
    private float currentSpawnRate;
    private bool hasSpawned = false;
    
    private void Start()
    {
        currentGameSpeed = 15f;
        currentSpawnRate = spawnRate;
        timeSinceLastSpawn = spawnRate; // Spawn first obstacle immediately
    }
    
    private void Update()
    {
        timeSinceLastSpawn += Time.deltaTime;
        
        // Spawn obstacles with increasing frequency
        if (timeSinceLastSpawn >= currentSpawnRate)
        {
            SpawnObstacle();
            timeSinceLastSpawn = 0f;
        }
        
        // Destroy obstacles that are too far back
        foreach (Transform child in transform)
        {
            if (child.position.z < destroyDistanceZ)
            {
                Destroy(child.gameObject);
            }
        }
    }
    
    private void SpawnObstacle()
    {
        if (obstaclePrefabs.Length == 0)
        {
            Debug.LogWarning("No obstacle prefabs assigned to ObstacleSpawner!");
            return;
        }
        
        // Randomly choose an obstacle type
        int randomIndex = Random.Range(0, obstaclePrefabs.Length);
        GameObject obstaclePrefab = obstaclePrefabs[randomIndex];
        
        // Randomly choose a lane
        int randomLane = Random.Range(0, numberOfLanes);
        float laneX = (randomLane - 1) * laneWidth;
        
        // Spawn position
        Vector3 spawnPosition = new Vector3(laneX, 0.5f, laneStartZ);
        
        // Instantiate obstacle
        GameObject obstacle = Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
        obstacle.transform.parent = transform;
        
        // Add Rigidbody if not present
        Rigidbody rb = obstacle.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = obstacle.AddComponent<Rigidbody>();
        }
        rb.velocity = new Vector3(0, 0, -currentGameSpeed);
        rb.freezeRotation = true;
    }
    
    public void SetGameSpeed(float newSpeed)
    {
        currentGameSpeed = newSpeed;
        
        // Adjust spawn rate based on speed
        currentSpawnRate = Mathf.Max(0.3f, spawnRate - (newSpeed - 15f) * 0.02f);
        
        // Update velocities of existing obstacles
        foreach (Transform child in transform)
        {
            Rigidbody rb = child.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.velocity = new Vector3(0, 0, -currentGameSpeed);
            }
        }
    }
}
