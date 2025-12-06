using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class IntroScene : MonoBehaviour
{
    public string nextScene = "SampleScene";

    void Start()
    {
        VideoPlayer vp = GetComponent<VideoPlayer>();
        if (vp.renderMode == VideoRenderMode.CameraNearPlane && vp.targetCamera == null)
        {
            vp.targetCamera = Camera.main;
        }
        vp.loopPointReached += OnVideoFinished;
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        SceneManager.LoadScene(nextScene);
    }
}