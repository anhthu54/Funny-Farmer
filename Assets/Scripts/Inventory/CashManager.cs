using System;
using UnityEngine;

public class CashManager : MonoBehaviour
{
    public static CashManager instance;
    private int _coin = 50;
    public event Action<int> OnCoinChanged; 
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            LoadData();
        }
        else
        {
            Destroy(gameObject);
        }
        
    }

    [NaughtyAttributes.Button]
    public void Add500Coin()
    {
        _coin += 500;
        OnCoinChanged?.Invoke(_coin);
        SaveData();
    }
    public void AddCoin(int amount)
    {
        _coin += amount;
        OnCoinChanged?.Invoke(_coin);
        SaveData();
    }

    public int GetCoin()
    {
        return _coin;
    }

    public void LoadData()
    {
        _coin = PlayerPrefs.GetInt("coin",0);
    }
    public void SaveData()
    {
        PlayerPrefs.SetInt("coin", _coin); 
    } 
}
