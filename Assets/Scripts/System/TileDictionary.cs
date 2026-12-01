using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileDictionary : MonoBehaviour
{
    [SerializeField] private TileRules rules;
    [SerializeField] private Tilemap outerLayer;
    [SerializeField] private Tilemap tileLayer;
    [SerializeField] private DevKit dev;
    private Dictionary<Vector3Int, Soil> interactables;
    public Dictionary<Vector3Int, Soil> Interactables => interactables;

    public void Register(Vector3Int cell, Soil target) => interactables[cell] = target;
    public void Unregister(Vector3Int cell) => interactables.Remove(cell);

    private const float HALF_TILE = 0.5f;

    private void Start()
    {
        interactables = new();
    }

    public Vector3Int GetFacingCell(Transform target)
    {
        Vector3 targetWorldPos = target.position + -target.up * HALF_TILE;
        return tileLayer.WorldToCell(targetWorldPos);
    }

    public void SetHighlight(Vector3Int tilePos, bool highlight)
    {
        outerLayer.SetTile(tilePos, highlight ? rules.Highlight : null);
    }

    public bool VerifySoil(Vector3Int tilePos)
    {
        if (tileLayer.GetTile(tilePos) == rules.Soil)
            return true;

        return false;
    }

    public void UpdateTile(Vector3Int targetCell, Item item, out bool hasDoneIt)
    {

        Soil soil = interactables[targetCell];
        soil.Interact(item, out bool didIt);
        hasDoneIt = didIt;
        Debug.Log(hasDoneIt);

        if (soil.IsPlowed & !soil.IsWet)
        {
            tileLayer.SetTile(targetCell, rules.Plown);
        }
        else if (soil.IsWet)
        {
            tileLayer.SetTile(targetCell, rules.Watered);
        }

        if (soil.IsFree && soil.IsPlanted && didIt)
        {
            soil.Occupy();
            GameObject go = Instantiate(item.Prefab, tileLayer.GetCellCenterWorld(targetCell), Quaternion.identity);
            Seed seed = go.GetComponent<Seed>();
            DayManager.Instance.RegisterSeed(seed);
                seed.SetSoil(soil);
        }

        if (soil.IsFree && soil.HasStand && didIt)
        {
            Instantiate(item.Prefab, tileLayer.GetCellCenterWorld(targetCell), Quaternion.identity);
        }
    }

    public void Rain()
    {
        foreach(KeyValuePair<Vector3Int, Soil> soil in interactables)
        {
            if (soil.Value.IsPlowed & !soil.Value.IsWet)
            {
                soil.Value.Wet();
                tileLayer.SetTile(soil.Key, rules.Watered);
            }
        }
    }

    public void Dry()
    {
        foreach(KeyValuePair<Vector3Int, Soil> i in interactables)
        {
                tileLayer.SetTile(i.Key, rules.Plown);
                i.Value.Dry();

                if (!i.Value.IsPlanted)
                {
                    i.Value.ResetSoil(null);
                    tileLayer.SetTile(i.Key, rules.Soil);
                }
        }
    }
}