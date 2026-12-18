using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class GridManager : MonoBehaviour
{
    [SerializeField] int width = 20;
    [SerializeField] int height = 20;
    [SerializeField] float cellSize = 2f;

    Dictionary<Vector2Int, GameObject> occupiedCells = new();

    Vector3 _originPosition => transform.position;

    void OnDrawGizmos()
    {
        DrawGrid();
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

    public Vector2Int ClampToGrid(Vector2Int position, Vector2Int size)
    {
        int x = Mathf.Clamp(position.x, 0, width - size.x);
        int y = Mathf.Clamp(position.y, 0, height - size.y);
        return new Vector2Int(x, y);
    }

    public Vector3 GridToWorld(Vector2Int gridPosition, Vector2Int size)
    {
        Vector3 worldPosition = _originPosition;
        worldPosition.x += gridPosition.x * cellSize + (size.x * cellSize) / 2f;
        worldPosition.z += gridPosition.y * cellSize + (size.y * cellSize) / 2f;
        return worldPosition;
    }

    public bool CanPlaceBuilding(Vector2Int origin, Vector2Int size)
    {
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                Vector2Int position = origin + new Vector2Int(x, y);

                if (occupiedCells.ContainsKey(position)) return false;
            }
        }

        return true;
    }

    public void OccupyArea(Vector2Int origin, Vector2Int size, GameObject building)
    {
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                Vector2Int position = origin + new Vector2Int(x, y);
                occupiedCells.Add(position, building);
            }
        }
    }
}
