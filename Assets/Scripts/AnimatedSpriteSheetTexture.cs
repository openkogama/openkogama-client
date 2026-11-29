using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatedSpriteSheetTexture : MonoBehaviour
{
    [SerializeField]
    private int Columns;
    [SerializeField]
    private int Rows;
    [SerializeField]
    private int emptyRows;
    [SerializeField]
    private int emptyColumnsOnLastRow;
    [SerializeField]
    private int spriteWidth;
    [SerializeField]
    private int spriteHeight;
    [SerializeField]
    private int spriteCellWidth;
    [SerializeField]
    private int spriteCellHeight;
    [SerializeField]
    private int spriteUnusedPixelWidth;
    [SerializeField]
    private int spriteUnusedPixelHeight;
    [SerializeField]
    private float FramesPerSecond;
    [SerializeField]
    private bool RunOnce;
    [SerializeField]
    private Renderer textureRenderer;
    private float cellWidthMultiplier;
    private float cellHeightMultiplier;
    private Material materialCopy;

    public float RunTimeInSeconds { get => default; }

    public AnimatedSpriteSheetTexture() { }

    private void Start() { }
    private void OnEnable() { }
    private IEnumerator UpdateTiling() { return default; }
}
