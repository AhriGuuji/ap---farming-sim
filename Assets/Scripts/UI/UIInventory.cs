using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class UIInventory : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private Image[] slots;
    [SerializeField] private TextMeshProUGUI[] texts;
    [SerializeField] private Image[] selectableSlots;
    [SerializeField] private Sprite selectedSprite, slotSprite;

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(0.1f);
        UpdateUI();
    }
    
    public void UpdateUI()
    {
        for (int i = 0; i < slots.Count(); i++)
        {
            InventorySlot slot = inventory.GetItems[i];
            texts[i].text = "";

            if(slot != null)
            {
                if (slot.Count <= 0)
                {
                    slot.Clear();
                    slots[i].sprite = slotSprite;
                    slot = null;
                }
                else if (slot.Count == null)
                {
                    slots[i].sprite = slot.Item.Sprite;
                    texts[i].text = null;
                }
                else
                {
                    slots[i].sprite = slot.Item.Sprite;
                    texts[i].text = slot.Count.ToString();
                }
            }

            selectableSlots[i].enabled = false;
        }

        selectableSlots[inventory.SelectedIndex].enabled = true;
    }

    public void SelectItem(int index)
    {
        inventory.SelectItem(index);
    }
}
