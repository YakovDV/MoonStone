using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class TutorialVideoPlayer : MonoBehaviour
{
    private const string VideoDirectory = "TutorialVideo";

    [SerializeField] private VideoPlayer _videoPlayer;
    [SerializeField] private RawImage _videoImage;

    private void OnEnable()
    {
        _videoPlayer.errorReceived += OnErrorReceived;
    }

    private void OnDisable()
    {
        _videoPlayer.errorReceived -= OnErrorReceived;

        Stop();
    }

    public void Play(string fileName)
    {
        Stop();

        _videoPlayer.url = $"{Application.streamingAssetsPath}/{VideoDirectory}/{fileName}";

        _videoPlayer.frameReady += OnFirstFrameReady;
        _videoPlayer.sendFrameReadyEvents = true;

        _videoPlayer.Play();
    }

    public void Stop()
    {
        _videoPlayer.frameReady -= OnFirstFrameReady;
        _videoPlayer.sendFrameReadyEvents = false;

        _videoPlayer.Stop();

        _videoImage.enabled = false;
    }

    private void OnFirstFrameReady(VideoPlayer source, long frameIndex)
    {
        _videoPlayer.frameReady -= OnFirstFrameReady;
        _videoPlayer.sendFrameReadyEvents = false;

        _videoImage.enabled = true;
    }

    private void OnErrorReceived(VideoPlayer source, string message)
    {
        Debug.LogWarning($"Video playback failed: {message}");

        Stop();
    }
}