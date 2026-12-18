using System;
using UnityEngine;

public class CurrencyWallet : MonoBehaviour
{
    [SerializeField] private int startingCoins = 100;

    public int Coins { get; private set; }

    public event Action<int> OnCoinsChanged;
    public event Action<int> OnInsufficientFunds;

    private void Awake()
    {
        Coins = Mathf.Max(0, startingCoins);
    }

    private void Start()
    {
        OnCoinsChanged?.Invoke(Coins);
    }

    public bool HasEnough(int amount)
    {
        return amount <= 0 || Coins >= amount;
    }

    public bool TrySpend(int amount)
    {
        if (amount <= 0)
            return true;

        if (Coins < amount)
        {
            OnInsufficientFunds?.Invoke(amount);
            return false;
        }

        Coins -= amount;
        OnCoinsChanged?.Invoke(Coins);
        return true;
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0)
            return;

        Coins += amount;
        OnCoinsChanged?.Invoke(Coins);
    }
}
