using Assets.Scripts.WorldObjectTypes.MVTextMsg;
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

    public GameObject TextMessageParentObject
    {
        get => canvas.gameObject;
    }

    public TextMeshProUGUI TextMesh => textMesh;
    public RoundedRectangle Background => background;
    public StreamedTextMeshProFontList FontList => fontList;

    public MVTextMsgObject() { }

    private void Awake()
    {
        canvas.worldCamera = Camera.main;
        canvasGroup.alpha = 0f;
    }

    private void Start()
    {
        if (!isFontStreamed)
        {
            timeout = StartCoroutine(TimeoutRoutine());
        }
        else
        {
            StartCoroutine(FullFadeInAnimation());
        }
    }

    public void SetBillboard(bool billboard)
    {
        bool flag = billboardScript != null;
        if (billboard && !flag)
        {
            billboardScript = gameObject.AddComponent<LookAtMainCamera>();
        }
        else if (flag && !billboard)
        {
            Destroy(billboardScript);
        }
    }

    public void SetSize(float width, float padding)
    {
        storedWidth = width;
        storedPadding = padding;
        (canvas.transform as RectTransform).sizeDelta = CalculateSizeDeltas();
    }

    private Vector2 CalculateSizeDeltas()
    {
        textMesh.rectTransform.sizeDelta = new Vector2(storedWidth, textMesh.rectTransform.sizeDelta.y);
        textMesh.ForceMeshUpdate();
        textMesh.rectTransform.sizeDelta = new Vector2(storedWidth, textMesh.bounds.size.y);
        Vector2 sizeDelta = textMesh.rectTransform.sizeDelta;
        return new Vector2(sizeDelta.x + storedPadding, sizeDelta.y + storedPadding);
    }

    public void SetFontIndex(int fontIndex)
    {
        if (fontIndex != storedFontIndex)
        {
            storedFontIndex = fontIndex;
            fontStream.StreamFont(this, fontList.GetFontUrl(fontIndex));
        }
    }

    public void SetFontStyle(bool isSet, FontStyles style)
    {
        if (isSet)
        {
            textMesh.fontStyle |= style;
        }
        else
        {
            textMesh.fontStyle &= ~style;
        }
    }

    public void SetFontHasOutline(bool hasOutline)
    {
        storedFontHasOutline = hasOutline;
    }

    private IEnumerator TimeoutRoutine()
    {
        yield return new WaitForSecondsRealtime(5f);
        hasTimedOut = true;
        StartCoroutine(FullFadeInAnimation());
    }

    public void OnFontReceived(TMP_FontAsset fontAsset)
    {
        isFontStreamed = true;
        if (timeout != null)
        {
            StopCoroutine(timeout);
        }
        if (gameObject.activeSelf)
        {
            if (hasTimedOut)
            {
                StartCoroutine(SwitchFadeAnimation(fontAsset));
            }
            else
            {
                StartCoroutine(FullFadeInAnimation(fontAsset));
            }
        }
        else
        {
            SetFont(fontAsset);
            (canvas.transform as RectTransform).sizeDelta = CalculateSizeDeltas();
            canvasGroup.alpha = 0f;
        }
    }

    private IEnumerator FullFadeInAnimation(TMP_FontAsset fontAsset = null)
    {
        if (fontAsset != null)
        {
            SetFont(fontAsset);
            (canvas.transform as RectTransform).sizeDelta = CalculateSizeDeltas();
        }
        float fadeTime = 0f;
        while (fadeTime < 0.15f)
        {
            fadeTime += Time.deltaTime;
            canvasGroup.alpha = MathFunctions.SmoothInverseLerp(0f, 0.15f, fadeTime);
            yield return null;
        }
        canvasGroup.alpha = 1f;
    }

    private IEnumerator SwitchFadeAnimation(TMP_FontAsset fontAsset)
    {
        float fadeTime = 0f;
        while (fadeTime < 0.15f)
        {
            fadeTime += Time.deltaTime;
            textMesh.color = new Color(textMesh.color.r, textMesh.color.g, textMesh.color.b, 1f - MathFunctions.SmoothInverseLerp(0f, 0.15f, fadeTime));
            yield return null;
        }
        textMesh.color = new Color(textMesh.color.r, textMesh.color.g, textMesh.color.b, 0f);
        SetFont(fontAsset);
        RectTransform canvasTransform = canvas.transform as RectTransform;
        Vector2 targetCanvasSize = CalculateSizeDeltas();
        if (background.IsActive())
        {
            fadeTime = 0f;
            Vector2 oldCanvasSize = canvasTransform.sizeDelta;
            while (fadeTime < 0.2f)
            {
                fadeTime += Time.deltaTime;
                canvasTransform.sizeDelta = Vector2.Lerp(oldCanvasSize, targetCanvasSize, MathFunctions.SmoothInverseLerp(0f, 0.2f, fadeTime));
                yield return null;
            }
        }
        canvasTransform.sizeDelta = targetCanvasSize;
        fadeTime = 0f;
        while (fadeTime < 0.15f)
        {
            fadeTime += Time.deltaTime;
            textMesh.color = new Color(textMesh.color.r, textMesh.color.g, textMesh.color.b, MathFunctions.SmoothInverseLerp(0f, 0.15f, fadeTime));
            yield return null;
        }
        textMesh.color = new Color(textMesh.color.r, textMesh.color.g, textMesh.color.b, 1f);
    }

    private void SetFont(TMP_FontAsset fontAsset)
    {
        Material fontMaterial = textMesh.fontMaterial;
        textMesh.font = fontAsset;
        Material material = new Material(textMesh.fontMaterial);
        material.shader = Shader.Find(MvTextMsgData.FontShaderPath);
        material.SetColor("_FaceColor", fontMaterial.GetColor("_FaceColor"));
        material.SetFloat("_FaceDilate", fontMaterial.GetFloat("_FaceDilate"));
        if (storedFontHasOutline)
        {
            material.EnableKeyword("OUTLINE_ON");
        }
        else
        {
            material.DisableKeyword("OUTLINE_ON");
        }
        material.SetFloat("_OutlineWidth", fontMaterial.GetFloat("_OutlineWidth"));
        material.SetColor("_OutlineColor", fontMaterial.GetColor("_OutlineColor"));
        textMesh.fontMaterial = material;
        textMesh.UpdateMeshPadding();
    }
}
