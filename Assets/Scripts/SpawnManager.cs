using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    private static HashSet<string> occupiedPositions = new HashSet<string>();

    public static bool IsOccupied(float x, float z)
    {
        string key = $"{x}:{Mathf.RoundToInt(z)}";
        return occupiedPositions.Contains(key);
    }

    public static void MarkOccupied(float x, float z)
    {
        string key = $"{x}:{Mathf.RoundToInt(z)}";
        occupiedPositions.Add(key);
    }

    public static void ClearAll()
    {
        occupiedPositions.Clear();
    }
}
