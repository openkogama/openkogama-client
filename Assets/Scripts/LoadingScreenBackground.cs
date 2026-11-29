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

    private void Start() { }
    private IEnumerator WaitForSessionDataCoroutine() { return default; }
    private void OnBackgroundImageRecieved() { }
    private void OnDestroy() { }
}
