using System;

public interface IMenu
{
    public void OpenMenu();
    public void CloseMenu();

    public event Action OnMenuChange;
}