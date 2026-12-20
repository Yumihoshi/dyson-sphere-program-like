using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] int _width = 20;
    [SerializeField] int _height = 20;
    [SerializeField] float _cellSize = 2f;
    [SerializeField] Transform _gridVisual;

    Dictionary<Vector2Int, GameObject> _occupiedCells = new();

    Vector3 _originPosition => transform.position;

    void Start()
    {
        SetupGridVisual();
    }

    void SetupGridVisual()
    {
        float worldWidth = _width * _cellSize;
        float worldHeight = _height * _cellSize;

        _gridVisual.localScale = new Vector3(worldWidth / 10, 1, worldHeight / 10);
        _gridVisual.position = _originPosition + new Vector3(worldWidth / 2, 0.1f, worldHeight / 2);

        Renderer renderer = _gridVisual.GetComponent<Renderer>();
        renderer.material.mainTextureScale = new Vector2(_width, _height);
    }

    public Vector2Int WorldToGrid(Vector3 worldPosition)
    {
        Vector3 localPosition = worldPosition - _originPosition;
        int x = Mathf.FloorToInt(localPosition.x / _cellSize);
        int z = Mathf.FloorToInt(localPosition.z / _cellSize);
        return new Vector2Int(x, z);
    }

    public Vector2Int ClampToGrid(Vector2Int position, Vector2Int size)
    {
        int x = Mathf.Clamp(position.x, 0, _width - size.x);
        int y = Mathf.Clamp(position.y, 0, _height - size.y);
        return new Vector2Int(x, y);
    }

    public Vector3 GridToWorld(Vector2Int gridPosition, Vector2Int size)
    {
        Vector3 worldPosition = _originPosition;
        worldPosition.x += gridPosition.x * _cellSize + (size.x * _cellSize) / 2f;
        worldPosition.z += gridPosition.y * _cellSize + (size.y * _cellSize) / 2f;
        return worldPosition;
    }

    public bool CanPlaceBuilding(Vector2Int origin, Vector2Int size)
    {
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                Vector2Int position = origin + new Vector2Int(x, y);

                if (_occupiedCells.ContainsKey(position)) return false;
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
                _occupiedCells.Add(position, building);
            }
        }
    }

    public void ClearArea(Vector2Int origin, Vector2Int size)
    {
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                Vector2Int position = origin + new Vector2Int(x, y);
                _occupiedCells.Remove(position);
            }
        }
    }
}
