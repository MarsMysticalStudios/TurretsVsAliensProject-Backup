using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public enum EntityType { Turret, Enemy}

public class EntityStats : MonoBehaviour
{
    [Header("Entity Type")]
    [field: SerializeField] public EntityType entityType { get; private set; }

    [Header("Stats")]
    [field: SerializeField] public float maxHp { get; private set; }
    [field: SerializeField] public float Hp { get; private set; }
    [field: SerializeField] public float baseSpeed { get; private set; }
    [field: SerializeField] public float Speed { get; private set; }
    [field: SerializeField] public float baseDefense { get; private set; }
    [field: SerializeField] public float Defense { get; private set; }
    [field: SerializeField] public float Damage { get; private set; }
    [field: SerializeField] public float attackSpeed { get; private set; }
    [field: SerializeField] public float range { get; private set; }

    [Header("Energy")]
    [field: SerializeField] public int MaxEnergy { get; private set; }
    [field: SerializeField] public int CurrentEnergy { get; private set; }

    private bool isDead;

    private void Awake()
    {
        //Initialize Stats
        Hp = maxHp;
        Speed = baseSpeed;

        // Set if entity is turret or enemy
        if (entityType == EntityType.Enemy)
            Speed = baseSpeed;
        else
            Speed = 0; // Turret do not move
    }

   public void setHP(float newHp)
    {
        maxHp = newHp;
        Hp = newHp;
    }
   public void setSpeed(float newSpeed)
    {
        if (entityType == EntityType.Enemy)
            Speed = newSpeed;
    }
   public void resetSpeed()
    {
        if (entityType == EntityType.Enemy)
            Speed = baseSpeed;
    }
   public void setDefense(float newDefense)
    {
        baseDefense = newDefense;
        Defense = newDefense;
    }
    public void setEnergy(int newMaxEnergy)
    {
        MaxEnergy = newMaxEnergy;
        CurrentEnergy = newMaxEnergy;
    }
    public void setDamage(float newDamage) => Damage = newDamage;
    public void setAttackSpeed(float newAttackSpeed) => attackSpeed = newAttackSpeed;
    public void setRange(float newRange) => range = newRange;

    public event Action<EntityStats> OnDeath;

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        Debug.Log($"{gameObject.name} took {damage} damage");

        Hp -= damage;
        if (Hp <= 0)
        {
            isDead = true;
            OnDeath?.Invoke(this);  
        }
    }

   

}
