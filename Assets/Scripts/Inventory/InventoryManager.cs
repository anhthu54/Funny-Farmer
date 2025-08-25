using System;
using System.IO;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager instance;
    private Inventory _inventory;
    private InventoryListDisplay _inventoryUI;
    private string dataPath;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        dataPath = Application.dataPath + "/inventoryData.txt";
        LoadData();
        CropTile.onHarvested += HarvestedCallback;
        DisplayInventory();
    }

    private void OnDestroy()
    {
        CropTile.onHarvested -= HarvestedCallback;
        SaveData();
    }

    private void DisplayInventory()
    {
        _inventoryUI = GetComponent<InventoryListDisplay>();
        _inventoryUI.DisplayList(_inventory);
    }
    private void HarvestedCallback(CropType cropType)
    {
        _inventory.CropHarvestedCallback(cropType);
        _inventoryUI.UpdateList(_inventory);
    }

    public void SoldCallback(CropType cropType)
    {
        _inventory.CropSoldCallBack(cropType);
        _inventoryUI.UpdateList(_inventory);
    }
    public Inventory GetInventory()
    {
        return _inventory;
    }

    public void ClearInventory()
    {
        _inventory.Clear();
    }
    private void LoadData()
    {
        string data = PlayerPrefs.GetString("InventoryData", "");
        if (string.IsNullOrWhiteSpace(data))
        {
            _inventory = new Inventory();
        }
        else
        {
            _inventory = JsonUtility.FromJson<Inventory>(data) ?? new Inventory();
        }
    }

    private void SaveData()
    {
        string data = JsonUtility.ToJson(_inventory);
        PlayerPrefs.SetString("InventoryData", data);
        PlayerPrefs.Save();
    }

    /*
    private void LoadData()
    {
        string data = "";
        if (File.Exists(dataPath))
        {
            data = File.ReadAllText(dataPath);
            if (string.IsNullOrWhiteSpace(data))
            {
                Debug.LogWarning("Data null");
                _inventory = new Inventory();
            }
            else
            {
                _inventory = JsonUtility.FromJson<Inventory>(data);
                if (_inventory == null)
                {
                    _inventory = new Inventory();
                }
            }
        }
        else
        {
            File.Create(dataPath);
            _inventory = new Inventory();
        }
    }

    private void SaveData()
    {
        string data = JsonUtility.ToJson(_inventory);
        File.WriteAllText(dataPath,data);
    }*/
}
