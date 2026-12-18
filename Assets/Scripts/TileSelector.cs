using UnityEngine;
using UnityEngine.InputSystem;

public class TileSelector : MonoBehaviour
{
    [SerializeField] private LayerMask _hitMask;
    [SerializeField] private Camera _mainCamera;

    private HexTile _hoveredTile;
    private HexTile _selectedTile;

    private void Update()
    {
        var pointer = Pointer.current;
        var hitTile = GetHexTile(pointer.position.value);
        if (!hitTile) return;

        if (pointer.press.wasPressedThisFrame)
        {
            OnPress(hitTile);
        }
        else
        {
            OnHover(hitTile);
        }
    }

    private HexTile GetHexTile(Vector2 pointerPos)
    {
        var ray = _mainCamera.ScreenPointToRay(pointerPos);
        if (Physics.Raycast(ray, out var raycastHit, 100, _hitMask)
          && raycastHit.collider.TryGetComponent<HexTile>(out var tile))
        {
            return tile;
        }
        return null;
    }

    private void OnPress(HexTile tile)
    {
        if (_selectedTile)
        {
            _selectedTile.IsSelected = false;
        }
        _selectedTile = tile;
        tile.IsSelected = true;
    }

    private void OnHover(HexTile tile)
    {
        if (tile.IsSelected) return;

        if (_hoveredTile && !_hoveredTile.IsSelected)
        {
            _hoveredTile.ResetColor();
        }
        _hoveredTile = tile;
        tile.HighLight();  
    }
}
