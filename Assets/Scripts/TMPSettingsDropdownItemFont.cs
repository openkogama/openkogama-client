using System;
using TMPro;
using UnityEngine;

public class TMPSettingsDropdownItemFont : MonoBehaviour, StreamedTextMeshProFont.IReceiver
{
    [SerializeField]
    private TextMeshProUGUI text;
    [SerializeField]
    private bool isIndexSetAfterStart;
    [SerializeField]
    private StreamedTextMeshProFontTriggered fontStream;
    [SerializeField]
    private StreamedTextMeshProFontList fontList;

    public TMPSettingsDropdownItemFont() { }

    private void Start()
    {
        if (!isIndexSetAfterStart)
        {
            string text = base.transform.name.Substring(5);
            int index = int.Parse(text.Substring(0, text.IndexOf(':')));
            fontStream.StreamFont(this, fontList.GetFontUrl(index));
        }
    }

    public void SetIndex(int index)
    {
        fontStream.StreamFont(this, fontList.GetFontUrl(index));
    }

    public void OnFontReceived(TMP_FontAsset fontAsset)
    {
        text.font = fontAsset;
    }
}
