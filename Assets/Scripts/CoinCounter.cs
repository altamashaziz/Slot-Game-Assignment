using TMPro;
using UnityEngine;

public class CoinCounterUI : MonoBehaviour
{
    [SerializeField] private CurrencyWallet wallet;
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private string prefix = "Coins: ";

    private void Awake()
    {
        if (wallet == null)
            wallet = FindAnyObjectByType<CurrencyWallet>();
    }

    private void OnEnable()
    {
        if (wallet == null) return;

        wallet.OnCoinsChanged += UpdateText;
        UpdateText(wallet.Coins);
    }

    private void OnDisable()
    {
        if (wallet == null) return;

        wallet.OnCoinsChanged -= UpdateText;
    }

    private void UpdateText(int coins)
    {
        if (coinsText != null)
            coinsText.text = $"{prefix}{coins}";
    }
}
