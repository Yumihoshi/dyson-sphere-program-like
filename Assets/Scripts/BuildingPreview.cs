using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

public class BuildingPreview : MonoBehaviour
{
    [SerializeField] GridManager gridManager;
    BuildingData _curBuilding;

    Renderer[] _curRenderers;
    [SerializeField] Material validMaterial;
    [SerializeField] Material invalidMaterial;

    [SerializeField] LayerMask groundMask;
    [SerializeField] Transform topOutline;
    [SerializeField] Transform backOutline;
    [SerializeField] Transform leftOutline;
    [SerializeField] Transform rightOutline;
    [SerializeField] Transform visualHolder;
    [SerializeField] Transform outlineParts;

    public bool CanPlace => _canPlace;
    public Vector2Int CurrentGridPosition => _curGridPosition;
    public Vector2Int CurrentSizeData => CurrentSize;
    InputSystem_Actions _inputActions;
    bool _canPlace;
    Vector2Int _curGridPosition;
    int _rotation;
    Vector2Int CurrentSize => _rotation % 180 == 0 ? _curBuilding.size : new Vector2Int(_curBuilding.size.y, _curBuilding.size.x);
    GameObject _curVisual;

    void Awake()
    {
        _inputActions = new InputSystem_Actions();
    }

    void Update()
    {
        FollowMouse();
        UpdateVisual();
        UpdateOutline();
    }

    void OnEnable()
    {
        _inputActions.Player.Enable();
        _inputActions.Player.RotateBuilding.performed += RotatePreview;
    }

    void OnDisable()
    {
        _inputActions.Player.Disable();
        _inputActions.Player.RotateBuilding.performed -= RotatePreview;
    }

    void OnDestroy()
    {
        _inputActions.Dispose();
    }

    public void SetBuilding(BuildingData building)
    {
        _curBuilding = building;

        if (_curVisual != null)
        {
            Destroy(_curVisual);
        }

        _curVisual = Instantiate(building.previewPrefab, visualHolder);
        _curRenderers = _curVisual.GetComponentsInChildren<Renderer>();
        _curVisual.transform.localPosition = Vector3.zero;
        _curVisual.transform.localRotation = Quaternion.identity;
    }

    void UpdateOutline()
    {
        float width = CurrentSize.x * 2;
        float height = CurrentSize.y * 2;
        float thickness = 0.1f;

        topOutline.localScale = new Vector3(width, thickness, thickness);
        backOutline.localScale = new Vector3(width, thickness, thickness);

        leftOutline.localScale = new Vector3(thickness, thickness, height);
        rightOutline.localScale = new Vector3(thickness, thickness, height);

        topOutline.localPosition = new Vector3(0, 0.02f, height / 2);
        backOutline.localPosition = new Vector3(0, 0.02f, -height / 2);

        leftOutline.localPosition = new Vector3(-width / 2, 0.02f, 0);
        rightOutline.localPosition = new Vector3(width / 2, 0.02f, 0);

        outlineParts.localRotation = transform.rotation;
    }

    void RotatePreview(CallbackContext context)
    {
        _rotation += 90;
        transform.rotation = Quaternion.Euler(0, _rotation, 0);
        _curGridPosition = gridManager.ClampToGrid(_curGridPosition, CurrentSize);
        transform.position = gridManager.GridToWorld(_curGridPosition, CurrentSize);
    }

    void UpdateVisual()
    {
        if (_curRenderers == null) return;
        Material targetMaterial = _canPlace ? validMaterial : invalidMaterial;
        foreach (Renderer renderer in _curRenderers)
        {
            renderer.material = targetMaterial;
        }
    }

    void FollowMouse()
    {
        Vector3 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundMask))
        {
            _curGridPosition = gridManager.WorldToGrid(hit.point);
            _curGridPosition = gridManager.ClampToGrid(_curGridPosition, CurrentSize);
            Vector3 snappedPosition = gridManager.GridToWorld(_curGridPosition, CurrentSize);

            transform.position = snappedPosition;
            _canPlace = gridManager.CanPlaceBuilding(_curGridPosition, CurrentSize);
        }
    }
}
