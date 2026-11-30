using UnityEngine;

public class DayManager : MonoBehaviour
{
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private UIEndDay endDayMenu;
    private Day _currentDay;
    private int _currentMoney;
    private int _currentProfit;

    private void Start()
    {
        playerInventory.Wallet.OnMoneyChange += UpdateProfit;

        StartNewDay();
    }

    private void StartNewDay()
    {
        _currentDay = new Day(0,0);
        _currentMoney = playerInventory.Wallet.Money;
    }

    public void EndDay()
    {
        
    }

    private void UpdateProfit()
    {
        _currentProfit = playerInventory.Wallet.Money - _currentMoney;
        _currentMoney = playerInventory.Wallet.Money;
        _currentDay.GainProfit(_currentProfit);
    }
}