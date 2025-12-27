// using UnityEngine;

// public class GroundTile : MonoBehaviour
// {
//     public GameObject[] sceneryPrefabs;     // Drag tree, house, rock, etc.
//     public int spawnPoints = 6;             // How many forward slots
//     public float spacingZ = 5f;             // Distance between spawns
//     public float spawnChance = 0.6f;        // % chance to spawn each spot
//     public float offsetX = 0f;              // Use for slight X variation

//     void Start()
//     {
//         SpawnScenery();
//     }

//     void SpawnScenery()
//     {
//         for (int i = 0; i < spawnPoints; i++)
//         {
//             if (Random.value > spawnChance) continue;

//             Vector3 spawnPos = transform.position + new Vector3(Random.Range(-offsetX, offsetX), 0, i * spacingZ);
//             GameObject prefab = sceneryPrefabs[Random.Range(0, sceneryPrefabs.Length)];
//             Instantiate(prefab, spawnPos, Quaternion.identity, transform);
//         }
//     }
// }
