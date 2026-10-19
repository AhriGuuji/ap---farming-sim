using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public class UIShop : MonoBehaviour
{
    [SerializeField] private GameObject buyMenu;
    [SerializeField] private GameObject sellMenu;
    [SerializeField] private Transform inventoryContent;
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
            if (item?.Item.ItemType != ItemType.Consumable || item.Item == null) 
                continue;

            GameObject go = Instantiate(item.Item.Prefab, inventoryContent);
            Button button = go.AddComponent<Button>();
            button.onClick.AddListener(() => inventory.Wallet.Gain(item.Item.Value));
            button.onClick.AddListener(() => SellItem(item,go));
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
            item.Clear();
            Destroy(obj);
        }        
    }
}
