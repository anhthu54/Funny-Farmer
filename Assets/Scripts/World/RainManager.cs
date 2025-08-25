using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.UI;

public class RainManager : MonoBehaviour
{
    public static RainManager instance;
    public int minCount = 10, maxCount = 30;
    [SerializeField] private WorldManager worldManager;
    private List<Chunk> availableChunk = new List<Chunk>();
    private Chunk randomChunk;
    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }
    public void StartRain(List<Chunk> unlockedChunk)
    {
        availableChunk = unlockedChunk;
        StartCoroutine(RainRoutine());
    }
    private IEnumerator RainRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minCount, maxCount));
            randomChunk = availableChunk[Random.Range(0, availableChunk.Count)];
            randomChunk.Warning();
            AudioManager.instance.PlaySFX(SoundType.Warning);
            yield return new WaitForSeconds(4);
            randomChunk.HideWarning();
            StartCoroutine(randomChunk.ApplyRain());
        }
    }
}
