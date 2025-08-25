using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldGeneration
{
    private CropData[] cropData;
    private Transform world;
    private GameObject chunkPrefab;
    private GameObject originalChunkPrefab;
    private int width;
    private int height;
    private int size;
    public WorldGeneration(Transform world, GameObject chunkPrefab, GameObject originalChunkPrefab,
    CropData[] cropData, int width, int height, int size)
    {
        this.world = world;
        this.chunkPrefab = chunkPrefab;
        this.originalChunkPrefab = originalChunkPrefab;
        this.cropData = cropData;
        this.width = width;
        this.height = height;
        this.size = size;
    }
    public Chunk[] GenerateWorld(WorldData worldData)
    {
        List<Chunk> chunks = new List<Chunk>();
        Vector2Int gridCenter = new Vector2Int(width / 2, height / 2);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector2Int gridPos = new Vector2Int(x, y) - gridCenter;
                Vector3 worldPos = new Vector3(gridPos.x * size, -0.5f, gridPos.y * size);
                string key = $"{gridPos.x},{gridPos.y}";
                GameObject prefab = (gridPos == Vector2Int.zero) ? originalChunkPrefab : chunkPrefab;
                GameObject chunkObject = Object.Instantiate(prefab, worldPos, Quaternion.identity, world);
                chunkObject.name = $"Chunk ({gridPos.x},{gridPos.y})";
                RandomCropType(chunkObject);
                if (chunkObject.TryGetComponent(out Chunk chunk))
                {
                    chunks.Add(chunk);
                }
                else
                {
                    Debug.LogWarning("Missing Chunk script");
                }
                if (!worldData.chunks.ContainsKey(key))
                    worldData.chunks[key] = new ChunkData(gridPos == Vector2Int.zero ? 0 : 50);

            }
        }
        return chunks.ToArray();
    }
    private void RandomCropType(GameObject chunkObject)
    {
        CropField cropField = chunkObject.GetComponentInChildren<CropField>(true);
        if (cropField != null && cropData.Length > 0)
        {
            int ranIndex = Random.Range(0, cropData.Length);
            cropField.SetCropType(cropData[ranIndex]);
        }
    }
}
