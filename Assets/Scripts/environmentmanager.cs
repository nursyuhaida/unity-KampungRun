using UnityEngine;

public class EnvironmentLooper : MonoBehaviour
{
    public Transform player;
    public GameObject[] tiles;
    public float tileLength = 50f;

    void Update()
    {
        foreach (GameObject tile in tiles)
        {
            // Check if tile is fully behind the player
            if (player.position.z - tile.transform.position.z > tileLength)
            {
                // Find the tile that is currently farthest ahead
                float maxZ = float.MinValue;
                foreach (GameObject t in tiles)
                {
                    if (t.transform.position.z > maxZ)
                        maxZ = t.transform.position.z;
                }

                // Move this tile in front of the farthest one
                Vector3 pos = tile.transform.position;
                pos.z = maxZ + tileLength;
                tile.transform.position = pos;
            }
        }
        foreach (GameObject tile in tiles)
        {
            Debug.DrawLine(tile.transform.position, tile.transform.position + Vector3.up * 5, Color.red);
        }

    }
}
