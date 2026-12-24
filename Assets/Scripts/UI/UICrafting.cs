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

    public bool IsOpen() => craftMenu.activeSelf ;

    public Craft SelectedCraft { get; private set; }

    //public event Action OnSelectCraft;

    private void Start()
    {
        validateButton.interactable = false;
        if (PauseManager.Instance != null)
            PauseManager.Instance.RegisterMenu(this);
    }

    private void OnDestroy()
    {
        if (PauseManager.Instance != null)
            PauseManager.Instance.UnregisterMenu(this);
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
    }

    public void CraftItem()
    {
        foreach(Ingredient ingredient in SelectedCraft.Recipe.Ingredients)
            inventory.RemoveQuantityOfItems(ingredient.Quantity, ingredient.Item.FileCode);

        if (!inventory.TryAddItem(SelectedCraft.Product))
        {
            GameObject droppedItem = Instantiate(SelectedCraft.Product.Prefab);
            if (droppedItem.TryGetComponent(out Drop drop))
                drop.DropItem();
            else
            {
                droppedItem.AddComponent<Drop>();
                drop.SetItem(SelectedCraft.Product);
                drop.DropItem();
            }
        }
            
            
        SelectCraft(SelectedCraft);
    }
}
