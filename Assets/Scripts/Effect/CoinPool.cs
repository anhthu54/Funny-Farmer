using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinPool : MonoBehaviour
{
    [SerializeField] private GameObject coinPrefab;
    private Queue<GameObject> coinQueue = new Queue<GameObject>();

    public GameObject Get()
    {
        if (coinQueue.Count > 0)
        {
            return coinQueue.Dequeue();
        }
        return Instantiate(coinPrefab);
    }
    public void Set(GameObject coinObject)
    {
        coinObject.SetActive(false);
        coinQueue.Enqueue(coinObject);
    }
}
