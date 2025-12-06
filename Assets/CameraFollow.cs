using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;   // Drag your player here
    public Vector3 offset;     // Optional offset
    public float minX, maxX;   // Level boundaries (horizontal)
    public float minY, maxY;   // Level boundaries (vertical)

    void LateUpdate()
    {
        if (player != null)
        {
            float clampedX = Mathf.Clamp(player.position.x + offset.x, minX, maxX);
            float clampedY = Mathf.Clamp(player.position.y + offset.y, minY, maxY);

            transform.position = new Vector3(clampedX, clampedY, transform.position.z);
        }
    }
}