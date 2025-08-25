using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuyRoofDialog : MonoBehaviour
{
    [SerializeField] private Button buyRoofBtn;
    [SerializeField] private Button closeBtn;
    public Chunk chunk;
    private void Awake()
    {
        buyRoofBtn.onClick.AddListener(OnBuy);
        closeBtn.onClick.AddListener(OnClose);
    }
    private void OnBuy()
    {
        if (CashManager.instance.GetCoin() >= 50)
        {
            AudioManager.instance.PlaySFX(SoundType.Click);
            CashManager.instance.AddCoin(-50);
            chunk.BuildRoof();
            DialogManager.instance.HideBuyRoodDialog();
        }
        else
        {
            Debug.LogWarning("Not enough coin");
        }
    }
    private void OnClose()
    {
        AudioManager.instance.PlaySFX(SoundType.Click);
        DialogManager.instance.HideBuyRoodDialog();
    }
}
