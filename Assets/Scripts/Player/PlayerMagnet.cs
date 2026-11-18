using UnityEngine;

public class PlayerMagnet : MonoBehaviour
{
    [SerializeField] private PlayerInventory playerInventory;
    [Header("Magnet Settings")]
    [SerializeField] private float magnetRadius = 5f;
    [SerializeField] private LayerMask itemLayer;

    private void FixedUpdate()
    {
        Collider2D[] itemsInRange = Physics2D.OverlapCircleAll(transform.position, magnetRadius, itemLayer);

        foreach (Collider2D itemCollider in itemsInRange)
        {
            Drop itemDrop = itemCollider.GetComponent<Drop>();
            if (itemDrop != null && !itemDrop.IsCollected && itemDrop.CanBeCollected())
            {
                if (playerInventory.AddItem(new FarmingItem(itemDrop.Item)))
                {
                    itemDrop.Collect();
                    itemDrop.MoveTowardsTarget(transform.position);
                }
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, magnetRadius);
    }
}