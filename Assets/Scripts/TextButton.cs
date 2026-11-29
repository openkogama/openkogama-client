using System;
using UnityEngine;
using UnityEngine.UI;

public class TextButton : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Button button;
    [SerializeField]
    private UnityEngine.UI.Text text;

    public UnityEngine.UI.Button Button { get => default; }
    public UnityEngine.UI.Text Text { get => default; }

    public TextButton() { }

    protected void Reset() { }
}
