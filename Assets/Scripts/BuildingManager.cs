using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

public class BuildingManager : MonoBehaviour
{
    [SerializeField] GridManager gridManager;
    [SerializeField] BuildingData[] buildings;
    [SerializeField] BuildingPreview preview;
    InputSystem_Actions _inputActions;
    bool _buildingMode;
    int _curBuildingIndex;
    BuildingData CurBuilding => buildings[_curBuildingIndex];

    void Awake()
    {
        _inputActions = new InputSystem_Actions();
    }

    void OnEnable()
    {
        _inputActions.Player.Enable();
        _inputActions.Player.ToggleBuildingMode.performed += ToggleBuildMode;
        _inputActions.Player.SelectBuilding.performed += SelectBuilding;
    }

    void Start()
    {
        preview.SetBuilding(CurBuilding);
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
        _inputActions.Player.SelectBuilding.performed -= SelectBuilding;
        _inputActions.Player.Disable();
    }

    void OnDestroy()
    {
        _inputActions.Dispose();
    }

    void SelectBuilding(CallbackContext context)
    {
        if (!_buildingMode) return;
        if (!(int.TryParse(context.control.name, out int n) && n >= 1 && n <= buildings.Length)) return;
        _curBuildingIndex = n - 1;
        preview.SetBuilding(CurBuilding);
    }

    void ToggleBuildMode(CallbackContext context)
    {
        _buildingMode = !_buildingMode;
        preview.gameObject.SetActive(_buildingMode);
    }

    void PlaceBuilding()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && preview.CanPlace)
        {
            GameObject placedObject = Instantiate(CurBuilding.prefab, preview.transform.position, preview.transform.rotation);
            gridManager.OccupyArea(preview.CurrentGridPosition, preview.CurrentSizeData, placedObject);
        }
    }
}
