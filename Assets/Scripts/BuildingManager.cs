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
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector3 placementPosition = preview.transform.position;
            Instantiate(curBuilding.prefab, placementPosition, Quaternion.identity);
        }
    }
}
