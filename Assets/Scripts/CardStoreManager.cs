using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class CardStoreManager : MonoBehaviour
{

    [Header("CardStoreManager")]

    [SerializeField] private GameObject _storeObject;
    [SerializeField] private GameObject ShopBG;
    [SerializeField] private GameObject ShopItemPrefab;

    [SerializeField] private GameObject WaveManager;

    [Tooltip("List of Turrets")]
    [SerializeField] private List<Turret> _shopItems;
    [SerializeField] private List<Turret> _unlockedTurrets = new List<Turret>();
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        WaveManager.GetComponent<WaveManager>().ButtonStartWave.SetActive(false);
        RandomItems();
        ShowStore();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowStore()
    {
        _storeObject.SetActive(true);
        
    }

    public void HideStore()
    {
        _storeObject.SetActive(false);
    }

    void RandomItems()
    {

        // clean the old items
        foreach (Transform child in ShopBG.transform)
        {
            Destroy(child.gameObject);
        }

        // Get the current wave number from the WaveManager
        List<Turret> availableTurrets = new List<Turret>();

        // Check if WaveManager is assigned
        if (WaveManager == null)
        {
            Debug.LogError("WaveManager is not assigned in CardStoreManager.");
            return;
        }

        // Get the current wave number
        int currentWave = WaveManager.GetComponent<WaveManager>().CurrentWaveNumber;

        // Add turrets to the availableTurrets list
        foreach (Turret turret in _shopItems)
        {
            if (turret.UnlockWave <= currentWave)
            {
                availableTurrets.Add(turret);
            }
        }

        // Select 3 random turrets
        for (int i = 0; i < 3; i++)
        {
            int randomIndex = Random.Range(0, availableTurrets.Count);
            Turret selectedTurret = availableTurrets[randomIndex];

            GameObject new_shopItem = Instantiate(ShopItemPrefab, ShopBG.transform); 
            new_shopItem.GetComponent<ShopItem>().Setup(selectedTurret);

            availableTurrets.RemoveAt(randomIndex);
        }

    }


}
