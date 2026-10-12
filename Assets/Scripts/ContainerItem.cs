using System.Collections.Generic;

public class ContainerItem : Item
{        
    /// <summary>
    /// Delete an Item that belongs to the Container's items list.
    /// </summary>
    /// <param name="item">IItem to be removed</param>
    /// <returns>true if removed successfully, false if not</returns>
    public bool DeleteItem(Item item)
    {
        return GetItems().Remove(item);
    }
        
    /// <summary>
    /// Add an item to this container.
    /// </summary>
    /// <param name="item">
    /// The desired item to add.
    /// </param>
    public void AddItem(Item item)
    {
        GetItems().Add(item);
    }
        
    private ICollection<Item> _items;
    /// <summary>
    /// The items of this container.
    /// </summary>
    /// <returns>
    /// Returns a collection of items.
    /// </returns>
    public virtual ICollection<Item> GetItems() => _items;

    /// <summary>
    /// Get the Total Value of the items inside the Container.
    /// </summary>
    /// <returns>total value</returns>
    public float TotalValue()
    {
        float value = base.Value;
        foreach (Item item in _items)
        {
            if (item.ItemType == ItemType.Container)
            {
                value += ((ContainerItem)item).TotalValue();
                continue;
            }
            value += item.Value;
        }
        return value;
    }

    /// <summary>
    /// Get the Total Weight of the items inside the Container.
    /// </summary>
    /// <returns>total weight</returns>
    public float TotalWeight()
    {
        float weight = base.Weight;
        foreach (Item item in _items)
        {
            if (item.ItemType == ItemType.Container)
            {
                weight += ((ContainerItem)item).TotalWeight();
                continue;
            }
            weight += item.Weight;
        }
        return weight;
    }

    /// <summary>
    /// The struct to initiate an instance of a container.
    /// </summary>
    /// <param name="itemData">
    /// Which item is being instantiate
    /// </param>
    /// <param name="items">
    /// The collection of the new container item, if any.
    /// </param>
    public ContainerItem(ItemData itemData, ICollection<Item> items) : base(itemData)
    {
            if (items == null) items = new  List<Item>();
        _items = items;
    }
}