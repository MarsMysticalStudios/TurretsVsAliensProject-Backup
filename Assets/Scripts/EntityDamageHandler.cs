using UnityEngine;
using System;
using System.Collections;
using UnityEngine.Rendering;

public class EntityDamageHandler : MonoBehaviour
{
    public static event Action<EntityStats> OnEntityDeath;
    public event Action<EntityStats> OnDeathLocal;

    private WaveManager waveManager;

    void Start()
    {
        waveManager = GameObject.Find("WaveManager").GetComponent<WaveManager>();
    }

    [Header ("Dependencies")]
    [Tooltip("Drag the Entity Stats here!")]
    [SerializeField] private EntityStats _Stats;

    [Header ("Death Settings")]
    [SerializeField] private float _DeathDelay = 0.5f;

    private void OnEnable()
    {
        _Stats.OnDeath += DeathHandle;
    }

    private void OnDisable()
    {
        _Stats.OnDeath -= DeathHandle;
    }

    private void DeathHandle(EntityStats stats) => StartCoroutine(DeathSequence(stats));

    

    public IEnumerator DeathSequence( EntityStats stats )
    {
        Debug.Log("Dead!");
        yield return new WaitForSeconds(_DeathDelay);

        if (waveManager != null)
            waveManager.EnemyDeath();

        OnEntityDeath?.Invoke(stats);
        OnDeathLocal?.Invoke(stats);

        Destroy(gameObject);
    }
}
