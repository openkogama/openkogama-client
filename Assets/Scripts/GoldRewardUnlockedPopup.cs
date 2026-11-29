using System;
using UnityEngine;
using UnityEngine.UI;

public class GoldRewardUnlockedPopup : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text titleText;
    [SerializeField]
    private RectTransform imageContentTransform;
    [SerializeField]
    private float bounceEffectDuration;
    [SerializeField]
    private AnimationCurve bounceEffect;
    private float bounceEffectStartTime;
    private string titleString;

    public GoldRewardUnlockedPopup() { }

    private void Start() { }
    private void StartEffect() { }
    private void Update() { }
}
