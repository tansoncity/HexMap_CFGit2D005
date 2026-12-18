using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteInEditMode]
public class HexMapPainter : MonoBehaviour
{
    [SerializeField] private Transform _mapContainer;
    [SerializeField] private HexBlock[] _blockPrefabs;
    [SerializeField] private int _selectedBlock;

#if UNITY_EDITOR    
    private void OnEnable() 
    {
        SceneView.duringSceneGui += OnSceneGUI;
    }

    private void OnDisable() => SceneView.duringSceneGui -= OnSceneGUI;

    private void OnSceneGUI(SceneView sceneView)
    {
        Event e = Event.current;
        if (e.type == EventType.MouseMove)
        {
            HighlightOnMouseMove(e.mousePosition);
        }
        if ((e.type == EventType.MouseDown ||
                e.type == EventType.MouseDrag)
            & e.button == 0)
        {
            PlaceBlockOnClick(e.mousePosition);
            e.Use();
        }
    }

    [ContextMenu("Hide all cells")]
    private void HideAllCells()
    {
        foreach (Transform child in _mapContainer)
        {
            child.GetComponent<MeshRenderer>().enabled = false;
        }
    }

    private void HighlightOnMouseMove(Vector3 mousePosition)
    {
        HideAllCells();
        var ray = HandleUtility.GUIPointToWorldRay(mousePosition);
        if (Physics.Raycast(ray, out var raycastHit))
        {
            raycastHit.collider.GetComponent<MeshRenderer>().enabled = true;
        }
    }

    private void PlaceBlockOnClick(Vector3 mousePosition)
    {
        var ray = HandleUtility.GUIPointToWorldRay(mousePosition);
        if (Physics.Raycast(ray, out var raycastHit)
            && raycastHit.collider.TryGetComponent<HexTile>(out var tile))
        {
            var blockPrefab = _blockPrefabs[_selectedBlock];
            if (tile.Block != null && tile.Block.BlockType == blockPrefab.BlockType) return;

            Undo.RecordObject(tile, "Place a block");
            if (tile.Block)
            {
                DestroyImmediate(tile.Block.gameObject);
            }

            tile.Block = PrefabUtility.InstantiatePrefab(blockPrefab, tile.transform) 
                as HexBlock;
            EditorUtility.SetDirty(tile);
        }
    }
#endif    
}
