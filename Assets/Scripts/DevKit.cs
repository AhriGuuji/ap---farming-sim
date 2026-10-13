using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class DevKit : MonoBehaviour
{
    [Header("Inventory Cheats")]
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private ItemData hoe;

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
        }
    }
}