using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] private PlayerController player;   
    [SerializeField] private GameObject[] obstaclePrefabs;
    [SerializeField] private float spawnDistance = 40f; 
    [SerializeField] private float spawnInterval = 2f; 
    [SerializeField] private float laneWidth = 4f;  
    [SerializeField] private float destroyBehindDistance = 20f; 

    private float timer = 0f;

    private void Update()
    {
        if (player == null || obstaclePrefabs.Length == 0) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnObstacle();
        }

        CleanupObstacles();
    }

    private void SpawnObstacle()
    {
        int lane = Random.Range(0, 3);

        float x = (lane - 1) * laneWidth;
        float z = player.transform.position.z + spawnDistance;
        Vector3 spawnPos = new Vector3(x, 0.5f, z); 

        int index = Random.Range(0, obstaclePrefabs.Length);
        Instantiate(obstaclePrefabs[index], spawnPos, Quaternion.identity);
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
