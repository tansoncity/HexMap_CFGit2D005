using UnityEngine;

public class HexTile : MonoBehaviour
{
    [SerializeField] private int _row;
    [SerializeField] private int _col;

    [SerializeField] HexBlock _block;

    public HexBlock Block
    {
        get => _block;
        set => _block = value;
    }

    private bool _isSelected;
    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            _isSelected = value;
            if (_blockRenderer)
            {
                if (_isSelected)
                {
                    _blockRenderer.material.color = Color.maroon;
                }
                else
                {
                    ResetColor();
                }
            }            
        }
    }

    private Renderer _blockRenderer;

    private Material _sharedMaterial;

    public void SetCoordinate(int row, int col)
    {
        _row = row;
        _col = col;
    }

    private void OnEnable() 
    {
        print("Tile enable");
        _blockRenderer = _block.GetComponent<Renderer>();
        if (_blockRenderer == null) return;
        _sharedMaterial = _blockRenderer.sharedMaterial;
    }

    public void HighLight()
    {
        if (_blockRenderer)
        {
          _blockRenderer.material.color = Color.green;
        }
    }

    public void ResetColor() 
    { 
        if (_blockRenderer)
        {
            _blockRenderer.sharedMaterial = _sharedMaterial;
        }
    }
}
