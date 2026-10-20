using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIInventory : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private Image[] slots; 
    [SerializeField] private Image[] selectableSlots; 
    [SerializeField] private Sprite selectedSprite;

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(0.1f);
        UpdateUI();
    }
    
    public void UpdateUI()
    {
        for (int i = 0; i < slots.Count(); i++)
        {
            Sprite sprite = inventory.GetItems[i]?.Item?.Sprite;
            if (sprite != null)
                slots[i].sprite = sprite;
            selectableSlots[i].enabled = false;
        }

        selectableSlots[inventory.SelectedIndex].enabled = true;
    }

    public void SelectItem(int index)
    {
        inventory.SelectItem(index);
    }
}
