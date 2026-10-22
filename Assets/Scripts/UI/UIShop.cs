using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public class UIShop : MonoBehaviour
{
    [SerializeField] private GameObject buyMenu;
    [SerializeField] private GameObject sellMenu;
    [SerializeField] private Transform inventoryContent;
    [SerializeField] private TextMeshProUGUI[] texts;
    [Header("For Test Only")]
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private DialogueRunner dialogueRunner;

    [YarnCommand("buy")]
    public void OpenBuyMenu()
    {
        buyMenu.SetActive(true);
    }

    [YarnCommand("sell")]
    public void OpenSellMenu()
    {
        foreach (InventorySlot item in inventory.GetItems)
        {
            if (item == null || item.Item == null || !item.Item.ItemType.HasFlag(ItemType.Consumable)) 
                continue;

            GameObject go = Instantiate(item.Item.UIPrefab, inventoryContent);
            Button button = go.GetComponent<Button>();
            button.onClick.AddListener(() => SellItem(item,go));
            button.onClick.AddListener(() => inventory.Wallet.Gain(item.Item.Value));
        }
        sellMenu.SetActive(true);
    }

    public void CloseBuyMenu()
    {
        buyMenu.SetActive(false);
        dialogueRunner.StartDialogue("NPC");
    }

    public void CloseSellMenu()
    {
        sellMenu.SetActive(false);
        dialogueRunner.StartDialogue("NPC");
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
            inventory.AddItem(new FarmingItem(item));
        }
    }

    public void BuyCraft(GameObject gameObject)
    {
        if (inventory.Wallet.Spend(1000))
        {
            gameObject.SetActive(true);
        }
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
