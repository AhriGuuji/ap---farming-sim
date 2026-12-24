using UnityEngine;

public class Drop : MonoBehaviour
{
    [SerializeField] private ItemData item;
    [SerializeField] private bool isCollected = false;
    [Header("Animation Through iTween")]
    [SerializeField] private Transform targetPosition;
    [SerializeField] private float jumpHeight = 1.0f;
    public ItemData Item => item;
    public bool IsCollected => isCollected;

    public void DropItem(Vector3? position = null)
    {
        Vector3 startPos = transform.position;
        Vector3 endPos = position == null ? targetPosition.localPosition : (Vector3)position; // Target ground position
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
            "time", 0.2f,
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
        isCollected = true;
    }

    public void EnableCollect()
    {
        isCollected = false;
    }

    public virtual bool CanBeCollected()
    {
        return !isCollected;
    }

    public void SetItem(ItemData itemData)
    {
        item = itemData;
    }
}