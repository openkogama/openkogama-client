using System;
using System.Collections;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreenHandler : MonoBehaviour
{
    private const float WaitBeforeStartingAnimationTime = 0.1f;
    private Dictionary<MVGameMode, int> eventCountLookup = new Dictionary<MVGameMode, int>
    {
        {
            MVGameMode.Play,
            7
        },
        {
            MVGameMode.Edit,
            16
        },
        {
            MVGameMode.CharacterEditor,
            14
        }
    };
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
    private int eventsCount = 17;
    private int currentEventCount = 1;
    private float targetProgress;
    private bool hasCapturedSessionData;

    public LoadingScreenHandler() { }

    private void Start()
    {
        uiText.text = string.Empty;
        loadingBar.Progress = 0f;
        MVGameControllerBase.OnReceivedGameMsg = (MVGameControllerBase.OnReceivedGameMsgDelegate)Delegate.Combine(MVGameControllerBase.OnReceivedGameMsg, new MVGameControllerBase.OnReceivedGameMsgDelegate(OnGameMessageReceived));
    }

    private void OnJoinStateChanged(MVJoinState joinState) { }

    private void OnGameMessageReceived(MVGameMsgType gameMsgType, Dictionary<object, object> gameMsgData)
    {
        if (gameMsgType == MVGameMsgType.JoinFlowStatus)
        {
            string text = (string)gameMsgData[(byte)5];
            uiText.text = text;
            currentEventCount++;
            currentProgress = 0f;
            currentProgress = loadingBar.Progress;
            currentTime = 0f;
            targetProgress = (float)currentEventCount / (float)eventsCount;
        }
    }

    private IEnumerator LoadingBarAnimation() { return default; }
    private IEnumerator FadeInAnimation() { return default; }

    private void OnDestroy()
    {
        MVGameControllerBase.OnReceivedGameMsg = (MVGameControllerBase.OnReceivedGameMsgDelegate)Delegate.Remove(MVGameControllerBase.OnReceivedGameMsg, new MVGameControllerBase.OnReceivedGameMsgDelegate(OnGameMessageReceived));
    }
}
