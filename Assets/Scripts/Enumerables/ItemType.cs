using System;

/// <summary>
/// An enumerable of the type of this item.
/// </summary>
[Flags]
public enum ItemType
{
    None       = 0,
    Container  = 1 << 0,  // 1
    Tool       = 1 << 1,  // 2
    Consumable = 1 << 2,  // 4
    Plantable  = 1 << 3   // 8
}