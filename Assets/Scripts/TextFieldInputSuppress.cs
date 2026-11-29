using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(InputField))]
public class TextFieldInputSuppress : MonoBehaviour
{
    [SerializeField]
    private InputField inputField;

    public TextFieldInputSuppress() { }

    private void Update() { }
    private void Reset() { }
}
