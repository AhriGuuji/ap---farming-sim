using skner.DualGrid;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "Rules", menuName = "Rules")]
public class TileRules : ScriptableObject 
{
    [field: SerializeField] public Tile Highlight { get; private set; }
    [field: SerializeField] public DualGridRuleTile Soil { get; private set; }
    [field: SerializeField] public DualGridRuleTile Plown { get; private set; }
    [field: SerializeField] public Tile Watered { get; private set; }
}
