using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private int inventorySize;
    [SerializeField] private string inputName;
    [SerializeField] private UIInventory uIInventory;
    private Inventory _inventory;
    private int _selectedIndex;
    private InputAction _input;

    public Item GetSelectedItem => _inventory.Items[_selectedIndex] == null 
                                    ? null  
                                    : _inventory.Items[_selectedIndex].Item;

    public List<InventorySlot> GetItems => _inventory.Items;

    public int SelectedIndex => _selectedIndex;

    private void Start()
    {
        _inventory = new Inventory(inventorySize);
        for (int i = 0; i < inventorySize; i++)
                {
                    Debug.Log ("I have: " + _inventory.Items[i] + " at "+  i);
                }

        _selectedIndex = 0;

        _input = InputSystem.actions.FindAction(inputName);
    }

    private void Update()
    {
        float scrollValue = _input.ReadValue<float>();
        
        if (scrollValue != 0)
        {
            _selectedIndex += (int)Mathf.Sign(scrollValue);
            _selectedIndex = Mathf.Clamp(_selectedIndex, 0, inventorySize-1);
            uIInventory.UpdateUI();
        }
    }

    public bool AddItem(Item item)
    {  
        uIInventory.UpdateUI();
        return _inventory.AddItem(item);
    }
}