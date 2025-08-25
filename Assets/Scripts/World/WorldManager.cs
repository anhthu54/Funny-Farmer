using System;
using UnityEngine;

public class WorldManager : MonoBehaviour
{
    [SerializeField]
    private Transform world;
    private WorldData worldData;
    private Chunk[] chunks;
    [SerializeField] private CropData[] cropData;
    [SerializeField] private GameObject chunkPrefab;
    [SerializeField] private GameObject originalChunkPrefab;
    private WorldDataManager worldDataManager;
    private WorldGeneration worldGeneration;
    private GridChunkManager gridChunkManager;
    private ChunkUnlockManager chunkUnlockManager;
    private ChunkVisibilityManager chunkVisibilityManager;
    private Action<Chunk> onUpdateMapBoundary;
    private Action<Chunk> onUpdateWorldVisible;
    void Start()
    {
        AudioManager.instance.PlayMusic(SoundType.Background, 1f);
        InitializeWorld();
        GenerateWorld();
        SetUpWorld();
        RegisterAction();
    }
    void OnDestroy()
    {
        Chunk.onChunkUnlock -= chunkUnlockManager.AddUnlockedChunks;
        Chunk.onChunkUnlock -= onUpdateMapBoundary;
        Chunk.onChunkUnlock -= onUpdateWorldVisible;
    }
    private void InitializeWorld()
    {   
        worldDataManager = new WorldDataManager();
        worldGeneration = new WorldGeneration(world, chunkPrefab, originalChunkPrefab, cropData, 10, 10, 4);
    }
    private void GenerateWorld()
    {
        worldData = worldDataManager.LoadData();
        chunks = worldGeneration.GenerateWorld(worldData);
        gridChunkManager = new GridChunkManager(chunks);
        chunkUnlockManager = new ChunkUnlockManager(chunks, world, worldDataManager, worldData);
        chunkUnlockManager.InitializeWorld(originalChunkPrefab);
    }
    private void SetUpWorld()
    {
        var unlockedChunks = chunkUnlockManager.GetUnlockedChunks();
        var gridChunks = gridChunkManager.CreateGridChunk(world);
        gridChunkManager.UpdateMapBoundary();
        chunkVisibilityManager = new ChunkVisibilityManager(unlockedChunks, gridChunks, world);
        chunkVisibilityManager.UpdateWorldVisible();
    }
    private void RegisterAction()
    {
        Chunk.onChunkUnlock += chunkUnlockManager.AddUnlockedChunks;
        onUpdateMapBoundary = (_) => gridChunkManager.UpdateMapBoundary();
        onUpdateWorldVisible = (_) => chunkVisibilityManager.UpdateWorldVisible();
        Chunk.onChunkUnlock += onUpdateMapBoundary;
        Chunk.onChunkUnlock += onUpdateWorldVisible;
    }


}