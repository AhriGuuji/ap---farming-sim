public class Drop : MonoBehaviour
{
    [Header("Animation Through iTween")]
    [SerializeField] private Transform targetPosition;
    [SerializeField] private float jumpHeight = 1.0f;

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
        
    }
}