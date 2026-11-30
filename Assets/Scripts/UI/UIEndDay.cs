using System;
using UnityEngine;

public class UIEndDay : MonoBehaviour, IMenu
{
    [SerializeField] private GameObject endDayMenu;
    public event Action OnMenuChange;

    private void Start()
    {
        PauseManager.Instance.RegisterMenu(this);
    }

    public void CloseMenu()
    {
        OnMenuChange?.Invoke();
        throw new System.NotImplementedException();
    }

    public void OpenMenu()
    {
        OnMenuChange?.Invoke();
        endDayMenu.SetActive(true);
    }
}