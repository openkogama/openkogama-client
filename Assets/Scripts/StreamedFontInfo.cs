using System;
using UnityEngine;

[Serializable]
public class StreamedFontInfo : MonoBehaviour
{
    public string fontName;
    [HideInInspector]
    [SerializeField]
    protected string url = "NOT SET";

    public string Url
    {
        get
        {
            return url;
        }
        set
        {
            url = value;
        }
    }

    public StreamedFontInfo() { }
}
