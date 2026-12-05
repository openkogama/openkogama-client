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
    private ColorStyle colorStyle = ColorStyle.White;

    protected TextStyleBase() { }

    private void Awake()
    {
        Styles.SetStyle(text, textStyle, colorStyle);
    }

    private void Reset()
    {
        text = GetComponent<Text>();
        Styles.SetStyle(text, textStyle, colorStyle);
    }

    private void OnValidate()
    {
        if (!Application.isPlaying && !(text == null))
        {
            Styles.SetStyle(text, textStyle, colorStyle);
        }
    }
}
