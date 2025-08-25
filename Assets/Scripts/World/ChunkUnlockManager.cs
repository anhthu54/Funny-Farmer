using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ChunkUnlockManager
{
    private Chunk[] chunks;
    private Transform world;
    private WorldDataManager worldDataManager;
    private WorldData worldData;
    private bool isRained;
    private List<Chunk> unlockedChunks = new List<Chunk>();
    public ChunkUnlockManager(Chunk[] chunks, Transform world, WorldDataManager worldDataManager,
    WorldData worldData)
    {
        this.chunks = chunks;
        this.world = world;
        this.worldDataManager = worldDataManager;
        this.worldData = worldData;
    }

    public void InitializeWorld(GameObject originalChunkPrefab)
    {
        for (int i = 0; i < world.childCount; i++)
        {
            Vector2Int chunkPosGrid = GridHelper.CalculateGridPosition(chunks[i].transform, world);
            string posStr = $"{chunkPosGrid.x},{chunkPosGrid.y}";
            ChunkData data = worldData.chunks[posStr];
            if (chunkPosGrid == Vector2Int.zero)
            {
                chunks[i] = originalChunkPrefab.GetComponent<ChunkOriginal>();
                chunks[i].Initialize(0);
            }
            else if (chunkPosGrid == Vector2Int.right )
            {
                chunks[i].Initialize(0);
                AddUnlockedChunks(chunks[i]);
            }
            else
            {
                chunks[i].Initialize(data.price);
                if (data.price == 0)
                {
                    AddUnlockedChunks(chunks[i]);
                }
            }
        }
    }
    public void AddUnlockedChunks(Chunk chunk)
    {
        if (unlockedChunks.Contains(chunk))
            return;
        unlockedChunks.Add(chunk);
        var pos = GridHelper.CalculateGridPosition(chunk.transform, world);
        string posStr = $"{pos.x},{pos.y}";

        if (worldData.chunks.TryGetValue(posStr, out ChunkData chunkData))
        {
            chunkData.price = chunk.GetPrice();
        }
        worldDataManager.SaveData();
        if (unlockedChunks.Count > 4 && !isRained)
        {
            isRained = true;
            RainManager.instance.StartRain(unlockedChunks);
        }
    }
    public List<Chunk> GetUnlockedChunks()
    {
        return unlockedChunks;
    }
}
