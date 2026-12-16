using System;
using UnityEngine;
using UnityEngine.UI;

public class GamePointGainEffectCountController : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text gamePointAmount;
    [SerializeField]
    private Transform transformToSlide;
    [SerializeField]
    private float slideMoveAmount;
    [SerializeField]
    private float slideDuration;
    [SerializeField]
    private float slideOutDelay;
    [SerializeField]
    private AnimationCurve textEffectCurve;
    private int startValue;
    private int endValue;
    private int gainEffectAmountReached;
    private int gainEffectTotalAmount;
    private float textEffectStartTime;
    private int currentGamePointAmountDisplayed;
    private float originalXPosition;
    private float slideStartTime;
    private float startSlideOutTime;
    private SlideState currentSlideState = SlideState.InActive;

    private enum SlideState
    {
        Active = 0,
        InActive = 1,
        Showing = 2,
        Hiding = 3
    }

    public GamePointGainEffectCountController() { }

    public void SetupAmountCatchingUp(int endValue, int gainEffectTotalAmount)
    {
        this.endValue = endValue;
        this.gainEffectTotalAmount = gainEffectTotalAmount;
        startValue = currentGamePointAmountDisplayed;
        gainEffectAmountReached = 0;
    }

    public void OnGamePointGainEffectStarted()
    {
        startSlideOutTime = Time.time + slideOutDelay;
        if (currentSlideState == SlideState.InActive || currentSlideState == SlideState.Hiding)
        {
            currentSlideState = SlideState.Showing;
            slideStartTime = Time.time;
        }
    }

    public void OnGamePointGainEffectReached()
    {
        textEffectStartTime = Time.time;
        gainEffectAmountReached++;
        float num = (float)gainEffectAmountReached / (float)gainEffectTotalAmount;
        currentGamePointAmountDisplayed = Mathf.FloorToInt((float)startValue + num * (float)(endValue - startValue));
        gamePointAmount.text = currentGamePointAmountDisplayed.ToString();
    }

    public void UpdateGamePointAmountTextToValue(int updateToValue)
    {
        currentGamePointAmountDisplayed = updateToValue;
        gamePointAmount.text = currentGamePointAmountDisplayed.ToString();
    }

    public void HideCount()
    {
        Vector3 localPosition = transformToSlide.localPosition;
        transformToSlide.localPosition = new Vector3(originalXPosition + slideMoveAmount, localPosition.y, localPosition.z);
        currentSlideState = SlideState.InActive;
        slideStartTime = 0f;
        startSlideOutTime = 0f;
    }

    private void Start()
    {
        if (GamePassesManager.GamePassesActive)
        {
            UpdateGamePointAmountTextToValue(GamePassesManager.PlayerPlanetData.highScoreGamePoints);
        }
        originalXPosition = transformToSlide.localPosition.x;
        transformToSlide.localPosition = new Vector3(originalXPosition + slideMoveAmount, transformToSlide.localPosition.y, transformToSlide.localPosition.z);
    }

    private void Update()
    {
        UpdateGamePointAmountTextEffect();
    }

    private void UpdateGamePointAmountTextEffect()
    {
        float time = Time.time - textEffectStartTime;
        float num = textEffectCurve.Evaluate(time);
        Transform transform = gamePointAmount.transform;
        transform.localScale = new Vector3(num, num, transform.localScale.z) * 0.5f;
    }
}
