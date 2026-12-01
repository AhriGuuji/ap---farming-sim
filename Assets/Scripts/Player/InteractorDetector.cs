using UnityEngine;
using UnityEngine.Tilemaps;

public class InteractorDetector : MonoBehaviour
{
    [Header("Object Detection")]
    [SerializeField] private Transform interactionPoint;
    [SerializeField] private float interactionRange;
    [SerializeField] private LayerMask interactionLayer;
    [Header("Tile Detection")]
    [SerializeField] private TileDictionary tileDictionary;
    [Header("Target Settings")]
    [SerializeField] private Transform player;
    [Header("Debug")]
    [SerializeField] private DevKit dev;
    private Vector3Int _lastHighlightedCell;
    private Vector3Int _targetCell;
    private Highlight _lastTargetHighlight;

    public IInteractable Target { get; private set; }

    private void Update()
    {
        Collider2D hit = Physics2D.OverlapCircle(interactionPoint.position, interactionRange, interactionLayer);
        
        if (hit != null && hit.TryGetComponent(out IInteractable interactable))
        {
            Target = interactable;
            if (hit.TryGetComponent(out Highlight highlight))
            {
                highlight.TurnHighlight(true);
                _lastTargetHighlight = highlight;
            }
        }
        else
        {
            Target = null;
            if (_lastTargetHighlight != null)
            {
                _lastTargetHighlight.TurnHighlight(false);
                _lastTargetHighlight = null;
            }
        }

        //// TILE DETECTION ////
        _targetCell = tileDictionary.GetFacingCell(player);
        if (tileDictionary.VerifySoil(_targetCell) && !tileDictionary.Interactables.ContainsKey(_targetCell))
        {
            Soil soil = new Soil();
            tileDictionary.Register(_targetCell, soil);
        }
        
        if (tileDictionary.Interactables.ContainsKey(_targetCell))
            ShowHighlight(_targetCell);
        else
            tileDictionary.SetHighlight(_lastHighlightedCell, false);
    }

    private void ShowHighlight(Vector3Int targetCell)
    {
        tileDictionary.SetHighlight(_lastHighlightedCell, false);

        tileDictionary.SetHighlight(targetCell, true);

        _lastHighlightedCell = targetCell;
    }

    public void ChangeTile(Item item, out bool done)
    {
        done = false;
        if (!tileDictionary.Interactables.ContainsKey(_targetCell))
            return;

        tileDictionary.UpdateTile(_targetCell, item, out bool didIt);
        done = didIt;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.hotPink;
        Gizmos.DrawSphere(interactionPoint.position, interactionRange);
    }
}