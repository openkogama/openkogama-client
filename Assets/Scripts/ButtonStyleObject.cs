using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(UnityEngine.UI.Button))]
public class ButtonStyleObject : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Button button;
    [SerializeField]
    private ButtonStyle buttonStyle;
    [SerializeField]
    private ColorStyle colorStyle;
    [SerializeField]
    private SoundStyle soundStyle;

    public ButtonStyleObject() { }

    private void Awake() { }
    private void Reset() { }
    private void OnValidate() { }
}
