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
            GameObject placedObject = Instantiate(curBuilding.prefab, preview.transform.position, Quaternion.identity);
            gridManager.OccupyArea(preview.CurrentGridPosition, curBuilding.size, placedObject);
        }
    }
}
