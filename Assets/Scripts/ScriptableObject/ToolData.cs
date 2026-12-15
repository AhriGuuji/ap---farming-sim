using UnityEngine;

[CreateAssetMenu(fileName = "ToolData", menuName = "Scriptable Objects/ToolData")]
public class ToolData : ItemData
{
    public ToolType ToolType;
    public bool HasResource; //Like WateringCan
    public float maxResourceCapacity;
}