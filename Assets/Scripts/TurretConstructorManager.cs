using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TurretConstructorManager : MonoBehaviour
{
    public static TurretConstructorManager Instance { get; private set; }

    [Header("Grid Settings")]
    public Tilemap buildGrid;
    public Tile highlightTile;

    private GameObject currentTurret;       
    private TurretController turretController;
    private Vector3Int lastCellPos;

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;
        // Desable the grid at start
        if (buildGrid != null)
            buildGrid.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (currentTurret != null)
            HandlePlacement();
    }

    public void SelectedTurret(Turret turretSO)
    {
        

        if (turretSO.TurretPrefab == null)
        {
            Debug.LogError($"TurretConstructorManager: {turretSO.TurretName} Without prefab!");
            return;
        }

        //Show the grid
        if (buildGrid != null)
            buildGrid.gameObject.SetActive(true);


        // Instantiate the turret prefab
        currentTurret = Instantiate(turretSO.TurretPrefab, Vector3.zero, Quaternion.identity);

        // Disable the turret controller to prevent it from working while placing
        turretController = currentTurret.GetComponent<TurretController>();
        if (turretController != null)
            turretController.enabled = false;

        lastCellPos = new Vector3Int(-999, -999, 0); // force update on first frame
    }

    private void HandlePlacement()
    {
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0;

        Vector3Int cellPos = buildGrid.WorldToCell(mouseWorld);

        if (cellPos != lastCellPos)
        {
            buildGrid.SetTile(lastCellPos, null);
            buildGrid.SetTile(cellPos, highlightTile);
            lastCellPos = cellPos;
        }

        // Turret Snapping
        Vector3 cellCenter = buildGrid.GetCellCenterWorld(cellPos);
        currentTurret.transform.position = new Vector3(cellCenter.x, cellCenter.y, 0);

        if (Input.GetMouseButtonDown(0))
        {
            buildGrid.SetTile(cellPos, null);
            if (turretController != null)
                turretController.enabled = true;
            currentTurret = null;
            // Hide the grid after placing the turret
            if (buildGrid != null)
                buildGrid.gameObject.SetActive(false);
        }

        
    }

}
