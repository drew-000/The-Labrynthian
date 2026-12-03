using Unity.XR.CoreUtils;
using UnityEngine;

public class Respawn : MonoBehaviour
{
    public Transform xrOrigin;
    public Transform respawnPoint;
    public Transform xrCamera;
    public void RespawnFunc()
    {
        // Find how far the tracked camera is from the XR Origin
        Vector3 offset = xrCamera.position - xrOrigin.position;

        // Move the XR Origin so the camera ends up at the respawn point
        xrOrigin.position = respawnPoint.position - offset;

    }

}


