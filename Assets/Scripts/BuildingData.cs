using UnityEngine;

[CreateAssetMenu(fileName = "BuildingData", menuName = "Scriptable Objects/BuildingData")]
public class BuildingData : ScriptableObject
{
    public string BuildingName;
    public GameObject Prefab;
    public Vector2Int Size = Vector2Int.one;
    public GameObject PreviewPrefab;
}
