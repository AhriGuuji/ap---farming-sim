[System.Serializable]
public struct Gift
{
    public Gift(ItemData item, int sentimentalValue)
    {
        Item = item;
        SentimentalValue = sentimentalValue;
    }

    public ItemData Item { get; }
    public int SentimentalValue { get; }
}