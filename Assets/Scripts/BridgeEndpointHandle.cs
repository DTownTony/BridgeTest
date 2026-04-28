using UnityEngine;

public enum BridgeEndpointType
{
    PointA,
    PointB
}

public class BridgeEndpointHandle : MonoBehaviour
{
    [SerializeField] private BridgeEndpointType _endpointType;
    public BridgeEndpointType EndpointType => _endpointType;
}