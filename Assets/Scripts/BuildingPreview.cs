using UnityEngine;
using UnityEngine.InputSystem;

public class BuildingPreview : MonoBehaviour
{
    [SerializeField] GridManager gridManager;
    [SerializeField] MeshRenderer meshRenderer;
    [SerializeField] Material validMaterial;
    [SerializeField] Material invalidMaterial;
    public bool CanPlace => _canPlace;
    bool _canPlace;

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

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector2Int gridPosition = gridManager.WorldToGrid(hit.point);
            Vector3 snappedPosition = gridManager.GridToWorld(gridPosition);

            if (gridManager.IsInsideGrid(gridPosition))
            {
                transform.position = snappedPosition;
                _canPlace = !gridManager.IsCellOccupied(gridPosition);
            }
        }
    }
}
