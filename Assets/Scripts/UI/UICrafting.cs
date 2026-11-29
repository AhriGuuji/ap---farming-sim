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

    private void Start()
    {
        CloseMenu();
        validateButton.interactable = false;
        PauseManager.Instance.RegisterMenu(craftMenu);
    }

    public void OpenMenu()
    {
        if (!PauseManager.Instance.IsPaused)
            PauseManager.Instance.FreezeGame();
        craftMenu.SetActive(true);
    }

    public void CloseMenu()
    {
        craftMenu.SetActive(false);
        PauseManager.Instance.FreezeGame();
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
