using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MVTextMsgObject : ObjectPrefab, StreamedTextMeshProFont.IReceiver
{
    [SerializeField]
    private TextMeshProUGUI textMesh;
    [SerializeField]
    private GameObject visualObject;
    [SerializeField]
    private RoundedRectangle background;
    [SerializeField]
    private Canvas canvas;
    [SerializeField]
    private CanvasGroup canvasGroup;
    [SerializeField]
    private StreamedTextMeshProFontTriggered fontStream;
    [SerializeField]
    private StreamedTextMeshProFontList fontList;
    private LookAtMainCamera billboardScript;
    private Coroutine timeout;
    private int storedFontIndex = -1;
    private bool storedFontHasOutline;
    private bool hasTimedOut;
    private bool isFontStreamed;
    private float storedWidth;
    private float storedPadding;

    public GameObject VisualObject => visualObject;
    public GameObject TextMessageParentObject { get => default; }
    public TextMeshProUGUI TextMesh => textMesh;
    public RoundedRectangle Background => background;
    public StreamedTextMeshProFontList FontList => fontList;

    public MVTextMsgObject() { }

    private void Awake() { }
    private void Start() { }
    public void SetBillboard(bool billboard) { }
    public void SetSize(float width, float padding) { }
    private Vector2 CalculateSizeDeltas() { return default; }
    public void SetFontIndex(int fontIndex) { }
    public void SetFontStyle(bool isSet, FontStyles style) { }

    public void SetFontHasOutline(bool hasOutline)
    {
        storedFontHasOutline = hasOutline;
    }

    private IEnumerator TimeoutRoutine() { return default; }
    public void OnFontReceived(TMP_FontAsset fontAsset) { }
    private IEnumerator FullFadeInAnimation(TMP_FontAsset fontAsset = null) { return default; }
    private IEnumerator SwitchFadeAnimation(TMP_FontAsset fontAsset) { return default; }
    private void SetFont(TMP_FontAsset fontAsset) { }
}
