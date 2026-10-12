using System.Collections.Generic;

namespace Scripts.Model
{
    public class Inventory
    {
        /// <summary>
        /// The collection of the items in the inventory.
        /// </summary>
        public ICollection<Item> Items { get; private set; }

        /// <summary>
        /// The container that owns the inventory.
        /// </summary>
        public ContainerItem ContainerItemOwner { get; }

        /// <summary>
        /// A struct to initiate a new instance of an inventory.
        /// </summary>
        /// <param name="item">
        /// The ContainerItem source from this inventory.
        /// </param>
        public Inventory(ContainerItem item) : this(item.GetItems())
        {
            ContainerItemOwner = item;
        }
        
        /// <summary>
        /// A struct to initiate a new instance of an inventory.
        /// </summary>
        /// <param name="items">
        /// The list of Items of this inventory.
        /// </param>
        public Inventory(ICollection<Item> items)
        {
            Items = items;
        }

        /// <summary>
        /// The max capacity of weight of an inventory.
        /// </summary>
        /// <returns>
        /// Returns a float of the MaxWeight. If not a ContainerItem, returns infinite.
        /// </returns>
        public float MaxWeight()
        {
            return ContainerItemOwner?.MaxWeight ?? float.MaxValue;
        }
        
        /// <summary>
        /// Remove an item from the inventory.
        /// </summary>
        /// <param name="item">
        /// The desired item to remove.
        /// </param>
        /// <returns>
        /// Returns true, if removed.
        /// </returns>
        public bool RemoveItem(Item item)
        {
            return Items.Remove(item);
        }

        /// <summary>
        /// Adds an item to the inventory.
        /// </summary>
        /// <param name="item">
        /// The desired item to add.
        /// </param>
        /// <returns>
        /// Returns true, if added. Returns false if the inventory can't carry more load.
        /// </returns>
        public bool AddItem(Item item)
        {
            if (ContainerItemOwner != null && item.Weight + ContainerItemOwner.TotalWeight() > MaxWeight())
                return false;
            Items.Add(item);
            return true;
        }
    }
}       