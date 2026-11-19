using System;
using UnityEngine;

public class MoneyWallet
{
    private int _money;
    public int Money => _money;
    private const int MAX_CAPACITY = 99999;
    private const int MIN_CAPACITY = 0;
    public event Action OnMoneyChange;

    public MoneyWallet(int initialValue)
    {
        _money = Mathf.Clamp(initialValue, MIN_CAPACITY, MAX_CAPACITY);
    }

    public bool Spend(int value)
    {
        if (value > _money)
            return false;

        _money = Mathf.Clamp(_money-value, MIN_CAPACITY, MAX_CAPACITY);
        OnMoneyChange?.Invoke();

        return true;
    }

    public void Gain(int value)
    {
        _money = Mathf.Clamp(_money+value, 0, 99999);
        OnMoneyChange?.Invoke();
    }
}