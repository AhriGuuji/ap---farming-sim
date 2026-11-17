public class ToolItem : Item
{
    public ToolType ToolType { get; protected set; }
    public ToolItem(ToolData itemData) : base(itemData)
    {
        ToolType = itemData.ToolType;
    }
}