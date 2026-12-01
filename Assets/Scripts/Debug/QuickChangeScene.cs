using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class QuickChangeScene : MonoBehaviour {
    [SerializeField] private string artScene = "Art_Scene";

    private void Update()
    {
        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(artScene);
        }
    }
}