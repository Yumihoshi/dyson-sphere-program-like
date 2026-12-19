using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

public class BuildingPreview : MonoBehaviour
{
    [SerializeField] GridManager gridManager;
    [SerializeField] BuildingData curBuilding;

    [SerializeField] MeshRenderer meshRenderer;
    [SerializeField] Material validMaterial;
    [SerializeField] Material invalidMaterial;

    [SerializeField] LayerMask groundMask;

    public bool CanPlace => _canPlace;
    public Vector2Int CurrentGridPosition => _curGridPosition;
    public Vector2Int CurrentSizeDate => CurrentSize;
    InputSystem_Actions _inputActions;
    bool _canPlace;
    Vector2Int _curGridPosition;
    int _rotation;
    Vector2Int CurrentSize => _rotation % 180 == 0 ? curBuilding.size : new Vector2Int(curBuilding.size.y, curBuilding.size.x);

    void Awake()
    {
        _inputActions = new InputSystem_Actions();
    }

    void Update()
    {
        FollowMouse();
        UpdateVisual();
    }

    void OnEnable()
    {
        _inputActions.Player.Enable();
        _inputActions.Player.RotateBuilding.performed += ctx => RotatePreview(ctx);
    }

    void OnDisable()
    {
        _inputActions.Player.Disable();
        _inputActions.Player.RotateBuilding.performed -= ctx => RotatePreview(ctx);
    }

    void OnDestroy()
    {
        _inputActions.Dispose();
    }

    void RotatePreview(CallbackContext context)
    {
        if (!context.performed) return;
        _rotation += 90;
        transform.rotation = Quaternion.Euler(0, _rotation, 0);
    }

    void UpdateVisual()
    {
        meshRenderer.material = _canPlace ? validMaterial : invalidMaterial;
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
