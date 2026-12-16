using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
public class ChatBubble : MonoBehaviour
{
    [Tooltip("Name container of the chat bubble")]
    public RoundedRectangle NameContainer;
    [Tooltip("Name text of the chat bubble")]
    public TextMeshProUGUI NameValue;
    [Tooltip("Text component in the tree used to display the bubble\'s message.")]
    public TextMeshProUGUI MessageComponent;
    [Tooltip("Background graphic of the chat bubble")]
    public RoundedRectangle Background;
    [Tooltip("Animation Container of the chat bubble")]
    public RectTransform AnimationContainer;
    [Multiline]
    public string MessageValue;
    [Tooltip("True if the bubble should be autosized according to the message content.")]
    public bool AutoSize;
    [Tooltip("Minimum size required.")]
    public Vector2 MessageMinimumSize = new Vector2(60f, 30f);
    [Tooltip("Maximum width before wrapping.")]
    public float MessageWrapWidth = 300f;
    [Tooltip("The image should be aligned to the top without any empty pixel rows/columns around it.")]
    public Image ExtenderComponent;
    [Tooltip("Configurable borders that define where the extender can travel.")]
    public ExtenderBorderInfo[] ExtenderBorderInfo;
    [Tooltip("Border to dock the extender to.")]
    public ExtenderBorderEnum ExtenderDock;
    [Tooltip("Canvas group")]
    public CanvasGroup CanvasGroup;
    [Tooltip("Sound which plays on PopUp")]
    public AudioSource PopUpSound;
    private bool isActive = true;
    private RectTransform _rectTransform;
    private ChatAnchor anchor;
    private IEnumerator animationCoroutine;
    private bool targetActivation = true;

    public bool IsActive => isActive;

    public ChatAnchor Anchor
    {
        set
        {
            anchor = value;
        }
    }

    public RectTransform RectTransform { get => default; }

    public ChatBubble() { }

    private void Awake()
    {
        if (ExtenderBorderInfo == null)
        {
            ExtenderBorderInfo = new ExtenderBorderInfo[4];
            ExtenderBorderInfo[0] = new ExtenderBorderInfo
            {
                Border = ExtenderBorderEnum.Bottom
            };
            ExtenderBorderInfo[1] = new ExtenderBorderInfo
            {
                Border = ExtenderBorderEnum.Left
            };
            ExtenderBorderInfo[2] = new ExtenderBorderInfo
            {
                Border = ExtenderBorderEnum.Right
            };
            ExtenderBorderInfo[3] = new ExtenderBorderInfo
            {
                Border = ExtenderBorderEnum.Top
            };
        }
    }

    private void OnEnable()
    {
        isActive = true;
    }

    private void OnDisable()
    {
        isActive = false;
        HideBubble();
    }

    private void Update()
    {
        UpdateExtenderPosition();
        if (anchor != null)
        {
            anchor.UpdateAttachedBubblePosition();
        }
    }

    public void SetSenderName(string name) { }
    public bool BindMessageValue(string value) { return default; }
    private void SetupMessageComponent(string value) { }
    private void SetupActivationAnimation(bool activationValue) { }

    public bool BindExtenderDock(ExtenderBorderEnum value)
    {
        if (ExtenderDock != value)
        {
            ExtenderDock = value;
            PerformExtenderSnap();
            UpdateExtenderPosition();
            return true;
        }
        return false;
    }

    public void HideBubble()
    {
        CanvasGroup.alpha = 0f;
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
            animationCoroutine = null;
        }
    }

    private void SetAlpha(float alpha) { }
    private float GetDistanceAlpha() { return default; }
    private IEnumerator UpdateAnimationCoroutine() { return default; }
    private void UpdateAnimationState(float currentTime, float animationTime, float startYPosition, float targetYPosition) { }

    public Vector2 PerformManualSize(string value)
    {
        Vector2 messageMinimumSize = MessageMinimumSize;
        if ((bool)MessageComponent)
        {
            string text = MessageComponent.text;
            MessageComponent.text = value;
            PerformAutoSize();
            MessageMinimumSize = MessageComponent.rectTransform.rect.size;
            MessageComponent.text = text;
        }
        return messageMinimumSize;
    }

    public void PerformAutoSize()
    {
        if ((bool)MessageComponent)
        {
            PerformAutoHeight();
            if (PerformAutoWidth())
            {
                PerformAutoHeight();
            }
        }
    }

    private bool PerformAutoHeight() { return default; }
    private bool PerformAutoWidth() { return default; }

    public void PerformExtenderSnap()
    {
        if ((bool)ExtenderComponent)
        {
            ExtenderComponent.rectTransform.pivot = new Vector2(0.5f, 1f);
            switch (ExtenderDock)
            {
            case ExtenderBorderEnum.Bottom:
            {
                RectTransform rectTransform4 = ExtenderComponent.rectTransform;
                Vector2 vector = new Vector2(0.5f, 0f);
                ExtenderComponent.rectTransform.anchorMax = vector;
                rectTransform4.anchorMin = vector;
                ExtenderComponent.rectTransform.rotation = Quaternion.Euler(0f, 0f, 0f);
                break;
            }
            case ExtenderBorderEnum.Left:
            {
                RectTransform rectTransform3 = ExtenderComponent.rectTransform;
                Vector2 vector = new Vector2(0f, 0.5f);
                ExtenderComponent.rectTransform.anchorMax = vector;
                rectTransform3.anchorMin = vector;
                ExtenderComponent.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -90f);
                break;
            }
            case ExtenderBorderEnum.Right:
            {
                RectTransform rectTransform2 = ExtenderComponent.rectTransform;
                Vector2 vector = new Vector2(1f, 0.5f);
                ExtenderComponent.rectTransform.anchorMax = vector;
                rectTransform2.anchorMin = vector;
                ExtenderComponent.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                break;
            }
            case ExtenderBorderEnum.Top:
            {
                RectTransform rectTransform = ExtenderComponent.rectTransform;
                Vector2 vector = new Vector2(0.5f, 1f);
                ExtenderComponent.rectTransform.anchorMax = vector;
                rectTransform.anchorMin = vector;
                ExtenderComponent.rectTransform.rotation = Quaternion.Euler(0f, 0f, 180f);
                break;
            }
            }
            if (ExtenderComponent.enabled && !ExtenderBorderInfo[(int)ExtenderDock].Enabled)
            {
                ExtenderComponent.enabled = false;
            }
            else if (!ExtenderComponent.enabled && ExtenderBorderInfo[(int)ExtenderDock].Enabled)
            {
                ExtenderComponent.enabled = true;
            }
        }
    }

    public void UpdateExtenderPosition() { }

    private void BindExtenderToClosestBorder(Camera camera)
    {
        Vector3 position = camera.transform.position;
        float sqrMagnitude = (anchor.transform.position - (position + camera.transform.up)).sqrMagnitude;
        float sqrMagnitude2 = (anchor.transform.position - (position - camera.transform.up)).sqrMagnitude;
        float num;
        ExtenderBorderEnum value;
        if (sqrMagnitude < sqrMagnitude2)
        {
            num = sqrMagnitude;
            value = ExtenderBorderEnum.Top;
        }
        else
        {
            num = sqrMagnitude2;
            value = ExtenderBorderEnum.Bottom;
        }
        float sqrMagnitude3 = (anchor.transform.position - (position + camera.transform.right)).sqrMagnitude;
        float sqrMagnitude4 = (anchor.transform.position - (position - camera.transform.right)).sqrMagnitude;
        float num2;
        ExtenderBorderEnum value2;
        if (sqrMagnitude3 < sqrMagnitude4)
        {
            num2 = sqrMagnitude3;
            value2 = ExtenderBorderEnum.Right;
        }
        else
        {
            num2 = sqrMagnitude4;
            value2 = ExtenderBorderEnum.Left;
        }
        if (num2 < num)
        {
            BindExtenderDock(value2);
        }
        else
        {
            BindExtenderDock(value);
        }
    }

    private void SetExtenderAnchorPosToBorder(ExtenderBorderInfo info)
    {
        switch (ExtenderDock)
        {
        case ExtenderBorderEnum.Bottom:
            ExtenderComponent.rectTransform.anchoredPosition = new Vector3(ExtenderComponent.rectTransform.anchoredPosition.x, info.Margin, 0f);
            break;
        case ExtenderBorderEnum.Left:
            ExtenderComponent.rectTransform.anchoredPosition = new Vector3(info.Margin, ExtenderComponent.rectTransform.anchoredPosition.y, 0f);
            break;
        case ExtenderBorderEnum.Right:
            ExtenderComponent.rectTransform.anchoredPosition = new Vector3(0f - info.Margin, ExtenderComponent.rectTransform.anchoredPosition.y, 0f);
            break;
        case ExtenderBorderEnum.Top:
            ExtenderComponent.rectTransform.anchoredPosition = new Vector3(ExtenderComponent.rectTransform.anchoredPosition.x, 0f - info.Margin, 0f);
            break;
        }
    }

    public void CalculateExtenderBorderVertices(ExtenderBorderInfo info, ref Vector3 v1, ref Vector3 v2) { }
}
