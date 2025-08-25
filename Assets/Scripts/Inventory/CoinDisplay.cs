using TMPro;
using UnityEngine;

public class CoinDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _coinText;
    private void Start()
    {
        CashManager.instance.OnCoinChanged += UpdateDisplay;
        UpdateDisplay(CashManager.instance.GetCoin());
    }

    private void OnDestroy()
    {
        CashManager.instance.OnCoinChanged -= UpdateDisplay;
    }

    private void UpdateDisplay(int coin)
    {
        _coinText.text = coin.ToString();
    }
}
