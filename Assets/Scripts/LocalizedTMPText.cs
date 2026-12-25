using System;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedTMPText : MonoBehaviour
{
    [SerializeField]
    private TMP_Text text;

    public LocalizedTMPText() { }

    private void Awake()
    {
        text.text = TM._(text.text);
        TM.LanguageChanged(LanguageLoadedCallback);
    }

    private void LanguageLoadedCallback()
    {
        text.text = TM._(text.text);
    }

    private void Reset()
    {
        text = GetComponent<TMP_Text>();
        if (text.text == "")
        {
            text.text = "_(\"Text\")";
        }
        else
        {
            text.text = "_(\"" + text.text + "\")";
        }
    }
}
