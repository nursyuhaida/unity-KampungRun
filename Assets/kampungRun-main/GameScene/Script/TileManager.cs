// using UnityEngine;
// using System.Collections.Generic;

// public class TileManager : MonoBehaviour
// {
//     [Header("Tile Prefabs")]
//     public GameObject centerTilePrefab;
//     public GameObject leftTilePrefab;
//     public GameObject rightTilePrefab;

//     [Header("Player Settings")]
//     public Transform player;
//     public float tileLength = 30f;
//     public int numberOfTiles = 5;

//     [Header("Side Tile Offsets")]
//     public float sideTileOffsetX = 6f; // Distance from center to left/right

//     private float spawnZ = 0f;
//     private List<GameObject> activeCenterTiles = new List<GameObject>();

//     void Start()
//     {
//         for (int i = 0; i < numberOfTiles; i++)
//             SpawnTile();
//     }

//     void Update()
//     {
//         if (player.position.z - 35 > spawnZ - numberOfTiles * tileLength)
//         {
//             SpawnTile();
//             DeleteTile();
//         }
//     }

//     void SpawnTile()
//     {
//         // Center tile (player runs here)
//         Vector3 centerPos = new Vector3(0, 0, spawnZ);
//         GameObject centerTile = Instantiate(centerTilePrefab, centerPos, Quaternion.identity);
//         activeCenterTiles.Add(centerTile);

//         // Left tile (scenery)
//         Vector3 leftPos = new Vector3(-sideTileOffsetX, 0, spawnZ);
//         Instantiate(leftTilePrefab, leftPos, Quaternion.identity);

//         // Right tile (scenery)
//         Vector3 rightPos = new Vector3(sideTileOffsetX, 0, spawnZ);
//         Instantiate(rightTilePrefab, rightPos, Quaternion.identity);

//         spawnZ += tileLength;
//     }

//     void DeleteTile()
//     {
//         Destroy(activeCenterTiles[0]);
//         activeCenterTiles.RemoveAt(0);

//         // Optional: If your side tiles are temporary too, destroy them here with tags or tracking
//     }
// }
