using UnityEngine;
using System.Collections.Generic;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject[] obstaclePrefabs;
    public Transform player;
    public float spawnAheadDistance = 100f;  // How far ahead to spawn
    public float spawnGap = 5f;             // Gap between each spawn
    private float nextSpawnZ;

    public float[] lanePositionsX = new float[] { -2f, 0f, 2f };

    private void Start()
    {
        nextSpawnZ = player.position.z + 30f;  // Start spawning a bit ahead
    }

    private void Update()
    {
        // Continuously spawn obstacles ahead until the nextSpawnZ is beyond spawnAheadDistance
        while (nextSpawnZ < player.position.z + spawnAheadDistance)
        {
            SpawnObstacle(nextSpawnZ);
            nextSpawnZ += spawnGap; // Move to next spawn point
        }
    }

    void SpawnObstacle(float z)
    {
    if (obstaclePrefabs.Length == 0 || player == null) return;

    float x = lanePositionsX[Random.Range(0, lanePositionsX.Length)];

    // Mark first to avoid collectibles racing to it
    if (SpawnManager.IsOccupied(x, z)) return;
    SpawnManager.MarkOccupied(x, z); 

    int prefabIndex = Random.Range(0, obstaclePrefabs.Length);
    float originalY = obstaclePrefabs[prefabIndex].transform.position.y;
    Vector3 spawnPos = new Vector3(x, originalY, z);

    Instantiate(obstaclePrefabs[prefabIndex], spawnPos, obstaclePrefabs[prefabIndex].transform.rotation);
    }

}
