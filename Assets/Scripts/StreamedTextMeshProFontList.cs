using System;
using System.Collections.Generic;
using UnityEngine;

public class StreamedTextMeshProFontList : MonoBehaviour
{
    [SerializeField]
    private List<StreamedFontInfo> fontInfoList;

    public StreamedTextMeshProFontList() { }

    public string GetFontUrl(int index)
    {
        if (index >= 0 && index < fontInfoList.Count)
        {
            return fontInfoList[index].Url;
        }
        throw new ArgumentOutOfRangeException(string.Format("Range is 0 -> {0}, index is {1}", fontInfoList.Count - 1, index));
    }

    public List<string> GetFontNames()
    {
        List<string> list = new List<string>(fontInfoList.Count);
        foreach (StreamedFontInfo fontInfo in fontInfoList)
        {
            list.Add(fontInfo.name);
        }
        return list;
    }
}
