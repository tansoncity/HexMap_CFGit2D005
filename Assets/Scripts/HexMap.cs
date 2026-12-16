using UnityEngine;

public class HexMap : MonoBehaviour
{
    [SerializeField] private int _numberOfRows;
    [SerializeField] private int _numberOfCols;

    [SerializeField] private HexTile[] _tiles;

    public void SetSize(int rows, int cols)
    {
        _numberOfRows = rows;
        _numberOfCols = cols;
    }

    public void SetTiles(HexTile[] tiles) => _tiles = tiles;
}
