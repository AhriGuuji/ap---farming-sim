using UnityEngine;

public class Highlight : MonoBehaviour
{
    [SerializeField] private SpriteRenderer highlight;

    public void TurnHighlight(bool turnOn)
    {
        highlight.enabled = turnOn;
    }
}