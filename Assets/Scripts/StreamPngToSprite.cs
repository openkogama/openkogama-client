using System;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class StreamPngToSprite : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField]
    protected RawImage rawImage;
    public Action OnDownloadFinish;
    private bool currentlyDownloading;

    public RawImage RawImage { get => default; }

    public StreamPngToSprite() { }

    public void StartDownloading(string downloadUrl, bool useStreamingAssets = true, WWWRequestPriority priority = WWWRequestPriority.WaitUntilSyncronizingIsDone) { }
    public void CancelDownload() { }
    private void StreamingTextureLoaded(UnityWebRequest www) { }
    public void SetImageTexture(Texture texture) { }
    public void Reset() { }
    private void OnDestroy() { }
}
