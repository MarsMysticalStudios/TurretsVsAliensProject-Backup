using UnityEngine;

public class EnemyController : MonoBehaviour
{

    EntityStats entityStats;

    

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        entityStats = GetComponent<EntityStats>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Function to move the enemy towards the target

    void Death()
    {
        entityStats.TakeDamage(entityStats.maxHp + 1);
    }

}
