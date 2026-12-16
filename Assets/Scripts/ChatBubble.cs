using System;
using System.Collections;
using System.Collections.Generic;
using MV.Common;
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

    public RectTransform RectTransform
    {
        get
        {
            if (!_rectTransform)
            {
                _rectTransform = GetComponent<RectTransform>();
            }
            return _rectTransform;
        }
    }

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

    public void SetSenderName(string name)
    {
        UnityEngine.Random.InitState(name.GetHashCode());
        NameContainer.color = Color.HSVToRGB(UnityEngine.Random.Range(0f, 1f), 0.176f, 1f);
        NameValue.text = name;
    }

    public bool BindMessageValue(string value)
    {
        if (isActive)
        {
            if (value.Length > 150)
            {
                value = value.Substring(0, 150) + "...";
            }
            MessageValue = value;
            if (!MessageComponent)
            {
                return false;
            }
            SetupMessageComponent(value);
            SetupActivationAnimation(activationValue: true);
            if (AutoSize)
            {
                PerformAutoSize();
            }
            if (anchor != null)
            {
                NameContainer.gameObject.SetActive(NameValue.text != "");
                anchor.SkipInterpolation();
                anchor.UpdateAttachedBubblePosition();
            }
            return true;
        }
        return false;
    }

    private void SetupMessageComponent(string value)
    {
        if (PopUpSound.isActiveAndEnabled)
        {
            PopUpSound.pitch = UnityEngine.Random.Range(0.95f, 1.05f);
            PopUpSound.Play();
        }
        MessageComponent.text = value;
    }

    private void SetupActivationAnimation(bool activationValue)
    {
        targetActivation = activationValue;
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
            animationCoroutine = null;
        }
        animationCoroutine = UpdateAnimationCoroutine();
        StartCoroutine(animationCoroutine);
    }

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

    private void SetAlpha(float alpha)
    {
        CanvasGroup.alpha = alpha;
    }

    private float GetDistanceAlpha()
    {
        if (MVGameControllerBase.IsAlive && MVGameControllerBase.LocalPlayer.PlayerState == PlayerGameState.Normal && anchor != null)
        {
            float magnitude = (anchor.transform.position - MVGameControllerBase.SpawnRoleDataMediatorLocal.Position).magnitude;
            if (magnitude <= 60f)
            {
                return 1f;
            }
            return (80f - magnitude) / 20f;
        }
        return 0f;
    }

    private IEnumerator UpdateAnimationCoroutine()
    {
        float startYPosition = (targetActivation ? (AnimationContainer.anchoredPosition.y - 25f) : AnimationContainer.anchoredPosition.y);
        float targetYPosition = (targetActivation ? 0f : (-25f));
        float animationTime = Mathf.Clamp01(Mathf.Abs(targetYPosition - startYPosition) / 25f) * 0.25f;
        float currentTime = 0f;
        while (currentTime < animationTime)
        {
            UpdateAnimationState(currentTime, animationTime, startYPosition, targetYPosition);
            currentTime += Time.deltaTime;
            yield return null;
        }
        if (targetActivation)
        {
            currentTime = 0f;
            float showingTime = (float)MessageValue.Length / 30f + 5f;
            while (currentTime < showingTime)
            {
                CanvasGroup.alpha = GetDistanceAlpha();
                currentTime += Time.deltaTime;
                yield return null;
            }
            targetActivation = false;
            startYPosition = AnimationContainer.anchoredPosition.y;
            targetYPosition = -25f;
            animationTime = Mathf.Abs(targetYPosition - startYPosition) / 25f * 0.25f;
            currentTime = 0f;
            while (currentTime < animationTime)
            {
                UpdateAnimationState(currentTime, animationTime, startYPosition, targetYPosition);
                currentTime += Time.deltaTime;
                yield return null;
            }
            CanvasGroup.alpha = 0f;
        }
    }

    private void UpdateAnimationState(float currentTime, float animationTime, float startYPosition, float targetYPosition)
    {
        float t = Mathf.Clamp01(currentTime / animationTime);
        AnimationContainer.anchoredPosition = new Vector2(AnimationContainer.anchoredPosition.x, Mathf.SmoothStep(startYPosition, targetYPosition, t));
        float from = (targetActivation ? 0f : 1f);
        float to = (targetActivation ? 1f : 0f);
        SetAlpha(GetDistanceAlpha() * Mathf.SmoothStep(from, to, t));
    }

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

    private bool PerformAutoHeight()
    {
        float num = Mathf.Max(MessageMinimumSize.x, Mathf.Min(MessageWrapWidth, LayoutUtility.GetPreferredWidth(MessageComponent.rectTransform)));
        float height = MessageComponent.rectTransform.rect.height;
        float b = ((num >= MessageWrapWidth) ? LayoutUtility.GetPreferredHeight(MessageComponent.rectTransform) : MessageMinimumSize.y);
        float num2 = Mathf.Max(MessageMinimumSize.y, b);
        if (height == num2)
        {
            return false;
        }
        RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, RectTransform.rect.height + (num2 - height));
        return true;
    }

    private bool PerformAutoWidth()
    {
        float width = MessageComponent.rectTransform.rect.width;
        float num = Mathf.Max(MessageMinimumSize.x, Mathf.Min(MessageWrapWidth, LayoutUtility.GetPreferredWidth(MessageComponent.rectTransform)));
        if (width == num)
        {
            return false;
        }
        RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, RectTransform.rect.width + (num - width));
        return true;
    }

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

    public void UpdateExtenderPosition()
    {
        if (!ExtenderComponent)
        {
            return;
        }
        Camera main = Camera.main;
        if (main != null && anchor != null)
        {
            Vector3 vector = main.WorldToViewportPoint(anchor.transform.position);
            if (!(vector.z > 0f) || !(vector.x > 0f) || !(vector.x < 1f) || !(vector.y > 0f) || !(vector.y < 1f))
            {
                BindExtenderToClosestBorder(main);
            }
            else
            {
                BindExtenderDock(ExtenderBorderEnum.Bottom);
            }
        }
        Vector3 v = Vector3.zero;
        Vector3 v2 = Vector3.zero;
        ExtenderBorderInfo extenderBorderInfo = ExtenderBorderInfo[(int)ExtenderDock];
        CalculateExtenderBorderVertices(extenderBorderInfo, ref v, ref v2);
        switch (ExtenderDock)
        {
        case ExtenderBorderEnum.Bottom:
            ExtenderComponent.rectTransform.anchoredPosition = new Vector2(0f, extenderBorderInfo.Margin);
            break;
        case ExtenderBorderEnum.Left:
            ExtenderComponent.rectTransform.anchoredPosition = new Vector2(extenderBorderInfo.Margin, 0f);
            break;
        case ExtenderBorderEnum.Right:
            ExtenderComponent.rectTransform.anchoredPosition = new Vector2(0f - extenderBorderInfo.Margin, 0f);
            break;
        case ExtenderBorderEnum.Top:
            ExtenderComponent.rectTransform.anchoredPosition = new Vector2(0f, 0f - extenderBorderInfo.Margin);
            break;
        }
    }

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

    public void CalculateExtenderBorderVertices(ExtenderBorderInfo info, ref Vector3 v1, ref Vector3 v2)
    {
        v1.z = (v2.z = RectTransform.localPosition.z);
        Vector2 vector = RectTransform.sizeDelta / 2f;
        switch (info.Border)
        {
        case ExtenderBorderEnum.Bottom:
            v1.x = 0f - vector.x + info.CutoffNear;
            v2.x = vector.x - info.CutoffFar;
            v1.y = (v2.y = 0f - vector.y + info.Margin);
            break;
        case ExtenderBorderEnum.Left:
            v1.y = 0f - vector.y + info.CutoffNear;
            v2.y = vector.y - info.CutoffFar;
            v1.x = (v2.x = 0f - vector.x + info.Margin);
            break;
        case ExtenderBorderEnum.Right:
            v1.y = 0f - vector.y + info.CutoffNear;
            v2.y = vector.y - info.CutoffFar;
            v1.x = (v2.x = vector.x - info.Margin);
            break;
        case ExtenderBorderEnum.Top:
            v1.x = 0f - vector.x + info.CutoffNear;
            v2.x = vector.x - info.CutoffFar;
            v1.y = (v2.y = vector.y - info.Margin);
            break;
        }
    }
}
