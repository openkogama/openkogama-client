using System;
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class ThemeImageUVScaler : MonoBehaviour
{
    [SerializeField]
    private RawImage image;
    private Rect prevRect;

    private RectTransform RectTransform { get => default; }

    public ThemeImageUVScaler() { }

    protected void Reset() { }
    private void Update() { }
}
