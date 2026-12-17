using UnityEngine;
using UnityEngine.Video;

public class VideoURL : MonoBehaviour
{
    public string fileName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   void Start()
    {
        var vp = GetComponent<VideoPlayer>();
        vp.source = VideoSource.Url;
        vp.url = System.IO.Path.Combine(Application.streamingAssetsPath, fileName);
        vp.prepareCompleted += v => v.Play();
        vp.Prepare();
    }
}
