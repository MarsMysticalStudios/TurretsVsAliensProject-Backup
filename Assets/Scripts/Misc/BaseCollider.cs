using UnityEngine;

public class BaseCollider : MonoBehaviour
{
    EntityStats entityStats;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Debug.Log("Colidiu com inimigo!");
            entityStats = collision.GetComponent<EntityStats>();
            entityStats.TakeDamage(entityStats.maxHp + 1);
        } 
    }
}
