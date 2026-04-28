using UnityEngine;

[CreateAssetMenu(fileName = "BridgePieceData", menuName = "BridgeProject/Bridge Piece Data")]
public class BridgePieceData : ScriptableObject
{
    [SerializeField] private BridgePieceType _pieceType;
    [SerializeField] private BridgePiece _prefab;
    [SerializeField] private float _length = 1f;

    public BridgePieceType PieceType => _pieceType; //For reference
    public BridgePiece Prefab => _prefab;
    public float Length => _length;
}