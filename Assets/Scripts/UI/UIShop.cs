using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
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

    public event Action OnMenuChange;

    private void Start()
    {
        _itemsToSell = new List<GameObject>();
        PauseManager.Instance.RegisterMenu(this);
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

            GameObject go = Instantiate(item.Item.UIPrefab, inventoryContent);
            _itemsToSell.Add(go);
            Button button = go.GetComponent<Button>();
            button.onClick.AddListener(() => SellItem(item,go));
            button.onClick.AddListener(() => inventory.Wallet.Gain(item.Item.Value));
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

    public void BuyCraft(GameObject gameObject)
    {
        if (_canBuy)
        {
            gameObject.SetActive(true);
            _canBuy = false;
        }
    }

    public void SpendCraft(int value)
    {
        _canBuy = inventory.Wallet.Spend(value);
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
