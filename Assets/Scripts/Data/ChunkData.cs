using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ChunkData
{
    public int price;
    public bool isUnlocked => price == 0;
    public ChunkData(int price)
    {
        this.price = price;    
    }
}
