using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private int inventorySize = 24;
    [SerializeField] private int hotbarSize = 9;
    [SerializeField] private string inputName;
    
    [Header("For Test Only")]
    [SerializeField] private UIInventory uiInventory;
    [SerializeField] private UIShop uiShop;
    [SerializeField] private int initialMoney;
    private Inventory _inventory;
    private int _selectedIndex;
    private InputAction _input;
    private MoneyWallet _wallet;

    public MoneyWallet Wallet  => _wallet;

    public InventorySlot GetSelectedItem => _inventory.Items[_selectedIndex] == null 
                                    ? null  
                                    : _inventory.Items[_selectedIndex];

    public List<InventorySlot> GetItems => _inventory.Items;

    public int SelectedIndex => _selectedIndex;
    public int InventorySize => inventorySize;
    public int HotbarSize => hotbarSize;

    private void Awake()
    {
        _inventory = new Inventory(inventorySize);
        _wallet = new MoneyWallet(initialMoney);

        _wallet.OnMoneyChange += uiInventory.UpdateUI;
        _wallet.OnMoneyChange += uiShop.UpdateWallet;

        uiShop.UpdateWallet();

        _selectedIndex = 0;

        _input = InputSystem.actions.FindAction(inputName);
    }

    private void Update()
    {
        int previousIndex = _selectedIndex;

        float scrollValue = _input.ReadValue<float>();
        if (scrollValue != 0)
        {
            _selectedIndex -= (int)Mathf.Sign(scrollValue);
        }

        for (int i = 1; i <= 9; i++)
        {
            if (Keyboard.current[Key.Digit1 + (i - 1)].wasPressedThisFrame)
            {
                _selectedIndex = i - 1;
                break;
            }
        }

        _selectedIndex = Mathf.Clamp(_selectedIndex, 0, inventorySize - 1);

        if (_selectedIndex != previousIndex)
        {
            uiInventory.UpdateUI();
        }
    }

    public bool TryAddItem(ItemData itemData)
    {  
        var item = itemData is ToolData 
                    ? (Item)new ToolItem(itemData as ToolData) 
                    : new FarmingItem(itemData);

        if (!_inventory.CheckAvailableSpace(item))
            return false;
        
        bool passed = _inventory.AddItem(item);
        uiInventory.UpdateUI();
        return passed;
    }

    public void SelectItem(int index)
    {
        _selectedIndex = index;
        _selectedIndex = Mathf.Clamp(_selectedIndex, 0, inventorySize-1);
        uiInventory.UpdateUI();
    }

    public void RemoveItem()
    {
        uiInventory.UpdateUI();
    }

    public void RemoveQuantityOfItems(int quantity, string itemCode)
    {
        InventorySlot slot = _inventory.Items
                                        .Where(s => s?.Item != null)    
                                        .SingleOrDefault(invItem => invItem.Item.FileCode == itemCode);

        slot.DecrementQuantity(quantity);
        if (slot.Count <= 0)
        {
            RemoveItem();
            _inventory.RemoveItem(_inventory.Items.IndexOf(slot));
        }
        uiInventory.UpdateUI();
    }
}