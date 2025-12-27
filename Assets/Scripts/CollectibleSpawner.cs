using UnityEngine;

public class CollectibleSpawner : MonoBehaviour
{
    public Transform player;
    private float lastRareItemZ = -100f; // prevent frequent rare spawn
    public float rareItemCooldownZ = 100f; // must be at least 100m apart

    [Header("Prefabs")]
    public GameObject coinPrefab;
    public GameObject heartPrefab;
    public GameObject shieldPrefab;
    public GameObject magnetPrefab;

    [Header("Spawn Settings")]
    public float spawnAheadDistance = 100f;
    public float coinGap = 5f;
    public float rareItemChance = 0.05f; // 5% chance
    public float laneOffsetY = 1f;

    private float nextCoinZ;
    private float lastMagnetTriggerZ = 0f;

    [Header("Lanes")]
    public float[] lanePositionsX = new float[] { -2f, 0f, 2f };

    void Start()
    {
        nextCoinZ = player.position.z + 20f;
    }

    void Update()
    {
        float playerZ = player.position.z;

        // Spawn coins continuously ahead
        while (nextCoinZ < playerZ + spawnAheadDistance)
        {
            SpawnCoins(nextCoinZ);

            // Rare item spawn chance
            MaybeSpawnRareItem(nextCoinZ);

            // Check magnet every 500m
            if (playerZ - lastMagnetTriggerZ >= 500f)
            {
                lastMagnetTriggerZ = playerZ;
                SpawnMagnet(nextCoinZ + 10f);

                // Coin trail for 10 seconds worth of run (e.g., 10s * speed = distance)
                float coinTrailDistance = 80f;
                float z = nextCoinZ + 10f;
                while (z < nextCoinZ + 10f + coinTrailDistance)
                {
                    SpawnCoins(z, true);
                    z += coinGap;
                }
            }

            nextCoinZ += coinGap;
        }
    }

    void SpawnCoins(float z, bool includeAllLanes = false)
{
    Quaternion rotation = Quaternion.Euler(90f, 0f, 0f);

    if (includeAllLanes)
    {
        foreach (float x in lanePositionsX)
        {
            if (!SpawnManager.IsOccupied(x, z))
            {
                Vector3 spawnPos = new Vector3(x, laneOffsetY, z);
                Instantiate(coinPrefab, spawnPos, rotation);
                SpawnManager.MarkOccupied(x, z);
            }
        }
    }
    else
    {
        float x = lanePositionsX[Random.Range(0, lanePositionsX.Length)];

        if (!SpawnManager.IsOccupied(x, z))
        {
            Vector3 spawnPos = new Vector3(x, laneOffsetY, z);
            Instantiate(coinPrefab, spawnPos, rotation);
            SpawnManager.MarkOccupied(x, z);
        }
    }
}

void MaybeSpawnRareItem(float z)
{
    if (Random.value < rareItemChance && Mathf.Abs(z - lastRareItemZ) > rareItemCooldownZ)
    {
        float x = lanePositionsX[Random.Range(0, lanePositionsX.Length)];
        if (SpawnManager.IsOccupied(x, z)) return;

        GameObject rare = Random.value < 0.5f ? heartPrefab : shieldPrefab;
        Vector3 spawnPos = new Vector3(x, laneOffsetY, z);
        Quaternion rotation = Quaternion.Euler(90f, 0f, 0f);
        Instantiate(rare, spawnPos, rotation);
        SpawnManager.MarkOccupied(x, z);
        lastRareItemZ = z; // update last rare item position
    }
}


void SpawnMagnet(float z)
{
    float x = lanePositionsX[Random.Range(0, lanePositionsX.Length)];
    if (SpawnManager.IsOccupied(x, z)) return;

    Vector3 spawnPos = new Vector3(x, laneOffsetY, z);
    Quaternion rotation = Quaternion.Euler(90f, 0f, 0f);
    Instantiate(magnetPrefab, spawnPos, rotation);
    SpawnManager.MarkOccupied(x, z);
}

}
