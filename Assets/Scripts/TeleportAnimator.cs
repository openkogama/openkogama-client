using System;
using UnityEngine;

public class TeleportAnimator : MonoBehaviour
{
    [SerializeField]
    private Renderer teleportRenderer;
    private Material _material;
    private const string texString = "_MainTex";

    public TeleportAnimator() { }

    private void Awake() { }
    private void Update() { }
}
