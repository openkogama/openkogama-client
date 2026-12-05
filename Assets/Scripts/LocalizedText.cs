using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(UnityEngine.UI.Text))]
public class LocalizedText : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text text;

    public LocalizedText() { }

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
        text = GetComponent<Text>();
        if (text.text == string.Empty)
        {
            text.text = "_(\"Text\")";
        }
        else
        {
            text.text = $"_(\"{text.text}\")";
        }
    }
}
