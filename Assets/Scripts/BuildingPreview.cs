using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

public class BuildingPreview : MonoBehaviour
{
    [SerializeField] GridManager _gridManager;
    BuildingData _curBuilding;

    Renderer[] _curRenderers;
    [SerializeField] Material _validMaterial;
    [SerializeField] Material _invalidMaterial;

    [SerializeField] LayerMask _groundMask;
    [SerializeField] Transform _topOutline;
    [SerializeField] Transform _backOutline;
    [SerializeField] Transform _leftOutline;
    [SerializeField] Transform _rightOutline;
    [SerializeField] Transform _visualHolder;
    [SerializeField] Transform _outlineParts;

    public bool CanPlace => _canPlace;
    public Vector2Int CurrentGridPosition => _curGridPosition;
    public Vector2Int CurrentSizeData => _curSize;
    InputSystem_Actions _inputActions;
    bool _canPlace;
    Vector2Int _curGridPosition;
    int _rotation;
    Vector2Int _curSize => _rotation % 180 == 0 ? _curBuilding.Size : new Vector2Int(_curBuilding.Size.y, _curBuilding.Size.x);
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

        _curVisual = Instantiate(building.PreviewPrefab, _visualHolder);
        _curRenderers = _curVisual.GetComponentsInChildren<Renderer>();
        _curVisual.transform.localPosition = Vector3.zero;
        _curVisual.transform.localRotation = Quaternion.identity;
    }

    void UpdateOutline()
    {
        float width = _curSize.x * 2;
        float height = _curSize.y * 2;
        float thickness = 0.1f;

        _topOutline.localScale = new Vector3(width, thickness, thickness);
        _backOutline.localScale = new Vector3(width, thickness, thickness);

        _leftOutline.localScale = new Vector3(thickness, thickness, height);
        _rightOutline.localScale = new Vector3(thickness, thickness, height);

        _topOutline.localPosition = new Vector3(0, 0.02f, height / 2);
        _backOutline.localPosition = new Vector3(0, 0.02f, -height / 2);

        _leftOutline.localPosition = new Vector3(-width / 2, 0.02f, 0);
        _rightOutline.localPosition = new Vector3(width / 2, 0.02f, 0);

        _outlineParts.localRotation = transform.rotation;
    }

    void RotatePreview(CallbackContext context)
    {
        _rotation += 90;
        transform.rotation = Quaternion.Euler(0, _rotation, 0);
        _curGridPosition = _gridManager.ClampToGrid(_curGridPosition, _curSize);
        transform.position = _gridManager.GridToWorld(_curGridPosition, _curSize);
    }

    void UpdateVisual()
    {
        if (_curRenderers == null) return;
        Material targetMaterial = _canPlace ? _validMaterial : _invalidMaterial;
        foreach (Renderer renderer in _curRenderers)
        {
            renderer.material = targetMaterial;
        }
    }

    void FollowMouse()
    {
        Vector3 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, _groundMask))
        {
            _curGridPosition = _gridManager.WorldToGrid(hit.point);
            _curGridPosition = _gridManager.ClampToGrid(_curGridPosition, _curSize);
            Vector3 snappedPosition = _gridManager.GridToWorld(_curGridPosition, _curSize);

            transform.position = snappedPosition;
            _canPlace = _gridManager.CanPlaceBuilding(_curGridPosition, _curSize);
        }
    }
}
