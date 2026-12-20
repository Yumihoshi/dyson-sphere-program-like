using UnityEngine;

public class PlacedBuilding : MonoBehaviour
{
    public Vector2Int Origin;
    public Vector2Int Size;
    [SerializeField] Material _defaultMaterial;
    [SerializeField] Material _highlightMaterial;
    Renderer[] _renderers;

    void Start()
    {
        _renderers = GetComponentsInChildren<Renderer>();
    }

    public void SetHighlight(bool value)
    {
        Material targetMaterial = value ? _highlightMaterial : _defaultMaterial;
        foreach (Renderer renderer in _renderers)
        {
            renderer.material = targetMaterial;
        }
    }
}
