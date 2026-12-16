using System;
using UnityEngine;
using UnityEngine.InputSystem.XR.Haptics;

public class HexTile : MonoBehaviour
{
    [SerializeField] private int _row;
    [SerializeField] private int _col;

    [SerializeField] GameObject _block;

    public GameObject Block
    {
        get => _block;
        set => _block = value;
    }

    private Renderer _blockRenderer;

    private Material _sharedMaterial;

    public void SetCoordinate(int row, int col)
    {
        _row = row;
        _col = col;
    }

    private void Start() 
    {
        _blockRenderer = _block.GetComponent<Renderer>();
        _sharedMaterial = _blockRenderer.sharedMaterial;
    }

    public void HighLight() => _blockRenderer.material.color = Color.green;

    public void ResetColor() => _blockRenderer.sharedMaterial = _sharedMaterial;
}
