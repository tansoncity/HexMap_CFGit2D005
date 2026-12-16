using UnityEngine;
using System;
using Unity.VisualScripting;



#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteInEditMode]
public class HexMapPainter : MonoBehaviour
{
    [SerializeField] private Transform _mapContainer;
    [SerializeField] private Transform[] _blockPrefabs;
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
        if (Physics.Raycast(ray, out var raycastHit))
        {
            var tile = raycastHit.collider.transform;
            while (tile.childCount > 0)
            {
                DestroyImmediate(tile.GetChild(0).gameObject);
            }
            PrefabUtility.InstantiatePrefab(_blockPrefabs[_selectedBlock], tile);
        }
    }
#endif    
}
