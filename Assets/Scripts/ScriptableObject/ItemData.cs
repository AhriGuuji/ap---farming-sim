using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    public string Name;
    public string FileCode;
    public Sprite Sprite;
    public ItemType Type;
    public float Weight;
    public int Value;
    public int ShopValue;
    public float MaxWeight;
    public GameObject Prefab, UIPrefab;
}