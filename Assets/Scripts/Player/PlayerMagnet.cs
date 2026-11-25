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
                var item = itemDrop.Item is ToolData 
                    ? (Item)new ToolItem(itemDrop.Item as ToolData) 
                    : new FarmingItem(itemDrop.Item);
                
                if (playerInventory.AddItem(item))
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