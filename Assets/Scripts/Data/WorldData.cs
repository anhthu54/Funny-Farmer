using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class WorldData
{
    public Dictionary<string,ChunkData> chunks;

    public WorldData(){
        chunks = new Dictionary<string, ChunkData>();
    }
}
