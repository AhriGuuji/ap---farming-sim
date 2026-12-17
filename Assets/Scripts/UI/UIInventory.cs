using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using System;

public class UIInventory : MonoBehaviour, IMenu
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private GameObject inventoryMenu;
    [SerializeField] private Image[] inventorySlots;
    [SerializeField] private Image[] hotbarSlots;
    [SerializeField] private TextMeshProUGUI[] inventoryTexts;
    [SerializeField] private TextMeshProUGUI[] hotbarTexts;
    [SerializeField] private Image[] selectableSlots;
    [SerializeField] private Sprite slotSprite;

    public event Action OnMenuChange;

    public bool IsOpen() => inventoryMenu.activeSelf ;

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(0.1f);
        if (PauseManager.Instance != null)
            PauseManager.Instance.RegisterMenu(this);
        UpdateUI();
    }

    private void OnDestroy()
    {
        if (PauseManager.Instance != null)
            PauseManager.Instance.UnregisterMenu(this);
    }

    public void OpenMenu()
    {
        inventoryMenu.SetActive(true);
        OnMenuChange?.Invoke();
    }

    public void CloseMenu()
    {
        inventoryMenu.SetActive(false);
        OnMenuChange?.Invoke();
    }
    
    public void UpdateUI()
    {
        for (int i = 0; i < hotbarSlots.Count(); i++)
        {
            InventorySlot slot = inventory.GetItems[i];
            inventoryTexts[i].text = "";

            if(slot != null)
            {
                if (slot.Count <= 0)
                {
                    slot.Clear();
                    inventorySlots[i].sprite = slotSprite;
                    slot = null;
                    if (DoesHotbarShow(i))
                        CopyToHotbar(i, slotSprite, null);

                }
                else if (slot.Count == null)
                {
                    inventorySlots[i].sprite = slot.Item.Sprite;
                    inventoryTexts[i].text = null;
                    if (DoesHotbarShow(i))
                        CopyToHotbar(i, slot.Item.Sprite, null);
                }
                else
                {
                    inventorySlots[i].sprite = slot.Item.Sprite;
                    inventoryTexts[i].text = slot.Count.ToString();
                    if (DoesHotbarShow(i))
                        CopyToHotbar(i, slot.Item.Sprite, slot.Count.ToString());
                }
            }

            if (DoesHotbarShow(i))
                selectableSlots[i].enabled = false;
        }

        if (DoesHotbarShow(inventory.SelectedIndex))
            selectableSlots[inventory.SelectedIndex].enabled = true;
    }

    private bool DoesHotbarShow(int indx)
    {
        if (indx < hotbarSlots.Count())
            return true;
        
        return false;
    }

    private void CopyToHotbar(int idx, Sprite sprite, string text)
    {
        hotbarSlots[idx].sprite = sprite;
        hotbarTexts[idx].text = text;
    }

    public void SelectItem(int index)
    {
        if (DoesHotbarShow(index))
            inventory.SelectItem(index);
    }

    public void OnGrab()
    {
        //CustomCursor.Instance.UpdateExtraSprite(inventory.GetSelectedItem?.Item.Sprite, 0.7f);
    }

    public void TrashItem()
    {
        InventorySlot itemSlot = inventory.GetSelectedItem;
        if (itemSlot != null 
            && !itemSlot.Item.ItemType.HasFlag(ItemType.Tool))
                inventory.RemoveQuantityOfItems((int)itemSlot.Count, itemSlot.Item.FileCode);
    }
}
