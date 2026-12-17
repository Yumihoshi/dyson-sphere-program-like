using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] int width = 20;
    [SerializeField] int height = 20;
    [SerializeField] float cellSize = 2f;

    void OnDrawGizmos()
    {
        DrawGrid();
    }

    void DrawGrid()
    {
        Gizmos.color = Color.white;

        for (int x = 0; x <= width; x++)
        {
            Vector3 startPos = new(x * cellSize, 0, 0);
            Vector3 endPos = new(x * cellSize, 0, height * cellSize);
            Gizmos.DrawLine(startPos, endPos);
        }

        for (int z = 0; z <= height; z++)
        {
            Vector3 startPos = new(0, 0, z * cellSize);
            Vector3 endPos = new(width * cellSize, 0, z * cellSize);
            Gizmos.DrawLine(startPos, endPos);
        }
    }

    public Vector2Int WorldToGrid(Vector3 worldPosition)
    {
        int x = Mathf.FloorToInt(worldPosition.x / cellSize);
        int z = Mathf.FloorToInt(worldPosition.z / cellSize);
        return new Vector2Int(x, z);
    }
    
    public Vector3 GridToWorld(Vector2Int gridPosition)
    {
        float x = gridPosition.x * cellSize + cellSize;
        float z = gridPosition.y * cellSize + cellSize;
        return new Vector3(x, 0, z);
    }
}
