using UnityEngine;
using UnityEngine.UI;

public class ShopItem : MonoBehaviour
{
     private Turret turret;

    [SerializeField] private GameObject ShopItemButton;
    [SerializeField] private Text TurretNameHolder;
    [SerializeField] private Text TurretHp;
    [SerializeField] private Text HpValue;
    [SerializeField] private Text TurretLevel;
    [SerializeField] private Text LevelValue;
    [SerializeField] private Text TurretCost;
    [SerializeField] private Text CostValue;
    [SerializeField] private Text TurretDamage;
    [SerializeField] private Text DamageValue;
    [SerializeField] private Text TurretCadence;
    [SerializeField] private Text CadenceValue;
    [SerializeField] private Text TurretDescription;
    [SerializeField] private Text TurretPrice;
    [SerializeField] private Image TurretIcon;

    CardStoreManager cardStoreManager;
    WaveManager waveManager;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       cardStoreManager = GameObject.Find("CardStore_Manager").GetComponent<CardStoreManager>();
       waveManager = GameObject.Find("WaveManager").GetComponent<WaveManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //Function to setup the turret UI in the store
    public void Setup(Turret turret)
    {
        this.turret = turret;
        TurretNameHolder.text = turret.TurretName;
        TurretHp.text = "HP";
        HpValue.text = turret.TurretHp.ToString();
        TurretLevel.text = "LV";
        LevelValue.text = turret.TurretLevel.ToString();
        TurretCost.text = "Cost";
        CostValue.text = turret.TurretCost.ToString();
        TurretDamage.text = "Damage";
        DamageValue.text = turret.TurretDamage.ToString();
        TurretCadence.text = "Cadence";
        CadenceValue.text = turret.TurretAttackSpeed.ToString();
        TurretDescription.text = turret.TurretDescription;
        TurretPrice.text = turret.TurretCost.ToString();
        TurretIcon.sprite = turret.TurretIcon;
    }

    //Function to set the turret
    public void SelectedTurret()
    {
        cardStoreManager.HideStore();
        waveManager.ButtonStartWave.SetActive(true);
        TurretConstructorManager.Instance.SelectedTurret(turret);
    }
}
