using UnityEngine;

[CreateAssetMenu(fileName = "BridgePieceDataLibrary", menuName = "BridgeProject/Bridge Piece Data Library")]
public class BridgePieceDataLibrary : ScriptableObject
{
    [Header("Required Pieces")]
    [SerializeField] private BridgePieceData _startPiece;
    [SerializeField] private BridgePieceData _endPiece;

    [Header("Middle Pieces")]
    [SerializeField] private BridgePieceData[] _middlePieces;

    [Header("Filler Pieces")]
    [SerializeField] private BridgePieceData[] _fillerPieces;

    public BridgePieceData StartPiece => _startPiece;
    public BridgePieceData EndPiece => _endPiece;

    public BridgePieceData GetMiddlePiece(int index)
    {
        return _middlePieces.Length == 0 ? null : _middlePieces[index % _middlePieces.Length];
    }

    public BridgePieceData GetFillerPiece(int index)
    {
        return _fillerPieces.Length == 0 ? null : _fillerPieces[index % _fillerPieces.Length];
    }
}