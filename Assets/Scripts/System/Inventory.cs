using System.Collections.Generic;
using System.Linq;


public class Inventory
    {
        /// <summary>
        /// The collection of the items in the inventory.
        /// </summary>
        public List<InventorySlot> Items { get; private set; }

        
        /// <summary>
        /// A struct to initiate a new instance of an inventory.
        /// </summary>
        /// <param name="items">
        /// The list of Items of this inventory.
        /// </param>
        public Inventory(int inventorySize = 0)
        {
            if (inventorySize == 0)
                Items = new List<InventorySlot>();
            else
            {
                Items = new List<InventorySlot>(inventorySize);

                for (int i = 0; i < inventorySize; i++)
                {
                    Items.Add(null);
                }
            }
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
        public bool RemoveItem(int itemIndex)
        {
            Items[itemIndex] = null;

            return true;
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
            for (int i = 0; i < Items.Capacity; i++)
            {
                if(Items[i] == null || Items[i].Item == null) continue;

                if(Items[i].Item.FileCode == item.FileCode)
                {
                    Items[i].IncrementQuantity();
                    return true;
                }
            }

            for (int i = 0; i < Items.Capacity; i++)
            {
                if(Items[i] == null || Items[i].Item == null)
                {
                    Items[i] = new InventorySlot(item, 1);
                    return true;
                }
            }
            
            return false;
        }

        public bool CheckAvailableSpace(Item received)
        {
            return Items.Any(slot => slot == null || slot.Item == null || slot.Item == received);
        }
    }