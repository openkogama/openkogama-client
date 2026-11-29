using System;
using System.Collections;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreenHandler : MonoBehaviour
{
    private const float WaitBeforeStartingAnimationTime = 0.1f;
    private readonly Dictionary<MVGameMode, int> eventCountLookup;
    [Header("References")]
    [SerializeField]
    private RectTransform centerTransform;
    [SerializeField]
    private GameObject sceneObjects;
    [SerializeField]
    private LoadingCube cube;
    [SerializeField]
    private ProgressBar loadingBar;
    [SerializeField]
    private UnityEngine.UI.Text planetNameText;
    [SerializeField]
    private UnityEngine.UI.Text loadingTextMessage;
    [Header("Settings")]
    [SerializeField]
    private float targetFadeInTime;
    [SerializeField]
    private float startCenterScale;
    [SerializeField]
    private float endCenterScale;
    [SerializeField]
    private float startObjectsScale;
    [SerializeField]
    private float endObjectsScale;
    [SerializeField]
    private float targetLoadingBarTime;
    private CanvasGroup centerCanvasGroup;
    private Coroutine loadingBarCoroutine;
    private int eventsCount;
    private int currentEventCount;
    private float targetProgress;
    private bool hasCapturedSessionData;

    public LoadingScreenHandler() { }

    private void Start() { }
    private void OnJoinStateChanged(MVJoinState joinState) { }
    private void OnGameMessageReceived(MVGameMsgType gameMsgType, Dictionary<object, object> gameMsgData) { }
    private IEnumerator LoadingBarAnimation() { return default; }
    private IEnumerator FadeInAnimation() { return default; }
    private void OnDestroy() { }
}
