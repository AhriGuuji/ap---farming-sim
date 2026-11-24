using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UICrafting : MonoBehaviour
{
    [SerializeField] private GameObject craftMenu;
    [SerializeField] private Button validateButton;
    [Header("For Test Only")]
    [SerializeField] private PlayerInventory inventory;

    public Craft SelectedCraft { get; private set; }

    //public event Action OnSelectCraft;

    public void OpenMenu()
    {
        craftMenu.SetActive(true);
    }

    public void CloseMenu()
    {
        craftMenu.SetActive(false);
    }

    public void SelectCraft(Craft craft)
    {
        SelectedCraft = craft;
        validateButton.interactable = craft.CanCraft(inventory.GetItems.ToArray());
    }

    public void CraftItem()
    {
        if (SelectedCraft.Product is ToolData)
            if (inventory.AddItem(new ToolItem(SelectedCraft.Product as ToolData)))
            {
                foreach(Ingredient ingredient in SelectedCraft.Recipe.Ingredients)
                    inventory.RemoveQuantityOfItems(ingredient.Quantity, ingredient.Item.FileCode);
            }
        else
            if (inventory.AddItem(new FarmingItem(SelectedCraft.Product)))
            {
                foreach(Ingredient ingredient in SelectedCraft.Recipe.Ingredients)
                    inventory.RemoveQuantityOfItems(ingredient.Quantity, ingredient.Item.FileCode);
            }
            
        SelectCraft(SelectedCraft);
    }
}
