using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;

public class WorldDataManager
{
    private WorldData worldData;
    private Transform worldOrigin;
    private ChunkData chunkData;
    #if UNITY_WEBGL
        private readonly string dataKey = "WorldData";
    #else
        private readonly string dataPath = Path.Combine(Application.persistentDataPath, "WorldData.json");
    #endif

    public WorldData LoadData()
    {
    #if UNITY_WEBGL
        string data = PlayerPrefs.GetString(dataKey, "");
        if (string.IsNullOrEmpty(data))
            worldData = new WorldData();
        else
            worldData = JsonConvert.DeserializeObject<WorldData>(data) ?? new WorldData();
    #else
        if (File.Exists(dataPath))
        {
            string data = File.ReadAllText(dataPath);
            worldData = JsonConvert.DeserializeObject<WorldData>(data) ?? new WorldData();
        }
        else
        {
            worldData = new WorldData();
        }
    #endif
        return worldData;
    }

    public void SaveData()
    {
    #if UNITY_WEBGL
        string dataString = JsonConvert.SerializeObject(worldData, Formatting.Indented);
        PlayerPrefs.SetString(dataKey, dataString);
        PlayerPrefs.Save();
    #else
        string dataString = JsonConvert.SerializeObject(worldData, Formatting.Indented);
        File.WriteAllText(dataPath, dataString);
    #endif
    }
}
