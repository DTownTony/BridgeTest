using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BridgeController : MonoBehaviour
{
    private enum DragMode
    {
        None,
        Create,
        EditPointA,
        EditPointB
    }

    [Header("Setup")]
    [SerializeField] private BridgeGenerator _bridgeGenerator;
    [SerializeField] private Camera _camera;
    [SerializeField] private LayerMask _placementLayer;
    [SerializeField] private LayerMask _handleLayer;
    [SerializeField] private float _minimumBridgeLength = 2f;

    [Header("Positioning")]
    [SerializeField] private Transform _pointA;
    [SerializeField] private Transform _pointB;

    [Header("UI")]
    [SerializeField] private Text _lengthText;
    [SerializeField] private Button _clearButton;
    
    private DragMode _dragMode;
    private Vector3 _startPosition;
    private Vector3 _previousPointA;
    private Vector3 _previousPointB;

    private void Start()
    {
        UpdateLengthText(0f);
        _clearButton.onClick.AddListener(() =>
        {
            _bridgeGenerator.ClearBridge();
            UpdateLengthText(0f);
        });
    }

    private void Update()
    {
        if (Mouse.current == null)
        {
            return;
        }

        if (Mouse.current.rightButton.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CancelDrag();
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryStartDrag();
        }

        if (_dragMode != DragMode.None && TryGetWorldPosition(out var dragPosition))
        {
            UpdateDrag(dragPosition);
        }

        if (_dragMode != DragMode.None && Mouse.current.leftButton.wasReleasedThisFrame)
        {
            ConfirmDrag();
        }
    }

    private void TryStartDrag()
    {
        _previousPointA = _pointA.position;
        _previousPointB = _pointB.position;

        if (TryGetHandle(out var handle))
        {
            _dragMode = handle.EndpointType == BridgeEndpointType.PointA
                ? DragMode.EditPointA
                : DragMode.EditPointB;

            return;
        }

        if (!TryGetWorldPosition(out var position))
        {
            return;
        }

        _dragMode = DragMode.Create;
        _startPosition = position;

        _pointA.position = position;
        _pointB.position = position;

        _bridgeGenerator.ClearBridge();
        UpdateLengthText(0f);
    }

    private void UpdateDrag(Vector3 position)
    {
        switch (_dragMode)
        {
            case DragMode.Create:
                _pointB.position = position;
                _bridgeGenerator.GenerateBridge(_startPosition, position, true);
                break;

            case DragMode.EditPointA:
                _pointA.position = position;
                _bridgeGenerator.GenerateBridge(_pointA.position, _pointB.position, true);
                break;

            case DragMode.EditPointB:
                _pointB.position = position;
                _bridgeGenerator.GenerateBridge(_pointA.position, _pointB.position, true);
                break;
        }
        var length = Vector3.Distance(_pointA.position, _pointB.position) * 10f;
        UpdateLengthText(length);
    }

    private void ConfirmDrag()
    {
        var distance = Vector3.Distance(_pointA.position, _pointB.position);

        if (distance < _minimumBridgeLength)
        {
            if (_dragMode == DragMode.Create)
            {
                _bridgeGenerator.ClearBridge();
                UpdateLengthText(0f);
            }
            else
            {
                _pointA.position = _previousPointA;
                _pointB.position = _previousPointB;
                _bridgeGenerator.GenerateBridge(_pointA.position, _pointB.position);
            }

            _dragMode = DragMode.None;
            return;
        }

        _bridgeGenerator.GenerateBridge(_pointA.position, _pointB.position);
        _dragMode = DragMode.None;
    }

    private void CancelDrag()
    {
        if (_dragMode == DragMode.Create)
        {
            _bridgeGenerator.ClearBridge();
            UpdateLengthText(0f);
        }
        else if (_dragMode != DragMode.None)
        {
            _pointA.position = _previousPointA;
            _pointB.position = _previousPointB;
            _bridgeGenerator.GenerateBridge(_pointA.position, _pointB.position);
        }

        _dragMode = DragMode.None;
    }

    private bool TryGetHandle(out BridgeEndpointHandle handle)
    {
        var mousePosition = Mouse.current.position.ReadValue();
        var ray = _camera.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(ray, out var hit, 500f, _handleLayer))
        {
            return hit.collider.TryGetComponent(out handle);
        }

        handle = null;
        return false;
    }

    private bool TryGetWorldPosition(out Vector3 position)
    {
        var mousePosition = Mouse.current.position.ReadValue();
        var ray = _camera.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(ray, out var hit, 500f, _placementLayer))
        {
            position = hit.point;
            return true;
        }

        position = Vector3.zero;
        return false;
    }
    
    private void UpdateLengthText(float length)
    {
        _lengthText.text = $"Length: {length:0.00}ft";
    }
}