using UnityEngine;
using UnityEngine.InputSystem;

public class CustomCursor : MonoBehaviour
{
    public static CustomCursor Instance { get; private set; }
    [SerializeField] private Vector2 cursorOffset;
    [SerializeField] private Texture2D customCursorTexture;

    private void Awake()
    {
        if (Instance != null && Instance != this) 
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        UpdateCursor(customCursorTexture);
    }

    public void UpdateCursor(Texture2D text)
    {
        if (customCursorTexture != null)
            Cursor.SetCursor(text, cursorOffset, CursorMode.Auto);
    }

    public void RestoreCursor()
    {
        if (customCursorTexture != null)
            Cursor.SetCursor(customCursorTexture, cursorOffset, CursorMode.Auto);
    }
}