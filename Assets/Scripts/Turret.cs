using System.Globalization;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

[CreateAssetMenu(fileName = "New Turret")]
public class Turret : ScriptableObject
{
    [Header("Turret Stats")]
    [SerializeField] private GameObject turretPrefab;
    [SerializeField] private Sprite turretIcon;
    [SerializeField] private string turretName;
    [SerializeField] private string turretDescription;
    [SerializeField] private int turretLevel;
    [SerializeField] private int maxEnergy;
    [SerializeField] private int currentEnergy;
    [SerializeField] private float turretHp;
    [SerializeField] private float turretDamage;
    [SerializeField] private float turretDefense;
    [SerializeField] private float turretAttackSpeed;
    [SerializeField] private float turretRange;
    [SerializeField] private int turretCost;
    [SerializeField] private int unlockWave;
                     
    [SerializeField] private TurretType turretType;

    //Getters
    public GameObject TurretPrefab => turretPrefab;
    public TurretType TurretType => turretType;

    public string TurretName => turretName;
    public string TurretDescription => turretDescription;
    public int TurretLevel => turretLevel;
    public int MaxEnergy => maxEnergy;
    public int CurrentEnergy => currentEnergy;
    public float TurretHp => turretHp;
    public float TurretDamage => turretDamage;
    public float TurretDefense => turretDefense;
    public float TurretAttackSpeed => turretAttackSpeed;
    public float TurretRange => turretRange;
    public int TurretCost => turretCost;
    public int UnlockWave => unlockWave;
    public Sprite TurretIcon => turretIcon;

    
}
