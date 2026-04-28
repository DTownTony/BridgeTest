using UnityEngine;

public class BridgePiece : MonoBehaviour
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private Material _baseMaterial;
    [SerializeField] private Material _previewMaterial;

    public void ApplyPreviewMaterial()
    {
        _renderer.sharedMaterial = _previewMaterial;
    }

    public void ApplyBaseMaterial()
    {
        _renderer.sharedMaterial = _baseMaterial;
    }
}