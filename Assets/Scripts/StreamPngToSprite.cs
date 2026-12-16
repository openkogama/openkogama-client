using System;
using MV.Common;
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

    public RawImage RawImage => rawImage;

    public StreamPngToSprite() { }

    public void StartDownloading(string downloadUrl, bool useStreamingAssets = true, WWWRequestPriority priority = WWWRequestPriority.WaitUntilSyncronizingIsDone)
    {
        if (currentlyDownloading)
        {
            CancelDownload();
        }
        currentlyDownloading = true;
        AsyncWWWManager.WWWRequest(new CachedTextureRequest((useStreamingAssets ? Urls.StreamingAssets : "") + downloadUrl, StreamingTextureLoaded, priority));
    }

    public void CancelDownload()
    {
        currentlyDownloading = false;
        AsyncWWWManager.UnsubscribeWWWRequest(StreamingTextureLoaded);
    }

    private void StreamingTextureLoaded(UnityWebRequest www)
    {
        currentlyDownloading = false;
        Texture2D content = DownloadHandlerTexture.GetContent(www);
        if (content != null && string.IsNullOrEmpty(www.error))
        {
            SetImageTexture(content);
            if (OnDownloadFinish != null)
            {
                OnDownloadFinish();
            }
        }
        else
        {
            Debug.Log("URL: " + www.url + ": " + www.error);
            Debug.LogError("Error streaming png to sprite");
        }
    }

    public void SetImageTexture(Texture texture)
    {
        if (rawImage != null)
        {
            rawImage.texture = texture;
        }
    }

    public void Reset()
    {
        if (rawImage == null)
        {
            rawImage = GetComponent<RawImage>();
        }
    }

    private void OnDestroy()
    {
        CancelDownload();
    }
}
