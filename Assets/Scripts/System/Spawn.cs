using System;
using UnityEngine;

public class Spawn : MonoBehaviour, IMenu
{
    [SerializeField] private Transform startingPoint;
    [SerializeField] private GameObject comfirmEndDayMenu;

    public event Action OnMenuChange;

    public bool IsOpen() => comfirmEndDayMenu.activeSelf ;

    private void Start()
    {
        if (PauseManager.Instance != null)
            PauseManager.Instance.RegisterMenu(this);
    }

    private void OnDestroy()
    {
        PauseManager.Instance.UnregisterMenu(this);
    }

    public void CloseMenu()
    {
        comfirmEndDayMenu.SetActive(false);
        OnMenuChange?.Invoke();
    }

    public void OpenMenu()
    {
        comfirmEndDayMenu.SetActive(true);
        OnMenuChange?.Invoke();
    }

    public void SpawnTarget(Transform target)
    {
        target.position = startingPoint.position;
    }
}
