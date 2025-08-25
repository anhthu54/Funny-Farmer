using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChunkVisibilityManager 
{
    private List<Chunk> unlockedChunks;
    private Dictionary<Vector2Int, Chunk> gridChunks = new Dictionary<Vector2Int, Chunk>();
    private Transform world;
    private static readonly Vector2Int[] direction = new Vector2Int[] {
        Vector2Int.left,
        Vector2Int.up,
        Vector2Int.right,
        Vector2Int.down
    };

    public ChunkVisibilityManager(List<Chunk> unlockedChunks, Dictionary<Vector2Int, Chunk>
    gridChunks, Transform world)
    {
        this.unlockedChunks = unlockedChunks;
        this.gridChunks = gridChunks;
        this.world = world;
    }
    private HashSet<Vector2Int> GetVisibleChunks()
    {
        HashSet<Vector2Int> visibleChunkPos = new HashSet<Vector2Int>();
        foreach (var dir in direction)
        {
            if (gridChunks.ContainsKey(dir))
            {
                visibleChunkPos.Add(dir);
            }
        }
        foreach (var chunk in unlockedChunks)
        {
            var pos = GridHelper.CalculateGridPosition(chunk.transform, world);
            visibleChunkPos.Add(pos);
            foreach (var dir in direction)
            {
                var neighborPos = pos + dir;
                if (gridChunks.ContainsKey(neighborPos))
                {
                    visibleChunkPos.Add(neighborPos);
                }
            }
        }
        return visibleChunkPos;
    }
    public void UpdateWorldVisible()
    {
        var visibleChunkPos = GetVisibleChunks(); 
        foreach (var chunk in gridChunks)
        {
            bool isVisible = visibleChunkPos.Contains(chunk.Key);
            GameObject chunkObject = chunk.Value.gameObject;
            if (isVisible != chunkObject.activeSelf)
            {
                chunkObject.SetActive(isVisible);
            }
        }
    } 
}
