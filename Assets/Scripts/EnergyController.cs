using UnityEngine;

public class EnergyController : MonoBehaviour
{

    [Header("EnergyController")]

    [SerializeField] private int _Energy;
    [SerializeField] private int _MaxEnergy;

    // Only External Readers
    public int energy => _Energy;
    public int maxEnergy => _MaxEnergy;

    // Criar lista com todos os geradores de energia
    //Criar lista com todas as torres

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //Funcão que recebe dados de energia seja de geradores ou torres (DELEGATE)
}
