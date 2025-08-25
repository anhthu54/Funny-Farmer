using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GridHelper
{
    public static Vector2Int CalculateGridPosition(Transform worldPos, Transform origin, int cellSize = 4)
    {
        Vector3 pos = worldPos.position - origin.position;
        int x = Mathf.RoundToInt(pos.x / cellSize);
        int z = Mathf.RoundToInt(pos.z / cellSize);
        return new Vector2Int(x, z);
    }

    public static string ToKey(Vector2Int pos)
    {
        return $"{pos.x},{pos.y}";
    }
}
