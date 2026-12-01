public struct Day
{
    private int _profit;
    private int _foodServed;

    public int Profit => _profit;
    public int FoodServed => _foodServed;

    public Day(int profit, int foodServed)
    {
        _profit = profit;
        _foodServed = foodServed;
    }

    public void GainProfit(int value)
    {
        _profit += value;
    }

    public void ServeFood()
    {
        _foodServed++;
    }

    public string ProfitToString()
    {
        return $"Profit made\n{Profit}";
    }

    public string FoodServedToString()
    {
        return $"Plates served\n{FoodServed}";
    }
}