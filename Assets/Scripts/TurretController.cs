using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TurretController : MonoBehaviour
{
    [Header("Turret SettingsController")]
    [SerializeField] private Turret turretData;
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private float _attackCooldown;

    [Header("Mira da Torre")]
    [SerializeField] private Transform _sightPoint;
    [SerializeField] private float _shootAngle = 45f;

    

    //Build Mode
    private bool isBuilding = true;
    private bool canPlace = false;

    private EntityStats entityStats;

    private void Awake()
    {
        entityStats = GetComponentInChildren<EntityStats>();

        if (turretData == null)
        {
            Debug.LogError("TurretController: turretData não está atribuído no Inspector!");
            return;
        }
        if (entityStats == null)
        {
            Debug.LogError("TurretController: EntityStats não encontrado no GameObject!");
            return;
        }

        //Initialize turret stats from the ScriptableObject
        entityStats.setHP(turretData.TurretHp);
        entityStats.setDefense(turretData.TurretDefense);
        entityStats.setDamage(turretData.TurretDamage);
        entityStats.setAttackSpeed(turretData.TurretAttackSpeed);
        entityStats.setRange(turretData.TurretRange);
        entityStats.setEnergy(turretData.MaxEnergy);
    }

    private void FixedUpdate()
    {
       Attack();
    }

    private void Update()
    {
      
    }

    private void OnEnable()
    {
        var damageHandler = GetComponent<EntityDamageHandler>();
        if (damageHandler != null)
            damageHandler.OnDeathLocal += HandleTurretDeath;
    }

    private void OnDisable()
    {
        var damageHandler = GetComponent<EntityDamageHandler>();
        if (damageHandler != null)
            damageHandler.OnDeathLocal -= HandleTurretDeath;
    }

    private void HandleTurretDeath(EntityStats stats)
    {
        Debug.Log($"{gameObject.name} foi destruída!");
    }

    List<GameObject> FindTargets()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        List<GameObject> targetsInRange = new List<GameObject>();

        Vector3 direcaoMira = (_sightPoint.position - transform.position).normalized;

        foreach (GameObject enemy in enemies)
        {
            float distanceToEnemy = Vector3.Distance(transform.position, enemy.transform.position);
            if (distanceToEnemy <= entityStats.range)
            {
                // Checa ângulo
                Vector3 dirInimigo = (enemy.transform.position - transform.position).normalized;
                float angulo = Vector3.Angle(direcaoMira, dirInimigo);

                if (angulo <= _shootAngle / 2f) // /2 porque ângulo é de ponta a ponta
                {
                    targetsInRange.Add(enemy);
                }
            }
        }

        return targetsInRange;
    }

    void ShootProjectile(GameObject target, float damage, ProjectileType projectileType)
    {
        var projectile_instance = Instantiate(_projectilePrefab, _sightPoint.position, Quaternion.identity);
        var projectile = projectile_instance.GetComponent<Projectile>();
        projectile.SetProjectileDamage(damage);
        projectile.SetProjectileTarget(target.transform);
        projectile.SetProjectileType(projectileType);
    }

    void Attack()
    {
        if ( _attackCooldown < entityStats.attackSpeed)
        {
            _attackCooldown += Time.deltaTime;
            return;
        }

        List<GameObject> targets = FindTargets();
        if (targets.Count == 0) return;

        ProjectileType projectileType = ProjectileType.Normal; // default

        switch (turretData.TurretType)
        {
            case TurretType.Normal: projectileType = ProjectileType.Normal; break;
            case TurretType.Area: projectileType = ProjectileType.Area; break;
            case TurretType.Sniper: projectileType = ProjectileType.Sniper; break;
            case TurretType.Laser: projectileType = ProjectileType.Laser; break;
            case TurretType.Double: projectileType = ProjectileType.Double; break;
            case TurretType.Mortar: projectileType = ProjectileType.Mortar; break;
            case TurretType.Fort: projectileType = ProjectileType.Fort; break;
        }

        foreach (var target in targets)
        {
            ShootProjectile(targets[0], entityStats.Damage, projectileType);
        }

        _attackCooldown = 0f;
    }

    

    private void OnDrawGizmos()
    {
        if (_sightPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, _sightPoint.position);

            // Desenha cone no editor
            Vector3 direcaoMira = (_sightPoint.position - transform.position).normalized;
            Quaternion esquerdaRot = Quaternion.AngleAxis(-_shootAngle / 2f, Vector3.forward);
            Quaternion direitaRot = Quaternion.AngleAxis(_shootAngle / 2f, Vector3.forward);

            Gizmos.color = Color.cyan;
            Gizmos.DrawRay(transform.position, esquerdaRot * direcaoMira * turretData.TurretRange);
            Gizmos.DrawRay(transform.position, direitaRot * direcaoMira * turretData.TurretRange);
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, turretData.TurretRange);
    }

    
}
