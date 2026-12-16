using System;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedTMPText : MonoBehaviour
{
    [SerializeField]
    private TMP_Text text;

    public LocalizedTMPText() { }

    private void Awake() { }

    private void LanguageLoadedCallback()
    {
        text.text = TM._(text.text);
    }

    private void Reset() { }
}
