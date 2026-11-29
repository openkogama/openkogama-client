using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class WinningConditionBriefing : LobbyFlowMenu
{
    [SerializeField]
    private GameObject winningConditionImageBackground;
    [SerializeField]
    private ProgressBar scoreProgressBar;
    [SerializeField]
    private UnityEngine.UI.Text scoreText;
    [SerializeField]
    private UnityEngine.UI.Text scoreSlash;
    [SerializeField]
    private UnityEngine.UI.Text scoreLimit;
    [SerializeField]
    private GameObject scoreGameObject;
    [SerializeField]
    private GameObject reachTheFlagPresent;
    [SerializeField]
    private UnityEngine.UI.Text flagScoreText;
    [SerializeField]
    private GameObject progressableWinningConditionPresent;
    [SerializeField]
    private ProgressBar roundTimeProgressBar;
    [SerializeField]
    private UnityEngine.UI.Text roundTimeText;
    [SerializeField]
    private Image roundTimeIconPrefab;
    [SerializeField]
    private UnityEngine.UI.Text winningConditionHeader;
    [SerializeField]
    private ScoreBoardController scoreBoardController;
    [SerializeField]
    private List<WinningConditionBriefingDef> winningConditionMapping;
    [SerializeField]
    private PlayButton DesktopPlayButtonPrefab;
    [SerializeField]
    private PlayButtonTouch AndroidPlayButtonPrefab;
    [SerializeField]
    private RectTransform TouchPlayButtonContainerTransform;
    private WinningConditionType winConType;
    private bool isInitialized;
    private Action initializeCallback;
    private Image winConImage;
    private GameObject playButton;
    private PlayButton desktopPlayButton;
    private PlayButtonTouch androidPlayButton;
    private readonly Dictionary<WinningConditionType, string> headerMap;
    private Vector2 screensize;

    protected override LobbyFlowMenuType MenuType { get => default; }

    [Serializable]
    private class WinningConditionBriefingDef
    {
        public WinningConditionType type;
        public Image scoreIconPrefab;
        public Image winConImagePrefab;

        public WinningConditionBriefingDef() { }
    }

    public WinningConditionBriefing() { }

    public void Initialize(WinningConditionType winConType) { }
    public override void Start() { }
    private void SetupBriefing() { }
    private void Update() { }
    protected override void OnDestroy() { }
    private IEnumerator FixAspectRatioDelay() { return default; }
    private int GetHighScore(WinningConditionType winningConditionType) { return default; }
    private void CreatePlayButton() { }
    private void OnPlayPressed() { }
}
