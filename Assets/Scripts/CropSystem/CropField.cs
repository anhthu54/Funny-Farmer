using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.UI;

public class CropField : MonoBehaviour
{
    [SerializeField] private Transform tilesParent;
    private List<CropTile> cropTiles = new List<CropTile>();
    private CropData cropData;
    private FieldState state;
    private int SownTile;
    private int GrownTile;
    private int NullTile;

    public static Action<CropField> onFullySownField;
    public static Action<CropField> onFullyGrownField;
    public static Action<CropField> onFullyHarvestedField;

    void Start()
    {
        state = FieldState.Empty;
        StoreTile();
    }
    private void StoreTile()
    {
        for (int i = 0; i < tilesParent.childCount; i++)
        {
            cropTiles.Add(tilesParent.GetChild(i).GetComponent<CropTile>());
        }
    }
    private CropTile GetClosetCropTile(Vector3 position)
    {
        float minDistance = 20;
        int idCloset = -1;
        for (int i = 0; i < cropTiles.Count; i++)
        {
            float distance = Vector3.Distance(cropTiles[i].transform.position, position);
            if (distance < minDistance)
            {
                minDistance = distance;
                idCloset = i;
            }
        }
        if (idCloset == -1)
            return null;
        return cropTiles[idCloset];
    }
    public void SeedsCollidedCallback(Vector3[] seedPositions)
    {
        for (int i = 0; i < seedPositions.Length; i++)
        {
            CropTile closestCroptile = GetClosetCropTile(seedPositions[i]);
            if (closestCroptile == null)
            {
                continue;
            }
            if (!closestCroptile.isEmpty())
            {
                continue;
            }
            Sow(closestCroptile);
        }

    }

    public void WaterCollidedCallback(Vector3[] waterPosition)
    {
        for (int i = 0; i < waterPosition.Length; i++)
        {
            CropTile closetCroptile = GetClosetCropTile(waterPosition[i]);
            if (closetCroptile == null)
                continue;
            if (!closetCroptile.isSown())
            {
                continue;
            }
            Water(closetCroptile);
        }
    }
    public void SetCropType(CropData data)
    {
        cropData = data;
    }
    private void Sow(CropTile cropTile)
    {
        cropTile.Sow(cropData);
        NullTile=0;
        SownTile++;
        if (SownTile == cropTiles.Count)
        {
            FieldFullySown();
        }
    }

    private void Water(CropTile cropTile)
    {
        StartCoroutine(GrownComplete(cropTile));
    }

    private IEnumerator GrownComplete(CropTile cropTile)
    {
        cropTile.Water();
        yield return new WaitForSeconds(2);
        GrownTile++;
        if (GrownTile == cropTiles.Count)
        {
            FieldFullyGrown();
        }
    }
    private void FieldFullySown()
    {
        state = FieldState.Sown;
        onFullySownField?.Invoke(this);
    }

    private void FieldFullyGrown()
    {
        state = FieldState.Grown;
        onFullyGrownField?.Invoke(this);
    }
    private void FieldFullyHarvested()
    {
        state = FieldState.Empty;
        onFullyHarvestedField?.Invoke(this);
    }

    public void Harvest(Transform harvestSphere)
    {
        var radius = harvestSphere.localScale.z;
        for (int i = 0; i < cropTiles.Count; i++)
        {
            if (cropTiles[i].isEmpty())
                continue;
            if (cropTiles[i].isGrown())
            {
                var distance = Vector3.Distance(harvestSphere.position, cropTiles[i].transform.position);
                if (distance < radius)
                {
                    cropTiles[i].Harvest();
                    NullTile++;
                    AudioManager.instance.PlaySFX(SoundType.Harvest);
                }
            }
        }
        if (NullTile == cropTiles.Count)
        {
            FieldFullyHarvested();
            SownTile = 0;
            GrownTile = 0;
        }
    }
    public void RainDamage()
    {
        foreach (var ct in cropTiles)
        {
            ct.CropDead();
        }
        state = FieldState.Empty;
        NullTile = cropTiles.Count;
        SownTile = 0;
        GrownTile = 0;
    }
    public bool isEmpty()
    {
        return state == FieldState.Empty;
    }

    public bool isSown()
    {
        return state == FieldState.Sown;
    }

    public bool isGrown()
    {
        return state == FieldState.Grown;
    }

}
