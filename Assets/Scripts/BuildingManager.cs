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
            GameObject placedObject = Instantiate(curBuilding.prefab, preview.transform.position, preview.transform.rotation);
            gridManager.OccupyArea(preview.CurrentGridPosition, preview.CurrentSizeDate, placedObject);
        }
    }
}
