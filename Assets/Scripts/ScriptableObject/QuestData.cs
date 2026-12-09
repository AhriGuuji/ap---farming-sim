using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "QuestData", menuName = "Scriptable Objects/QuestData")]
public class QuestData : ScriptableObject
{
    public List<InventorySlot> Items;
    public bool LimitedTime;
    public int ExpirationTime;
    public string Title;
    public string Description;
}