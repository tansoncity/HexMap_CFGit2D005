using UnityEngine;

public enum BlockType
{
    EmptyBlock = 0,
    SeaBlock = 1,
    DirtBlock = 2
}

public class HexBlock: MonoBehaviour
{
    [SerializeField] private BlockType _blockType;

    public BlockType BlockType => _blockType;
}