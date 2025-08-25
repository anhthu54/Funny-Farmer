using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridChunkManager
{
    private Chunk[] chunks;
    private Dictionary<Vector2Int, Chunk> gridChunks = new Dictionary<Vector2Int, Chunk>();
    public GridChunkManager(Chunk[] chunks)
    {
        this.chunks = chunks;
    }
    public Dictionary<Vector2Int, Chunk> CreateGridChunk(Transform world)
    {
        foreach (Chunk chunk in chunks)
        {
            Vector2Int pos = GridHelper.CalculateGridPosition(chunk.transform, world);
            if (!gridChunks.ContainsKey(pos))
                gridChunks.Add(pos, chunk);
            else
                Debug.LogWarning($"duplicate chunk {pos}");
        }
        return gridChunks;
    }
    public void UpdateMapBoundary()
    {
        foreach (KeyValuePair<Vector2Int, Chunk> value in gridChunks)
        {
            Vector2Int pos = value.Key;
            Chunk chunk = value.Value;
            Wall wall = chunk.GetComponent<Wall>();

            bool leftOpen = !gridChunks.TryGetValue(pos + Vector2Int.left, out Chunk chunkLeft) || chunkLeft.GetStatus();
            bool upOpen = !gridChunks.TryGetValue(pos + Vector2Int.up, out Chunk chunkUp) || chunkUp.GetStatus();
            bool rightOpen = !gridChunks.TryGetValue(pos + Vector2Int.right, out Chunk chunkRight) || chunkRight.GetStatus();
            bool downOpen = !gridChunks.TryGetValue(pos + Vector2Int.down, out Chunk chunkDown) || chunkDown.GetStatus();

            wall.SetWall(Direction.Left, leftOpen);
            wall.SetWall(Direction.Up, upOpen);
            wall.SetWall(Direction.Right, rightOpen);
            wall.SetWall(Direction.Down, downOpen);

            if (leftOpen && chunkLeft != null)
                chunkLeft.GetComponent<Wall>().SetWall(Direction.Right, true);
            if (upOpen && chunkUp != null)
                chunkUp.GetComponent<Wall>().SetWall(Direction.Down, true);
            if (rightOpen && chunkRight != null)
                chunkRight.GetComponent<Wall>().SetWall(Direction.Left, true);
            if (downOpen && chunkDown != null)
                chunkDown.GetComponent<Wall>().SetWall(Direction.Up, true);
        }
    }

}
