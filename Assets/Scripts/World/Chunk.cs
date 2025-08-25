using UnityEngine;
using TMPro;
using System;
using UnityEngine.UI;
using NaughtyAttributes;
using System.Collections;
public class Chunk : MonoBehaviour
{
    [SerializeField] private GameObject lockedChunk;
    [SerializeField] private GameObject unlockedChunk;
    [SerializeField] private TextMeshPro priceDisplay;
    [SerializeField] private Transform warning;
    [SerializeField] private ParticleSystem rainEffect;
    [SerializeField] private CropField cropField;
    [SerializeField] private GameObject roof;
    public static Action<Chunk> onChunkUnlock;
    [SerializeField] private int price = 50;
    private bool isLocked = true;
    private bool isRoof = false;
    private void Awake()
    {
        priceDisplay.text = price.ToString();
    }

    public void Initialize(int loadPrice)
    {
        price = loadPrice;
        priceDisplay.text = price.ToString();
        if(price == 0)
            Unlock(false);
    }
    public void TryUnlock()
    {
        if (CashManager.instance.GetCoin() >= price)
        {
            CashManager.instance.AddCoin(-price);
            price = 0;
            Unlock(true);
        }
    }
    public void Warning()
    {
        warning.gameObject.SetActive(true);
    }
    public void HideWarning()
    {
        warning.gameObject.SetActive(false);
    }
    protected virtual void Unlock(bool isTrigger)
    {
        lockedChunk.gameObject.SetActive(false);
        unlockedChunk.gameObject.SetActive(true);
        isLocked = false;
        if (isTrigger)
            onChunkUnlock?.Invoke(this);
    }
    [Button]
    public IEnumerator ApplyRain()
    {
        rainEffect.Play();
        AudioManager.instance.PlaySFX(SoundType.Rain);
        HideWarning();
        yield return new WaitForSeconds(2);
        if (!isRoof)
        {
            cropField.RainDamage();
        }
    }
    [Button]
    public IEnumerable BuildRoof()
    {
        roof.SetActive(true);
        LeanTween.scale(roof, new Vector3(3, 3, 1), 1);
        isRoof = true;
        yield return new WaitForSeconds(4);
        LeanTween.scale(roof, Vector3.zero, 1);
    }
    public bool GetStatus()
    {
        return isLocked;
    }
    public int GetPrice(){
        return price;
    }
}
