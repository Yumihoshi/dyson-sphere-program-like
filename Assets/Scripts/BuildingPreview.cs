using UnityEngine;
using UnityEngine.InputSystem;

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
    bool _canPlace;
    Vector2Int _curGridPosition;

    void Update()
    {
        FollowMouse();
        UpdateVisual();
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
            _curGridPosition = gridManager.ClampToGrid(_curGridPosition, curBuilding.size);
            Vector3 snappedPosition = gridManager.GridToWorld(_curGridPosition, curBuilding.size);

            transform.position = snappedPosition;
            _canPlace = gridManager.CanPlaceBuilding(_curGridPosition, curBuilding.size);
        }
    }
}
