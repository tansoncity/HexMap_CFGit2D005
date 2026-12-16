using UnityEngine;
using UnityEngine.InputSystem;

public class TileSelector : MonoBehaviour
{
    [SerializeField] private Camera _mainCamera;

    private HexTile _hoveredTile;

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
        if (Physics.Raycast(ray, out var raycastHit)
          && raycastHit.collider.TryGetComponent<HexTile>(out var tile))
        {
            return tile;
        }
        return null;
    }

    private void OnPress(HexTile tile)
    {
        
    }

    private void OnHover(HexTile tile)
    {
        if (_hoveredTile)
        {
            _hoveredTile.ResetColor();
        }
        _hoveredTile = tile;
        tile.HighLight();  
    }
}
