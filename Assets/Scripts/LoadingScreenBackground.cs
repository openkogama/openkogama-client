using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(StreamPngToSprite))]
public class LoadingScreenBackground : MonoBehaviour
{
    [SerializeField]
    private Material horizontalBlur;
    [SerializeField]
    private Material VerticalBlur;
    private StreamPngToSprite imageStream;
    private RenderTexture finalBluredTex;

    public LoadingScreenBackground() { }

    private void Start()
    {
        imageStream = GetComponent<StreamPngToSprite>();
        imageStream.OnDownloadFinish = (Action)Delegate.Combine(imageStream.OnDownloadFinish, new Action(OnBackgroundImageRecieved));
        StartCoroutine(WaitForSessionDataCoroutine());
    }

    private IEnumerator WaitForSessionDataCoroutine()
    {
        while (MVGameControllerBase.GameSessionData == null)
        {
            yield return null;
        }
        string planetImageURL = MVGameControllerBase.GameSessionData.planetImageURL;
        if (planetImageURL != string.Empty)
        {
            imageStream.StartDownloading(planetImageURL, useStreamingAssets: false, WWWRequestPriority.ExecuteIgnoreAllConstraints);
        }
    }

    private void OnBackgroundImageRecieved()
    {
        imageStream.RawImage.color = Color.white;
        Texture mainTexture = imageStream.RawImage.mainTexture;
        RenderTexture temporary = RenderTexture.GetTemporary(mainTexture.width, mainTexture.height, 0);
        finalBluredTex = new RenderTexture(mainTexture.width, mainTexture.height, 0);
        finalBluredTex.Create();
        Graphics.Blit(mainTexture, temporary, horizontalBlur);
        Graphics.Blit(temporary, finalBluredTex, VerticalBlur);
        RenderTexture.ReleaseTemporary(temporary);
        imageStream.RawImage.texture = finalBluredTex;
    }

    private void OnDestroy()
    {
        imageStream.OnDownloadFinish = (Action)Delegate.Remove(imageStream.OnDownloadFinish, new Action(OnBackgroundImageRecieved));
        if (finalBluredTex != null)
        {
            finalBluredTex.Release();
            finalBluredTex = null;
        }
    }
}
