using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class GridManager : MonoBehaviour
{
    [SerializeField] int width = 20;
    [SerializeField] int height = 20;
    [SerializeField] float cellSize = 2f;

    Dictionary<Vector2Int, GameObject> occupiedCells = new();

    Vector3 _originPosition;

    void Start()
    {
        _originPosition = transform.position;
    }

    void OnDrawGizmos()
    {
        DrawGrid();
    }

    public bool IsInsideGrid(Vector2Int gridPosition)
    {
        return gridPosition.x >= 0 && gridPosition.x < width && gridPosition.y >= 0 && gridPosition.y < height;
    }

    public bool IsCellOccupied(Vector2Int gridPosition)
    {
        return occupiedCells.ContainsKey(gridPosition);
    }

    public void OccupyCell(Vector2Int gridPosition, GameObject building)
    {
        occupiedCells[gridPosition] = building;
    }

    void DrawGrid()
    {
        Gizmos.color = Color.white;

        for (int x = 0; x <= width; x++)
        {
            Vector3 startPos = _originPosition + new Vector3(x * cellSize, 0, 0);
            Vector3 endPos = _originPosition + new Vector3(x * cellSize, 0, height * cellSize);
            Gizmos.DrawLine(startPos, endPos);
        }

        for (int z = 0; z <= height; z++)
        {
            Vector3 startPos = _originPosition + new Vector3(0, 0, z * cellSize);
            Vector3 endPos = _originPosition + new Vector3(width * cellSize, 0, z * cellSize);
            Gizmos.DrawLine(startPos, endPos);
        }
    }

    public Vector2Int WorldToGrid(Vector3 worldPosition)
    {
        Vector3 localPosition = worldPosition - _originPosition;
        int x = Mathf.FloorToInt(localPosition.x / cellSize);
        int z = Mathf.FloorToInt(localPosition.z / cellSize);
        return new Vector2Int(x, z);
    }

    public Vector3 GridToWorld(Vector2Int gridPosition)
    {
        float x = gridPosition.x * cellSize + cellSize / 2f;
        float z = gridPosition.y * cellSize + cellSize / 2f;
        return _originPosition + new Vector3(x, 0, z);
    }
}
