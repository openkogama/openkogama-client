using System;
using UnityEngine;

[Serializable]
public class StreamedFontInfo : MonoBehaviour
{
    public string fontName;
    [HideInInspector]
    [SerializeField]
    protected string url = "NOT SET";

    public string Url { get => default; set { } }

    public StreamedFontInfo() { }
}
