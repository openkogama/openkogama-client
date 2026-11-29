using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(GridLayoutGroup))]
public class MainMenuGridAdjuster : MonoBehaviour
{
    [SerializeField]
    private float topOffset;
    [SerializeField]
    private float bottomOffsetWithoutGamePasses;
    [SerializeField]
    private float bottomOffsetWithGamePasses;
    private RectTransform rectTransform;
    private GridLayoutGroup grid;
    private int activeButtons;
    private float pollFrequency;

    public MainMenuGridAdjuster() { }

    private void Start() { }
    private void OnDestroy() { }
    private IEnumerator UpdateGridPeriodically() { return default; }
    private int GetActiveButtonCount() { return default; }
    private void SetGridSizeAndPosition() { }
}
