using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.UI;

public class LevelRewardAnimation : MonoBehaviour
{
    [SerializeField]
    private RawImage prevLevelBadge;
    [SerializeField]
    private float prevLevelDisplayTime;
    [SerializeField]
    private AnimationCurve prevBadgeBounceEffect;
    [SerializeField]
    private RawImage nextLevelBadge;
    [SerializeField]
    private float nextLevelDisplayTime;
    [SerializeField]
    private AnimationCurve nextBadgeBounceEffect;
    [SerializeField]
    private Image goldImage;
    [SerializeField]
    private float goldImageDisplayTime;
    [SerializeField]
    private AnimationCurve goldBounceEffect;
    [SerializeField]
    private AnimationCurve goldFadeInCurve;
    [SerializeField]
    private AnimationCurve rotateUIYAxisIn;
    [SerializeField]
    private AnimationCurve rotateUIYAxisOut;
    [SerializeField]
    private float rotateUIYAxisTime;
    [SerializeField]
    private UnityEngine.UI.Text header;
    [SerializeField]
    private UnityEngine.UI.Text goldText;
    [SerializeField]
    private CanvasGroup claimButton;
    [SerializeField]
    private AnimationCurve backgroundRaySizeCurve;
    [SerializeField]
    private Image backgroundRays;
    [SerializeField]
    private int targetSize;
    private List<KeyValuePair<int, int>> rewards;
    private KeyValuePair<int, int> currentReward;
    private Texture2D previousBadgeTextureAsset;
    private Texture2D currentBadgeTextureAsset;

    public LevelRewardAnimation() { }

    public void Initialize(Dictionary<int, int> levelRewards) { }
    public void OnShow() { }
    private void OnDestroy() { }
    private void OnPrevBadgeLoaded(UnityWebRequest www) { }
    private void OnNextBadgeLoaded(UnityWebRequest www) { }
    private IEnumerator DisplayAndFadePrevBadge() { return default; }
    private IEnumerator DisplayAndFadeNextBadge() { return default; }
    private IEnumerator DisplayAndFadeGoldIcon() { return default; }
}
