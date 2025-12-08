using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] private PlayerController player;   
    [SerializeField] private GameObject[] obstaclePrefabs;
    [SerializeField] private float spawnDistance = 40f; 
    [SerializeField] private float spawnInterval = 2f; 
    [SerializeField] private float laneWidth = 4f;  
    [SerializeField] private float destroyBehindDistance = 20f;
    [SerializeField] private GameObject[] bonusPrefabs;
    [SerializeField] [Range(0f, 1f)] private float bonusChance = 0.2f;
    [SerializeField] private float spawnIntervalDecreasePerSecond = 0.05f;
    [SerializeField] private float minSpawnInterval = 0.7f;

    private float timer = 0f;

    private void Update()
    {
        if (player == null || obstaclePrefabs.Length == 0) return;

        spawnInterval = Mathf.Max(
            minSpawnInterval,
            spawnInterval - spawnIntervalDecreasePerSecond * Time.deltaTime
        );

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnObject();
        }

        CleanupObstacles();
    }

    private void SpawnObject()
{
    if (player == null) return;

    // Выбор линии
    int lane = Random.Range(0, 3);          // 0,1,2
    float x = (lane - 1) * laneWidth;       // -laneWidth, 0, +laneWidth
    float z = player.transform.position.z + spawnDistance;
    Vector3 spawnPos = new Vector3(x, 1.0f, z); // Y подстрой под свои бонусы/препятствия

    bool canSpawnBonus = bonusPrefabs != null && bonusPrefabs.Length > 0;
    bool spawnBonus = canSpawnBonus && Random.value < bonusChance;

    if (spawnBonus)
    {
        int bi = Random.Range(0, bonusPrefabs.Length);
        var bonusPrefab = bonusPrefabs[bi];
        if (bonusPrefab != null)
            Instantiate(bonusPrefab, spawnPos, Quaternion.identity);
    }
    else
    {
        int oi = Random.Range(0, obstaclePrefabs.Length);
        var obstaclePrefab = obstaclePrefabs[oi];
        if (obstaclePrefab != null)
            Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
    }
}


    private void CleanupObstacles()
    {
        float minZ = player.transform.position.z - destroyBehindDistance;

        foreach (var obstacle in GameObject.FindGameObjectsWithTag("Obstacle"))
        {
            if (obstacle.transform.position.z < minZ)
            {
                Destroy(obstacle);
            }
        }
    }
}
