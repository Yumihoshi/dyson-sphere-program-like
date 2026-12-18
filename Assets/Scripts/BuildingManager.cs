using UnityEngine;
using UnityEngine.InputSystem;

public class BuildingManager : MonoBehaviour
{
    [SerializeField] GridManager gridManager;
    [SerializeField] BuildingData curBuilding;
    [SerializeField] BuildingPreview preview;

    void Update()
    {
        PlaceBuilding();
    }
    
    private void PlaceBuilding()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && preview.CanPlace)
        {
            Vector3 placementPosition = preview.transform.position;
            GameObject placedObject = Instantiate(curBuilding.prefab, placementPosition, Quaternion.identity);
            Vector2Int gridPosition = gridManager.WorldToGrid(placementPosition);
            gridManager.OccupyCell(gridPosition, placedObject);
        }
    }
}
