using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Inventory
{ 
    [SerializeField] private Dictionary<CropType, InventoryItem> items = new Dictionary<CropType, InventoryItem>();

    public InventoryItem[] GetInventoryItems()
    {
        return items.Values.ToArray();
    }

    public void Clear()
    {
        items.Clear();
    }
    public void CropHarvestedCallback(CropType cropType)
    {
        if (items.ContainsKey(cropType))
        {
            items[cropType]._amount++;
        }
        else
        {
            items[cropType] = new InventoryItem(cropType, 1);
        }
    }

    public void CropSoldCallBack(CropType cropType)
    {
        if (items.ContainsKey(cropType))
        {
            items[cropType]._amount = 0;
        }
    }
}

