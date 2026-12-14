using System;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class HexMapGenerator : MonoBehaviour
{
    [SerializeField] private GameObject _hexTilePrefab;
    [SerializeField] private Vector2 _tileSize;
    [SerializeField] private int _numberOfRows;
    [SerializeField] private int _numberOfCols;
    [SerializeField] private Transform _mapContainter;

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

        Undo.RegisterFullObjectHierarchyUndo(_mapContainter, "Generate hex map");
        for (int i = 0; i < _numberOfRows; i++)
        {
            var xOffset = (i % 2) * xSpace * 0.5f;
            for (int j = 0; j < _numberOfCols; j++)
            {
                var newTile = PrefabUtility.InstantiatePrefab(_hexTilePrefab, _mapContainter) as GameObject;
                newTile.transform.localPosition = new Vector3(xOffset + j * xSpace, 0, i * ySpace);
            }
        }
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
