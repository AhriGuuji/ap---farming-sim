using System;

public interface IMenu
{
    public void OpenMenu();
    public void CloseMenu();
    public bool IsOpen();
    public event Action OnMenuChange;
}