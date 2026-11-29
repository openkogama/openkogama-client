using System;
using System.Collections.Generic;
using UnityEngine;

public class StreamedTextMeshProFontList : MonoBehaviour
{
    [SerializeField]
    private List<StreamedFontInfo> fontInfoList;

    public StreamedTextMeshProFontList() { }

    public string GetFontUrl(int index) { return default; }
    public List<string> GetFontNames() { return default; }
}
