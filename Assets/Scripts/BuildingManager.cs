using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

public class BuildingManager : MonoBehaviour
{
    [SerializeField] GridManager _gridManager;
    [SerializeField] BuildingData[] _buildings;
    [SerializeField] BuildingPreview _preview;
    InputSystem_Actions _inputActions;
    bool _buildingMode;
    bool _removeMode;
    int _curBuildingIndex;
    BuildingData _curBuilding => _buildings[_curBuildingIndex];
    PlacedBuilding _curHighlightBuilding;

    void Awake()
    {
        _inputActions = new InputSystem_Actions();
    }

    void OnEnable()
    {
        _inputActions.Player.Enable();
        _inputActions.Player.ToggleBuildingMode.performed += ToggleBuildMode;
        _inputActions.Player.SelectBuilding.performed += SelectBuilding;
        _inputActions.Player.ToggleRemoveMode.performed += ToggleRemoveMode;
    }

    void Start()
    {
        _preview.SetBuilding(_curBuilding);
        _preview.gameObject.SetActive(false);
    }

    void Update()
    {
        if (_buildingMode)
        {
            PlaceBuilding();
        }
        else if (_removeMode)
        {
            RemoveBuilding();
        }
    }

    void OnDisable()
    {
        _inputActions.Player.ToggleBuildingMode.performed -= ToggleBuildMode;
        _inputActions.Player.SelectBuilding.performed -= SelectBuilding;
        _inputActions.Player.ToggleRemoveMode.performed -= ToggleRemoveMode;
        _inputActions.Player.Disable();
    }

    void OnDestroy()
    {
        _inputActions.Dispose();
    }

    void RemoveBuilding()
    {
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            PlacedBuilding placedBuilding = hit.collider.GetComponentInParent<PlacedBuilding>();
            UpdateRemoveHighlight(placedBuilding);
            if (placedBuilding == null)
            {
                return;
            }

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                _gridManager.ClearArea(placedBuilding.Origin, placedBuilding.Size);
                Destroy(placedBuilding.gameObject);
            }
        }
        else
        {
            UpdateRemoveHighlight(null);
        }
    }

    void UpdateRemoveHighlight(PlacedBuilding building)
    {
        if (_curHighlightBuilding != null)
        {
            _curHighlightBuilding.SetHighlight(false);
        }

        _curHighlightBuilding = building;

        if (_curHighlightBuilding != null)
        {
            _curHighlightBuilding.SetHighlight(true);
        }
    }

    void SelectBuilding(CallbackContext context)
    {
        if (!_buildingMode) return;
        if (!(int.TryParse(context.control.name, out int n) && n >= 1 && n <= _buildings.Length)) return;
        _curBuildingIndex = n - 1;
        _preview.SetBuilding(_curBuilding);
    }

    void ToggleBuildMode(CallbackContext context)
    {
        _buildingMode = !_buildingMode;
        _preview.gameObject.SetActive(_buildingMode);
        if (_removeMode && _buildingMode)
        {
            _removeMode = false;
            UpdateRemoveHighlight(null);
        }
    }

    void ToggleRemoveMode(CallbackContext context)
    {
        _removeMode = !_removeMode;
        UpdateRemoveHighlight(null);
        if (_buildingMode && _removeMode)
        {
            _buildingMode = false;
            _preview.gameObject.SetActive(false);
        }
    }

    void PlaceBuilding()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && _preview.CanPlace)
        {
            GameObject placedObject = Instantiate(_curBuilding.Prefab, _preview.transform.position, _preview.transform.rotation);
            PlacedBuilding placedBuilding = placedObject.GetComponent<PlacedBuilding>();
            placedBuilding.Origin = _preview.CurrentGridPosition;
            placedBuilding.Size = _preview.CurrentSizeData;
            _gridManager.OccupyArea(_preview.CurrentGridPosition, _preview.CurrentSizeData, placedObject);
        }
    }
}
