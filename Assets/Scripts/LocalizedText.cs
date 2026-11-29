using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(UnityEngine.UI.Text))]
public class LocalizedText : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text text;

    public LocalizedText() { }

    private void Awake() { }
    private void LanguageLoadedCallback() { }
    private void Reset() { }
}
