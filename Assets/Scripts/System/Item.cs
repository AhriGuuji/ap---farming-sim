using UnityEngine;

public abstract class Item
{
    /// <summary>
    /// The struct to initiate an instance of an item.
    /// </summary>
    /// <param name="itemData">
    /// The information of the item to be instantiate.
    /// </param>
    public Item(ItemData itemData)
    {
        FileCode = itemData.FileCode;
        ItemType = itemData.Type;
        Name = itemData.Name;
        Value = itemData.Value;
        ShopValue = itemData.ShopValue;
        Weight = itemData.Weight;
        MaxWeight = itemData.MaxWeight;
        Sprite = itemData.Sprite;
        Prefab = itemData.Prefab;
        UIPrefab = itemData.UIPrefab;
    }
        
    /// <summary>
    /// Override of the ToString method.
    /// </summary>
    /// <returns>
    /// Returns a string of information of that item.
    /// </returns>
    public override string ToString()
    {
        return $"{Name}({ItemType}: {Weight} Kg, {Value} value";
    }
        
    /// <summary>
    /// Get the Item's File Code;
    /// </summary>
    /// <returns>File Code</returns>
    public string FileCode { get; protected set; }
        
    /// <summary>
    /// Get the Item's ItemType;
    /// </summary>
    /// <returns>ItemType</returns>
    public ItemType ItemType { get; protected set; }
        
    public Sprite Sprite { get; protected set; }
        
    /// <summary>
    /// Get the Item's Name.
    /// </summary>
    /// <returns>Name</returns>
    public string Name { get; protected set; }
        
    /// <summary>
    /// Get the Item's Weight.
    /// </summary>
    /// <returns>Weight</returns>
    public float Weight { get; protected set; }
        
    /// <summary>
    /// Get the Item's Value.
    /// </summary>
    /// <returns>Value</returns>
    public int Value { get; protected set; }
    public int ShopValue { get; protected set; }

    /// <summary>
    /// Get the Max Weight the Container Item can hold.
    /// </summary>
    /// <returns>Max Weight</returns>
    public float MaxWeight { get; protected set; }

    public GameObject Prefab { get; protected set; }
    public GameObject UIPrefab { get; protected set; }
}