using UnityEngine;

public class TimestampAppearDIsappear : MonoBehaviour
{
    [SerializeField] private GameObject messageText;

    public void ShowMessage()
{
    messageText.SetActive(true);
}

public void HideMessage()
{
    messageText.SetActive(false);
}
}
