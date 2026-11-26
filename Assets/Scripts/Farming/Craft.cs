using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Craft : MonoBehaviour
{
    [field: SerializeField] public Recipe Recipe { get; private set; }
    [field: SerializeField] public ItemData Product { get; private set; }
    public bool CanCraft(InventorySlot[] inventoryItems)
    {
        Dictionary<string, int?> stockByItem = inventoryItems
            .Where(i => i?.Item != null)
            .GroupBy(i => i.Item.FileCode)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Count));

        bool canCraft = Recipe.Ingredients.All(ing =>
            stockByItem.TryGetValue(ing.Item.FileCode, out int? have) && have >= ing.Quantity);

        return canCraft;
    }

    
}
