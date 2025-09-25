using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float _projectileDamage;
    [SerializeField] private float _projectileSpeed;
    [SerializeField] private Transform _projectileTarget;
    [SerializeField] private ProjectileType _projectileType;

    private Vector3 trajectoryStartPoint;
    private Vector3 trajectoryEndPoint;
    private float trajectoryProgress = 0f;

    [Header("Curva para projéteis em arco")]
    [SerializeField] private AnimationCurve _projectileCurve;
    [SerializeField] private float _arcHeight = 3f; 

    public float ProjectileDamage => _projectileDamage;

    void Start()
    {
        trajectoryStartPoint = transform.position;

        if (_projectileTarget != null)
            trajectoryEndPoint = _projectileTarget.position;
        else
            trajectoryEndPoint = transform.position + transform.up * 10f; 
    }

    void FixedUpdate()
    {
        if (_projectileType == ProjectileType.Mortar)
        {
            MoveMortar();
        }
        else
        {
            MoveNormal();
        }
    }

    void MoveNormal()
    {
        if (_projectileTarget == null)
        {
            transform.position += transform.up * _projectileSpeed * Time.deltaTime;
            Collider2D[] mortarEnemies = Physics2D.OverlapCircleAll(transform.position, 3f); foreach (var enemy in mortarEnemies)
            {
                if (enemy.CompareTag("Enemy")) enemy.GetComponent<EntityStats>().TakeDamage(_projectileDamage);
                Destroy(gameObject);
            }
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, _projectileTarget.position, _projectileSpeed * Time.deltaTime);

            Vector3 direction = (_projectileTarget.position - transform.position).normalized;
            if (direction != Vector3.zero)
                transform.up = direction;
        }
    }

    void MoveMortar()
    {
        if (_projectileTarget == null)
        {
            transform.position += transform.up * _projectileSpeed * Time.deltaTime;
            Destroy(gameObject, 2f);
        }

        trajectoryProgress += Time.deltaTime * (_projectileSpeed / Vector3.Distance(trajectoryStartPoint, trajectoryEndPoint));
        trajectoryProgress = Mathf.Clamp01(trajectoryProgress);

        // Horizontal Interpolation
        Vector3 nextPos = Vector3.Lerp(trajectoryStartPoint, trajectoryEndPoint, trajectoryProgress);

        // Vertical Curve
        float curveValue = _projectileCurve.Evaluate(trajectoryProgress);
        nextPos.y += curveValue * _arcHeight;

        transform.position = nextPos;

        // Rotate the projectile to face the next position
        if (trajectoryProgress < 1f)
            transform.up = (nextPos - transform.position).normalized;

        if (trajectoryProgress >= 1f)
            switch (_projectileType)
            {
                // Area Damage
                case ProjectileType.Mortar:
                    Collider2D[] mortarEnemies = Physics2D.OverlapCircleAll(transform.position, 3f); foreach (var enemy in mortarEnemies)
                    {
                        if (enemy.CompareTag("Enemy")) enemy.GetComponent<EntityStats>().TakeDamage(_projectileDamage);
                        Destroy(gameObject);
                    }
                break;
            }
    }


    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            switch (_projectileType)
            {
                case ProjectileType.Normal:
                    collision.GetComponent<EntityStats>().TakeDamage(_projectileDamage);
                    break;

                case ProjectileType.Area:
                    Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, 2f); foreach (var enemy in enemies)
                    {
                        if (enemy.CompareTag("Enemy")) enemy.GetComponent<EntityStats>().TakeDamage(_projectileDamage);
                    }
                    break;

                case ProjectileType.Sniper:
                    collision.GetComponent<EntityStats>().TakeDamage(_projectileDamage);
                    
                    return; // Donot destroy the projectile on collision
            }
            if(_projectileType != ProjectileType.Mortar)
                Destroy(gameObject);

        }
    }


    public void SetProjectileDamage(float damage) => _projectileDamage = damage;
    public void SetProjectileTarget(Transform target) => _projectileTarget = target;
    public void SetProjectileType(ProjectileType type) => _projectileType = type;
}
