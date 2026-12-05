using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(UnityEngine.UI.Button))]
public class ButtonStyleObject : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Button button;
    [SerializeField]
    private ButtonStyle buttonStyle = ButtonStyle.RegularButton;
    [SerializeField]
    private ColorStyle colorStyle = ColorStyle.LightBlue;
    [SerializeField]
    private SoundStyle soundStyle;

    public ButtonStyleObject() { }

    private void Awake()
    {
        Styles.SetStyle(button, buttonStyle, colorStyle, soundStyle);
    }

    private void Reset()
    {
        button = GetComponent<Button>();
        Styles.SetStyle(button, buttonStyle, colorStyle, SoundStyle.NoSound);
    }

    private void OnValidate()
    {
        if (!Application.isPlaying)
        {
            Styles.SetStyle(button, buttonStyle, colorStyle, SoundStyle.NoSound);
        }
    }
}
