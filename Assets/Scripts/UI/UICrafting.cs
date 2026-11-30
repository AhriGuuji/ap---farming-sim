using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UICrafting : MonoBehaviour, IMenu
{
    [SerializeField] private GameObject craftMenu;
    [SerializeField] private Button validateButton;
    [Header("For Test Only")]
    [SerializeField] private PlayerInventory inventory;

    public event Action OnMenuChange;

    public Craft SelectedCraft { get; private set; }

    //public event Action OnSelectCraft;

    private void Start()
    {
        validateButton.interactable = false;
        PauseManager.Instance.RegisterMenu(this);
    }

    public void OpenMenu()
    {
        OnMenuChange?.Invoke();
        craftMenu.SetActive(true);
    }

    public void CloseMenu()
    {
        craftMenu.SetActive(false);
        OnMenuChange?.Invoke();
    }

    public void SelectCraft(Craft craft)
    {
        SelectedCraft = craft;
        validateButton.interactable = craft.CanCraft(inventory.GetItems.ToArray());
        /*validateButton.interactable = SelectedCraft != null 
                                        ? craft.CanCraft(inventory.GetItems.ToArray()) 
                                        : false;*/
    }

    public void CraftItem()
    {
        if (inventory.TryAddItem(SelectedCraft.Product))
            foreach(Ingredient ingredient in SelectedCraft.Recipe.Ingredients)
                inventory.RemoveQuantityOfItems(ingredient.Quantity, ingredient.Item.FileCode);
            
        SelectCraft(SelectedCraft);
    }
}
