using UnityEngine;

public class PlayerSellAbility : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("BuyZone"))
        {
            OnBuyZone();
        }
    }

    private void OnBuyZone()
    {
        Inventory inventory = InventoryManager.instance.GetInventory();
        InventoryItem[] items = inventory.GetInventoryItems();
        int coin = 0;
        if (items == null || items.Length == 0)
        {
            return;
        }
        foreach (var i in items)
        {
            coin += DataManager.instance.GetCropPrice(i._cropType) * i._amount;
            InventoryManager.instance.SoldCallback(i._cropType);
        }
        if (coin == 0) return;
        EffectManager.instance.PlaySellEffect();
        AudioManager.instance.PlaySFX(SoundType.CoinDrop);
        CashManager.instance.AddCoin(coin);
    }
}
