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

    private void Start()
    {
        planetNameText.text = "";
        loadingTextMessage.text = "";
        centerCanvasGroup = centerTransform.GetComponent<CanvasGroup>();
        loadingBar.Progress = 0f;
        centerCanvasGroup.alpha = 0f;
        centerTransform.localScale = Vector3.one * startCenterScale;
        sceneObjects.transform.localScale = Vector3.one * startObjectsScale;
        Color color = cube.CubeMaterial.color;
        color.a = 0f;
        cube.CubeMaterial.color = color;
        MVGameControllerBase.OnReceivedGameMsg = (MVGameControllerBase.OnReceivedGameMsgDelegate)Delegate.Combine(MVGameControllerBase.OnReceivedGameMsg, new MVGameControllerBase.OnReceivedGameMsgDelegate(OnGameMessageReceived));
        MVGameControllerBase.OnJoinStateChanged = (Action<MVJoinState>)Delegate.Combine(MVGameControllerBase.OnJoinStateChanged, new Action<MVJoinState>(OnJoinStateChanged));
    }

    private void OnJoinStateChanged(MVJoinState joinState)
    {
        if (joinState == MVJoinState.Playing)
        {
            UnityEngine.Object.Destroy(base.gameObject);
        }
        else if (MVGameControllerBase.GameSessionData != null && !hasCapturedSessionData)
        {
            planetNameText.text = MVGameControllerBase.GameSessionData.planetName;
            if (planetNameText.text == "")
            {
                planetNameText.gameObject.SetActive(false);
            }
            eventsCount = eventCountLookup[MVGameControllerBase.GameSessionData.gameMode];
            hasCapturedSessionData = true;
            loadingBarCoroutine = StartCoroutine(LoadingBarAnimation());
            StartCoroutine(FadeInAnimation());
        }
    }

    private void OnGameMessageReceived(MVGameMsgType gameMsgType, Dictionary<object, object> gameMsgData)
    {
        if (gameMsgType == MVGameMsgType.JoinFlowStatus)
        {
            string text = (string)gameMsgData[(byte)5];
            loadingTextMessage.text = text;
            currentEventCount++;
            targetProgress = Mathf.Clamp01((float)currentEventCount / (float)eventsCount);
            StopCoroutine(loadingBarCoroutine);
            loadingBarCoroutine = StartCoroutine(LoadingBarAnimation());
        }
    }

    private IEnumerator LoadingBarAnimation()
    {
        float startProgress = loadingBar.Progress;
        float loadingBarTime = 0f;
        yield return new WaitForSeconds(WaitBeforeStartingAnimationTime);
        while (loadingBarTime < targetLoadingBarTime)
        {
            loadingBarTime += Time.deltaTime;
            float t = MathFunctions.SmoothInverseLerp(0f, targetLoadingBarTime, loadingBarTime);
            loadingBar.Progress = Mathf.Lerp(startProgress, targetProgress, t);
            yield return null;
        }
    }

    private IEnumerator FadeInAnimation()
    {
        float fadeInTime = 0f;
        yield return new WaitForSeconds(WaitBeforeStartingAnimationTime);
        while (fadeInTime <= targetFadeInTime)
        {
            fadeInTime += Time.deltaTime;
            float t = MathFunctions.SmoothInverseLerp(0f, targetFadeInTime, fadeInTime);
            float num = Mathf.Lerp(0f, 1f, t);
            centerCanvasGroup.alpha = num;
            centerTransform.localScale = Vector3.one * Mathf.Lerp(startCenterScale, endCenterScale, t);
            Color color = cube.CubeMaterial.color;
            color.a = num;
            cube.CubeMaterial.color = color;
            sceneObjects.transform.localScale = Vector3.one * Mathf.Lerp(startObjectsScale, endObjectsScale, t);
            yield return null;
        }
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
        MVGameControllerBase.OnReceivedGameMsg = (MVGameControllerBase.OnReceivedGameMsgDelegate)Delegate.Remove(MVGameControllerBase.OnReceivedGameMsg, new MVGameControllerBase.OnReceivedGameMsgDelegate(OnGameMessageReceived));
        MVGameControllerBase.OnJoinStateChanged = (Action<MVJoinState>)Delegate.Remove(MVGameControllerBase.OnJoinStateChanged, new Action<MVJoinState>(OnJoinStateChanged));
    }
}
