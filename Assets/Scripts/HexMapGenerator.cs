using System;
using UnityEngine;
using Unity.VisualScripting;
using System.Collections.Generic;


#if UNITY_EDITOR
using UnityEditor;
#endif

public class HexMapGenerator : MonoBehaviour
{
    [SerializeField] private HexTile _hexTilePrefab;
    [SerializeField] private Vector2 _tileSize;
    [SerializeField] private int _numberOfRows;
    [SerializeField] private int _numberOfCols;
    [SerializeField] private Transform _mapContainter;
    [SerializeField] private HexMap _map;
    [SerializeField] private GameObject _defaultBlock;

#if UNITY_EDITOR
    [ContextMenu("Generate map")]
    private void GenerateMap()
    {
        var meshFilter = _hexTilePrefab.GetComponent<MeshFilter>();
        var bounds = meshFilter.sharedMesh.bounds;
        _tileSize.x = bounds.size.x;
        _tileSize.y = bounds.size.z;
        var xSpace =  _tileSize.x * 1.5f;
        var ySpace = _tileSize.y * 0.5f;
        _map.SetSize(_numberOfRows, _numberOfCols);

        var tileList = new List<HexTile>();
        Undo.RegisterFullObjectHierarchyUndo(_mapContainter, "Generate hex map");
        for (int i = 0; i < _numberOfRows; i++)
        {
            var xOffset = (i % 2) * xSpace * 0.5f;
            for (int j = 0; j < _numberOfCols; j++)
            {
                var newTile = PrefabUtility.InstantiatePrefab(_hexTilePrefab, _mapContainter) as HexTile;
                newTile.transform.localPosition = new Vector3(xOffset + j * xSpace, 0, i * ySpace);
                newTile.SetCoordinate(i, j);
                if (_defaultBlock != null)
                {
                    var newBlock = PrefabUtility.InstantiatePrefab(
                        _defaultBlock, newTile.transform) as GameObject;
                    newTile.Block = newBlock;
                }
                tileList.Add(newTile);            
            }
        }
        _map.SetTiles(tileList.ToArray());
    }

    [ContextMenu("Clear map")]
    private void ClearMap()
    {
        Undo.RegisterFullObjectHierarchyUndo(_mapContainter, "Clear hex map");
        while (_mapContainter.childCount > 0)
        {
            DestroyImmediate(_mapContainter.GetChild(0).gameObject);
        }
    }
#endif
}
