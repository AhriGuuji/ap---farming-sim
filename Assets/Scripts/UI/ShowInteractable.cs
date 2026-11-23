using UnityEngine;
using UnityEngine.Tilemaps;

public class ShowInteractable : MonoBehaviour
{
    [SerializeField] private Tile[] interactableTiles;
    [SerializeField] private TileDictionary tileDictionary;
    [SerializeField] private Transform player;
    [Header("Debug")]
    [SerializeField] private DevKit dev;
    private Vector3Int _lastInteractiveCell;

    private void Update()
    {
        Vector3Int targetCell = tileDictionary.GetFacingCell(player);
        if (tileDictionary.VerifySoil(targetCell) && !tileDictionary.Interactables.ContainsKey(targetCell))
        {
            Soil soil = new Soil(dev);
            tileDictionary.Register(targetCell, soil);
            dev.AddSoil(soil);
        }
        
        if (tileDictionary.Interactables.ContainsKey(targetCell))
            ShowHighlight(targetCell);
        else
            tileDictionary.SetHighlight(_lastInteractiveCell, false);
    }

    private void ShowHighlight(Vector3Int targetCell)
    {
        tileDictionary.SetHighlight(targetCell, true);

        _lastInteractiveCell = targetCell;
    }
}