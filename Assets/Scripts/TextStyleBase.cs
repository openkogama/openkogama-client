using System;
using UnityEngine;
using UnityEngine.UI;

public abstract class TextStyleBase : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text text;
    [SerializeField]
    private TextStyle textStyle;
    [SerializeField]
    private ColorStyle colorStyle;

    protected TextStyleBase() { }

    private void Awake() { }
    private void Reset() { }
    private void OnValidate() { }
}
