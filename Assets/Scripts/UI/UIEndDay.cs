using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class UIEndDay : MonoBehaviour, IMenu
{
    [SerializeField] private GameObject endDayMenu;
    [SerializeField] private TextMeshProUGUI profitText, platesServedText;

    public bool IsActive => endDayMenu.activeSelf;
    public event Action OnMenuChange;
    public bool IsOpen() => endDayMenu.activeSelf;

    private void Start()
    {
        if (PauseManager.Instance != null)
            PauseManager.Instance.RegisterMenu(this);
    }

    private void OnDestroy()
    {
        if (PauseManager.Instance != null)
            PauseManager.Instance.UnregisterMenu(this);
    }

    private void Update()
    {
        if (IsActive)
            if (Keyboard.current.eKey.wasPressedThisFrame || Mouse.current.leftButton.wasPressedThisFrame)
                CloseMenu();
    }

    public void ChangeProfitText(string newText)
    {
        profitText.text = newText;
    }

    public void ChangePlatesServedText(string newText)
    {
        platesServedText.text = newText;
    }

    public void CloseMenu()
    {
        endDayMenu.SetActive(false);
        OnMenuChange?.Invoke();
    }

    public void OpenMenu()
    {
        print(name + "!!!");
        print(endDayMenu);
        endDayMenu.SetActive(true);
        OnMenuChange?.Invoke();
    }
}