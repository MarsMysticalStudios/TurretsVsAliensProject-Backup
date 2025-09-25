using UnityEngine;

[CreateAssetMenu(fileName = "SpawnpointUnlockInfo", order = 3)]
public class SpawnPointInfo : ScriptableObject
{
    public Transform spawnPoint;
    public int unlockWave;
}
