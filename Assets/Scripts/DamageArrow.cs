using System;
using UnityEngine;
using UnityEngine.UI;

public class DamageArrow : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField]
    private Image image;

    public Sprite Sprite { set { } }
    public RectTransform RectTransform { get => default; }

    public DamageArrow() { }

    protected void OnEnable() { }
    protected void OnDisable() { }
}
