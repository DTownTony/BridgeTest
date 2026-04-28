using System.Collections.Generic;
using UnityEngine;

public class BridgeGenerator : MonoBehaviour
{
    [Header("Bridge Setup")]
    [SerializeField] private BridgePieceDataLibrary _pieceLibrary;
    [SerializeField] private Transform _pointA;
    [SerializeField] private Transform _pointB;
    
    [Header("Piece Container")]
    [SerializeField] private Transform _pieceParent;

    private readonly List<BridgePiece> _activePieces = new();
    private readonly Dictionary<BridgePieceData, List<BridgePiece>> _piecePools = new();

    public void GenerateBridge(Vector3 pointA, Vector3 pointB, bool preview = false)
    {
        ClearBridge();

        var startPiece = _pieceLibrary.StartPiece;
        var endPiece = _pieceLibrary.EndPiece;
        var middlePiece = _pieceLibrary.GetMiddlePiece(0);
        var fillerPiece = _pieceLibrary.GetFillerPiece(0);

        var direction = pointB - pointA;
        var totalDistance = direction.magnitude;

        if (totalDistance <= 0.01f)
        {
            return;
        }

        direction.Normalize();

        var rotation = Quaternion.FromToRotation(Vector3.right, direction);
        
        var minBridgeLength = startPiece.Length + endPiece.Length;

        if (preview && totalDistance < minBridgeLength)
        {
            var previewDistance = 0f;
            PlacePiece(endPiece, pointA, direction, rotation, ref previewDistance, true);
            return;
        }
        
        
        var availableDistance = totalDistance - startPiece.Length - endPiece.Length;

        if (availableDistance < 0f)
        {
            Debug.LogWarning("Distance too short for start and end pieces.");
            return;
        }

        var middleCount = Mathf.FloorToInt(availableDistance / middlePiece.Length);
        var remainingDistance = availableDistance - middleCount * middlePiece.Length;
        var fillerCount = Mathf.FloorToInt(remainingDistance / fillerPiece.Length);

        var frontFillerCount = fillerCount / 2;
        var backFillerCount = fillerCount - frontFillerCount;

        var usedDistance = startPiece.Length + endPiece.Length + middleCount * middlePiece.Length
                           + fillerCount * fillerPiece.Length;

        var extraGap = totalDistance - usedDistance;
        var currentDistance = extraGap * 0.5f;

        PlacePiece(endPiece, pointA, direction, rotation, ref currentDistance, preview);

        for (var i = 0; i < frontFillerCount; i++)
        {
            PlacePiece(_pieceLibrary.GetFillerPiece(i), pointA, direction, rotation, ref currentDistance, preview);
        }

        for (var i = 0; i < middleCount; i++)
        {
            PlacePiece(_pieceLibrary.GetMiddlePiece(i), pointA, direction, rotation, ref currentDistance, preview);
        }

        for (var i = 0; i < backFillerCount; i++)
        {
            PlacePiece(_pieceLibrary.GetFillerPiece(i + frontFillerCount), pointA, direction, rotation, ref currentDistance, preview);
        }

        PlacePiece(startPiece, pointA, direction, rotation, ref currentDistance, preview);
    }

    private void PlacePiece(BridgePieceData pieceData, Vector3 pointA, Vector3 direction, Quaternion rotation, ref float currentDistance, bool preview)
    {
        currentDistance += pieceData.Length * 0.5f;

        var position = pointA + direction * currentDistance;
        var piece = GetPieceFromPool(pieceData);

        piece.transform.SetPositionAndRotation(position, rotation);
        piece.gameObject.SetActive(true);

        if (preview)
        {
            piece.ApplyPreviewMaterial();
        }
        else
        {
            piece.ApplyBaseMaterial();
        }

        _activePieces.Add(piece);

        currentDistance += pieceData.Length * 0.5f;
    }

    private BridgePiece GetPieceFromPool(BridgePieceData pieceData)
    {
        if (!_piecePools.TryGetValue(pieceData, out var pool))
        {
            pool = new List<BridgePiece>();
            _piecePools.Add(pieceData, pool);
        }

        for (var index = 0; index < pool.Count; index++)
        {
            var t = pool[index];
            if (!t.gameObject.activeSelf)
            {
                return t;
            }
        }

        var parent = _pieceParent != null ? _pieceParent : transform;
        var piece = Instantiate(pieceData.Prefab, parent);

        piece.gameObject.SetActive(false);
        pool.Add(piece);

        return piece;
    }

    public void ClearBridge()
    {
        for (var i = _activePieces.Count - 1; i >= 0; i--)
        {
            if (_activePieces[i] == null)
            {
                continue;
            }

            _activePieces[i].gameObject.SetActive(false);
        }

        _activePieces.Clear();
    }
}