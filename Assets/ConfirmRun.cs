using UnityEngine;
using UnityEngine.Video;

public class VideoDebug : MonoBehaviour
{
    void Update()
    {
        var vp = GetComponent<VideoPlayer>();
        if (vp != null && vp.isPlaying)
        {
            Debug.Log("Video is playing...");
        }
    }
}