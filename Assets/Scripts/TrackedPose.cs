using UnityEngine;
using UnityEngine.XR;

/// <summary>Copies OpenXR head/hand tracking into simple rig transforms.</summary>
public class TrackedPose : MonoBehaviour
{
    public XRNode node = XRNode.Head;
    public Transform rigRoot;
    public bool trackPosition = true;
    public bool trackRotation = true;
    public Vector3 positionOffset;

    void LateUpdate()
    {
        if (rigRoot == null) return;
        InputDevice device = InputDevices.GetDeviceAtXRNode(node);
        if (device.isValid)
        {
            if (trackPosition && device.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 position))
                transform.position = rigRoot.TransformPoint(position + positionOffset);
            if (trackRotation && device.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion rotation))
                transform.rotation = rigRoot.rotation * rotation;
        }
    }
}
