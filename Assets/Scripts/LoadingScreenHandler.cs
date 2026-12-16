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
    private float targetFadeInTime = 2f;
    [SerializeField]
    private float startCenterScale = 0.3f;
    [SerializeField]
    private float endCenterScale = 0.75f;
    [SerializeField]
    private float startObjectsScale = 0.5f;
    [SerializeField]
    private float endObjectsScale = 1f;
    [SerializeField]
    private float targetLoadingBarTime = 2f;
    private CanvasGroup centerCanvasGroup;
    private Coroutine loadingBarCoroutine;
    private int eventsCount = 15;
    private int currentEventCount = 1;
    private float targetProgress;
    private bool hasCapturedSessionData;

    public LoadingScreenHandler() { }

    private void Start() { }
    private void OnJoinStateChanged(MVJoinState joinState) { }
    private void OnGameMessageReceived(MVGameMsgType gameMsgType, Dictionary<object, object> gameMsgData) { }
    private IEnumerator LoadingBarAnimation() { return default; }
    private IEnumerator FadeInAnimation() { return default; }

    private void OnDestroy()
    {
        MVGameControllerBase.OnReceivedGameMsg = (MVGameControllerBase.OnReceivedGameMsgDelegate)Delegate.Remove(MVGameControllerBase.OnReceivedGameMsg, new MVGameControllerBase.OnReceivedGameMsgDelegate(OnGameMessageReceived));
    }
}
