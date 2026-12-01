using UnityEngine;

public class Entrance : MonoBehaviour
{
    [SerializeField] private Transform endPoint;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PlayerMovement player))
            player.transform.position = endPoint.position;
    }
}
