using UnityEngine;

public class Highlight : MonoBehaviour
{
    [SerializeField] private SpriteRenderer highlight;
    [SerializeField] private Material outlineMaterial, defaultMaterial;

    public void TurnHighlight(bool turnOn)
    {
        highlight.material = turnOn ? outlineMaterial : defaultMaterial;
    }
}