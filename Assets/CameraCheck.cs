using UnityEngine;

public class CameraCheck : MonoBehaviour
{
    public Camera targetCamera;

    void Start()
    {
        if (targetCamera != null && targetCamera.enabled)
        {
            Debug.Log("Camera is enabled and active.");
        }
        else
        {
            Debug.LogWarning("Camera is NOT enabled or missing!");
        }
    }
}
