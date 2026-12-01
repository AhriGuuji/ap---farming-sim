using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using DPUtils.Systems.DateTime;

public class DevKit : MonoBehaviour
{
    [Header("Cheats")]
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private ToolData hoe, scythe, watering, seed, axe, pickaxe;
    [SerializeField] private ItemData wheat;
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private GameObject rain;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(0.1f);

        inventory.TryAddItem(hoe);
        inventory.TryAddItem(scythe);
        inventory.TryAddItem(watering);
        inventory.TryAddItem(axe);
        inventory.TryAddItem(pickaxe);
    }

    private void Update()
    {
        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            inventory.TryAddItem(seed);
        }

        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            inventory.TryAddItem(wheat);
        }

        if (Keyboard.current.oKey.wasPressedThisFrame)
        {
            if(DayManager.Instance != null)
                DayManager.Instance.EndDay();
        }

        if (Keyboard.current.pKey.wasPressedThisFrame)
            rain.SetActive(!rain.activeSelf);

        if(timeManager.GetDateTime.HasDayChanged)
        {
            timeManager.DayAlreadyChanged();
        }
    }
}