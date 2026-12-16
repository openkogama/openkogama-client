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

    private void Start() { }
    public void SetIndex(int index) { }

    public void OnFontReceived(TMP_FontAsset fontAsset)
    {
        text.font = fontAsset;
    }
}
