using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public class UIShop : MonoBehaviour, IMenu
{
    [SerializeField] private GameObject buyMenu;
    [SerializeField] private GameObject sellMenu;
    [SerializeField] private Transform inventoryContent;
    [SerializeField] private TextMeshProUGUI[] texts;
    [Header("For Test Only")]
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private DialogueRunner dialogueRunner;
    private List<GameObject> _itemsToSell;
    private bool _canBuy;
    private bool _canCraft;
    private int _lastSpent;
    private Craft _currentCraft;

    public event Action OnMenuChange;

    public bool IsOpen() => buyMenu.activeSelf  || sellMenu.activeSelf ;

    private void Start()
    {
        _itemsToSell = new List<GameObject>();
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
    }

    public void CloseMenu()
    {
        OnMenuChange?.Invoke();
    }

    [YarnCommand("buy")]
    public void OpenBuyMenu()
    {
        buyMenu.SetActive(true);
        OpenMenu();
    }

    [YarnCommand("sell")]
    public void OpenSellMenu()
    {
        _itemsToSell = new ();
        
        foreach (InventorySlot item in inventory.GetItems)
        {
            if (item == null || item.Item == null || !item.Item.ItemType.HasFlag(ItemType.Consumable)) 
                continue;

            if (item?.Item?.UIPrefab != null)
            {
                GameObject go = Instantiate(item.Item.UIPrefab, inventoryContent);
                _itemsToSell.Add(go);
                Button button = go.GetComponent<Button>();
                button.onClick.AddListener(() => SellItem(item,go));
                button.onClick.AddListener(() => inventory.Wallet.Gain(item.Item.Value));
            }
        }
        sellMenu.SetActive(true);
        OpenMenu();
    }

    public void CloseBuyMenu()
    {
        buyMenu.SetActive(false);
        DialogueManager.Instance.ResumeDialogue();
        CloseMenu();
    }

    public void CloseSellMenu()
    {
        sellMenu.SetActive(false);
        foreach(GameObject go in _itemsToSell)
        {
            Destroy(go);
        }
        _itemsToSell.Clear();
        DialogueManager.Instance.ResumeDialogue();
        CloseMenu();
    }

    private void SellItem(InventorySlot item, GameObject obj)
    {
        item.DecrementQuantity();

        if (item.Count == 0)
        {
            Destroy(obj);
        }       
    }

    public void BuyItem(ItemData item)
    {
        if (inventory.Wallet.Spend(item.ShopValue))
        {
            if (!inventory.TryAddItem(item))
                inventory.Wallet.Gain(item.ShopValue);
        }
    }

    public void BuyCraft(Craft craft)
    {
        if (_canBuy)
        {
            _canCraft = craft.CanCraft(inventory.GetItems.ToArray());
            if (!_canCraft)
            {
                _currentCraft = null;
                inventory.Wallet.Gain(_lastSpent);
                _canBuy = false;
            }
            else
                _currentCraft = craft;
        }
    }

    public void EnableCraft(GameObject target)
    {
        if (_canBuy && _canCraft)
        {
            target.SetActive(true);
            foreach(Ingredient ingredient in _currentCraft.Recipe.Ingredients)
                inventory.RemoveQuantityOfItems(ingredient.Quantity, ingredient.Item.FileCode);
        }

        _currentCraft = null;
        _canBuy = false;
        _canCraft = false;
    }

    public void SpendCraft(int value)
    {
        _canBuy = inventory.Wallet.Spend(value);
        if (_canBuy) _lastSpent = value;
    }

    public void UpdateWallet()
    {
        if (texts == null || texts.Count() == 0) return;

        string money = inventory.Wallet.Money.ToString();

        for (int i = 0; i < texts.Count(); i++)
        {
            int digitIndex = money.Length - 1 - i;
            texts[i].text = digitIndex >= 0 ? money[digitIndex].ToString() : "0";
        }
    }
}
