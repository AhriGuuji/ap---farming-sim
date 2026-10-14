using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Collections;

public class DevKit : MonoBehaviour
{
    [Header("Inventory Cheats")]
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private ItemData hoe, watering, seed;
    [SerializeField] private List<Seed> seeds;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(0.1f);

    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {

        }

        if (Keyboard.current.iKey.wasPressedThisFrame)
        {
            inventory.AddItem(new FarmingItem(hoe));
            inventory.AddItem(new FarmingItem(watering));
            inventory.AddItem(new FarmingItem(seed));
        }

        if (Keyboard.current.oKey.wasPressedThisFrame)
        {
            
        }
    }

    public void AddSeed(Seed seed)
    {
        seeds.Add(seed);
    }
}