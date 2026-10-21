using System;
using UnityEngine;

public class MoneyWallet
{
    private int _money;
    public int Money => _money;
    public event Action OnMoneyChange;

    public MoneyWallet(int initialValue)
    {
        _money = Mathf.Clamp(initialValue, 0, 99999);;
    }

    public bool Spend(int value)
    {
        if (value > _money)
            return false;

        _money = Mathf.Clamp(_money-value, 0, 99999);
        OnMoneyChange?.Invoke();

        return true;
    }

    public void Gain(int value)
    {
        _money = Mathf.Clamp(_money+value, 0, 99999);
        OnMoneyChange?.Invoke();
    }
}