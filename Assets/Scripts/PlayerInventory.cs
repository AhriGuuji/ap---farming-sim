using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private int inventorySize;
    [SerializeField] private string inputName;
    private Inventory _inventory;
    private int _selectedIndex;
    private InputAction _input;

    public Item GetSelectedItem => _inventory.Items[_selectedIndex] == null 
                                    ? null  
                                    : _inventory.Items[_selectedIndex].Item;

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
            _selectedIndex = Mathf.Clamp(_selectedIndex, 0, inventorySize);
        }
            
        Item item = GetSelectedItem;
        if (item != null)
            Debug.Log("Im holding item?: "+ item.Name + " at "+ _selectedIndex);
    }

    public bool AddItem(Item item)
    {  
        return _inventory.AddItem(item);
    }
}