using System;
using System.Collections.Generic;
using UnityEngine;

public class StreamedAudioClipList : MonoBehaviour
{
    [SerializeField]
    public List<StreamedAudioClipInfo> urls;

    public List<StreamedAudioClipInfo> URLS { get => default; }

    public StreamedAudioClipList() { }
}
