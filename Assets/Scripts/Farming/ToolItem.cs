public class ToolItem : Item
{
    public ToolType ToolType { get; protected set; }
    public bool HasResource { get; protected set; }
    public Supply Resource { get; protected set; }

    public ToolItem(ToolData itemData) : base(itemData)
    {
        ToolType = itemData.ToolType;
        HasResource = itemData.HasResource;
        if (HasResource)
            Resource = new Supply(itemData.maxResourceCapacity, 0);
    }
}   