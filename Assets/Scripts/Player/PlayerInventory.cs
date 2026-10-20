using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private int inventorySize;
    [SerializeField] private string inputName;
    
    [Header("For Test Only")]
    [SerializeField] private UIInventory uIInventory;
    [SerializeField] private float initialMoney;
    private Inventory _inventory;
    private int _selectedIndex;
    private InputAction _input;
    private MoneyWallet _wallet;

    public MoneyWallet Wallet  => _wallet;

    public Item GetSelectedItem => _inventory.Items[_selectedIndex] == null 
                                    ? null  
                                    : _inventory.Items[_selectedIndex].Item;

    public List<InventorySlot> GetItems => _inventory.Items;
                                    /*.Where(slot => slot.Item != null)
                                    .Select(slot => slot.Item)
                                    .ToList();*/

    public int SelectedIndex => _selectedIndex;

    private void Start()
    {
        _inventory = new Inventory(inventorySize);
        _wallet = new MoneyWallet(initialMoney);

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
        bool passed = _inventory.AddItem(item);
        uIInventory.UpdateUI();
        return passed;
    }

    public void SelectItem(int index)
    {
        _selectedIndex = index;
        _selectedIndex = Mathf.Clamp(_selectedIndex, 0, inventorySize-1);
        uIInventory.UpdateUI();
    }
}