using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UIInventory : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private Image[] slots; 
    [SerializeField] private Image[] selectableSlots; 
    [SerializeField] private Sprite selectedSprite;

    private void Start()
    {
        UpdateUI();
    }
    
    public void UpdateUI()
    {
        for (int i = 0; i < slots.Count(); i++)
        {
            slots[i].sprite = inventory?.GetItems[i]?.Item?.Sprite;
            selectableSlots[i].enabled = false;
        }

        selectableSlots[inventory.SelectedIndex].enabled = true;
    }
}
