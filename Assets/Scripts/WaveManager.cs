using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;

public class WaveManager : MonoBehaviour
{

    [SerializeField] private CardStoreManager cardStoreManager;
    [SerializeField] private GameObject StartWaveButton;
    [SerializeField] private int _waveNumber;
    [SerializeField] private EnemyUnlockinfo[] _allEnemies;
    [SerializeField] private int _enemySpawnedNumber;
    [SerializeField] private int _enemySpawnedLeft;
    [SerializeField] private Transform[] _allSpawnpoints;
    [SerializeField] private int[] _spawnpointUnlockWaves;
    [SerializeField] private float _spawn_Cooldown;
    [SerializeField] private float _spawn_CooldownCounter;
    [SerializeField] private bool canSpawn = false;

    private List<GameObject> _currentWaveEnemies = new List<GameObject>();

    private List<Transform> _currentWaveSpawnpoints = new List<Transform>();

    [SerializeField] private bool _exclusiveSpawnpoint = false;

    public int EnemiesLeft => _enemySpawnedLeft;
    public GameObject ButtonStartWave => StartWaveButton;

    public int CurrentWaveNumber => _waveNumber;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        if (canSpawn) { SpawnEnemies(); }
        
    }


    public void StartWave()
    {
        StartWaveButton.SetActive(false);
        _enemySpawnedNumber = 0;
        _currentWaveEnemies.Clear();

        // 1. Filter the enemies that are unlocked for the current wave
        List<GameObject> unlocked = new List<GameObject>();
        foreach (var info in _allEnemies)
        {
            if (_waveNumber >= info.unlockWave)
                unlocked.Add(info.enemyPrefab);
        }

        // Filter the exclusive spawnpoints based on the current wave number
        int exclusiveIndex = -1;
    for (int i = 0; i < _allSpawnpoints.Length; i++)
    {
        if (_waveNumber == _spawnpointUnlockWaves[i])
        {
            exclusiveIndex = i;
            break;
        }
    }

    if (exclusiveIndex != -1)
    {
            // Only use the exclusive spawnpoint for this wave
            _currentWaveSpawnpoints.Add(_allSpawnpoints[exclusiveIndex]);
        _exclusiveSpawnpoint = true;
    }
    else
    {
        // Use all spawnpoints if no exclusive spawnpoint is found
        for (int i = 0; i < _allSpawnpoints.Length; i++)
        {
            if (_waveNumber >=_spawnpointUnlockWaves[i])
                _currentWaveSpawnpoints.Add(_allSpawnpoints[i]);
        }
        _exclusiveSpawnpoint = false;
    }

        // 2. Set the number of enemies for the wave
        int nEnemies = 5 + 2 * _waveNumber;
        _enemySpawnedLeft = nEnemies;

        if (unlocked.Count == 0)
        {
            Debug.LogError("Nenhum inimigo desbloqueado para esta wave! Verifique os valores de unlockWave e _waveNumber.");
            return;
        }

        // 3. Spawn the enemies
        for (int i = 0; i < nEnemies; i++)
        {

            var prefab = unlocked[Random.Range(0, unlocked.Count)];
            _currentWaveEnemies.Add(prefab);
        }

        canSpawn = true;
        _spawn_CooldownCounter = 0f;
    }

    void SpawnEnemies()
    {
        if (_enemySpawnedNumber < _currentWaveEnemies.Count && _spawn_CooldownCounter <= 0f)
        {
            var enemyPrefab = _currentWaveEnemies[_enemySpawnedNumber];
            var spawnPoint = _currentWaveSpawnpoints[Random.Range(0, _currentWaveSpawnpoints.Count)];
            Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
            _enemySpawnedNumber++;
            _spawn_CooldownCounter = _spawn_Cooldown;
        }
        else
        {
            _spawn_CooldownCounter -= Time.deltaTime;
        }
    }

    public void EndWave()
    {
        if(_enemySpawnedLeft <= 0 )
        {
            canSpawn = false;
            _waveNumber++;
            _exclusiveSpawnpoint = false;
            cardStoreManager.ShowStore();
            Debug.Log("Wave " + _waveNumber + " completed!");
        }
        else
        {

            Debug.Log("Enemies left: " + _enemySpawnedLeft);
        }
    }

    public void EnemyDeath()
    {
        _enemySpawnedLeft--;
        if (_enemySpawnedLeft <= 0)
        {
            EndWave();
        }
    }

   
}
