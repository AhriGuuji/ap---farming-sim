using System.Collections.Generic;

[System.Serializable]
public struct Quest
{
    public Quest(QuestData data)
    {
        Items = data.Items;
        LimitedTime = data.LimitedTime;
        ExpirationTime = data.ExpirationTime;
        Title = data.Title;
        Description = data.Description;
    }

    public List<InventorySlot> Items { get; }
    public bool LimitedTime { get; }
    public int ExpirationTime { get; }
    public string Title { get; }
    public string Description { get; }

    public bool VerifyRequirements(List<InventorySlot> itemsGiven)
    {
        // TODO
        return false;
    }
}