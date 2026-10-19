using System;

public class MoneyWallet
{
    private float _money;

    public event Action OnMoneyChange;

    public MoneyWallet(float initialValue)
    {
        _money = initialValue;
    }

    public bool Spend(float value)
    {
        if (value > _money)
            return false;

        _money -= value;

        return true;
    }

    public void Gain(float value)
    {
        _money += value;
    }
}