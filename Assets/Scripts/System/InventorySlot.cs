[System.Serializable]
public struct InventorySlot
{
    public Item Item { get; private set; }
    public int? Count { get; private set; }

    public InventorySlot(Item item, int count)
    {
        Item = item;
        Count = item.ItemType.HasFlag(ItemType.Tool) ? null : count;
    }

    public void IncrementQuantity(int value = 1)
    {
        Count += value;
    }

    public bool DecrementQuantity(int value = 1)
    {
        Count -= value;

        if (Count <= 0)
            return true;
        
        return false;
    }

    public void Clear()
    {
        Item = null;
        Count = 0;
    }
}