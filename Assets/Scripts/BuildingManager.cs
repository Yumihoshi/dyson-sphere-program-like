using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

public class BuildingManager : MonoBehaviour
{
    [SerializeField] GridManager gridManager;
    [SerializeField] BuildingData curBuilding;
    [SerializeField] BuildingPreview preview;
    bool _buildingMode;
    InputSystem_Actions _inputActions;

    void Awake()
    {
        _inputActions = new InputSystem_Actions();
    }

    void OnEnable()
    {
        _inputActions.Player.Enable();
        _inputActions.Player.ToggleBuildingMode.performed += ToggleBuildMode;
    }

    void Start()
    {
        preview.gameObject.SetActive(false);
    }

    void Update()
    {
        if (_buildingMode)
        {
            PlaceBuilding();
        }
    }

    void OnDisable()
    {
        _inputActions.Player.ToggleBuildingMode.performed -= ToggleBuildMode;
        _inputActions.Player.Disable();
    }

    void OnDestroy()
    {
        _inputActions.Dispose();
    }

    private void ToggleBuildMode(CallbackContext context)
    {
        if (!context.performed) return;
        _buildingMode = !_buildingMode;
        preview.gameObject.SetActive(_buildingMode);
    }
    
    private void PlaceBuilding()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && preview.CanPlace)
        {
            GameObject placedObject = Instantiate(curBuilding.prefab, preview.transform.position, preview.transform.rotation);
            gridManager.OccupyArea(preview.CurrentGridPosition, preview.CurrentSizeDate, placedObject);
        }
    }
}
