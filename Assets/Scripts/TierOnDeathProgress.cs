using System;
using System.Collections;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject.GamePassSystem;
using UnityEngine;
using UnityEngine.UI;

public class TierOnDeathProgress : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text crystalsGainedSinceDeath;
    [SerializeField]
    private UnityEngine.UI.Text nextTierText;
    [SerializeField]
    private ProgressBar tierProgressBar;
    [SerializeField]
    private UnityEngine.UI.Text progressText;
    [SerializeField]
    private GameObject progressBarDivider;
    [SerializeField]
    private float progressLerpDuration;
    [SerializeField]
    private float lockFadeLerpDuration;
    [SerializeField]
    private AnimationCurve lockShakeCurve;
    [SerializeField]
    private RectTransform lockImage;
    [SerializeField]
    private CanvasGroup unlockImage;
    private GamePassTier currentTier;
    private int crystalValue;
    private float currentCrystalValue;
    private float timer;
    private float crystalTimer;
    private float timeBeforeStartLerp;
    private float fromProgress;
    private float toProgress;
    private int currentGamePoints;
    private int gamePointsRequired;
    private Vector3 lockStartRot;
    private float intensity;
    private float tierToInterpolateFrom;
    private float tierToInterpolateTo;
    private bool unlockingTier;

    public bool IsShowingTierProgress { get; private set; }

    public TierOnDeathProgress() { }

    public void Initialize() { }
    private void OnEnable() { }
    private void OnDisable() { }
    private IEnumerator DoTierProgress() { return default; }
    private void Update() { }
    private float CalculateTotalProgressValue(int gamePoints) { return default; }
    private int ReduceGamePointsWithPreviousTierRequirements(GamePassTier gamePassTierToDisplay, int gamePoints, Dictionary<GamePassTier, PlayerTierState> gameTierShopStatus) { return default; }
}
