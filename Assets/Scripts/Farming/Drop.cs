using UnityEngine;

public class Drop : MonoBehaviour
{
    [SerializeField] private ItemData item;
    private bool _isCollected = false;
    [Header("Animation Through iTween")]
    [SerializeField] private Transform targetPosition;
    [SerializeField] private float jumpHeight = 1.0f;
    public ItemData Item => item;
    public bool IsCollected => _isCollected;

    public void DropItem()
    {
        Vector3 startPos = transform.position;
        Vector3 endPos = targetPosition.position; // Target ground position
        Vector3 midPos = (startPos + endPos) / 2 + Vector3.up * jumpHeight; // Apex

        iTween.MoveTo(gameObject, iTween.Hash(
            "path", new Vector3[] { startPos, midPos, endPos },
            "time", 0.5f,
            "easetype", iTween.EaseType.linear
        ));
    }

    public void MoveTowardsTarget(Vector3 targetPosition)
    {
        iTween.MoveTo(gameObject, iTween.Hash(
            "position", targetPosition,
            "time", 0.5f,
            "easetype", iTween.EaseType.linear,
            "oncomplete", "OnReachTarget"
        ));
    }

    private void OnReachTarget()
    {
        Destroy(gameObject);
    }

    public void Collect()
    {
        _isCollected = true;
    }

    public virtual bool CanBeCollected()
    {
        return !_isCollected;
    }
}