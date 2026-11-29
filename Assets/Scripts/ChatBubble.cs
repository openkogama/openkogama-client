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
    public Vector2 MessageMinimumSize;
    [Tooltip("Maximum width before wrapping.")]
    public float MessageWrapWidth;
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
    private bool isActive;
    private RectTransform _rectTransform;
    private ChatAnchor anchor;
    private IEnumerator animationCoroutine;
    private bool targetActivation;

    public bool IsActive { get => default; }
    public ChatAnchor Anchor { set { } }
    public RectTransform RectTransform { get => default; }

    public ChatBubble() { }

    private void Awake() { }
    private void OnEnable() { }
    private void OnDisable() { }
    private void Update() { }
    public void SetSenderName(string name) { }
    public bool BindMessageValue(string value) { return default; }
    private void SetupMessageComponent(string value) { }
    private void SetupActivationAnimation(bool activationValue) { }
    public bool BindExtenderDock(ExtenderBorderEnum value) { return default; }
    public void HideBubble() { }
    private void SetAlpha(float alpha) { }
    private float GetDistanceAlpha() { return default; }
    private IEnumerator UpdateAnimationCoroutine() { return default; }
    private void UpdateAnimationState(float currentTime, float animationTime, float startYPosition, float targetYPosition) { }
    public Vector2 PerformManualSize(string value) { return default; }
    public void PerformAutoSize() { }
    private bool PerformAutoHeight() { return default; }
    private bool PerformAutoWidth() { return default; }
    public void PerformExtenderSnap() { }
    public void UpdateExtenderPosition() { }
    private void BindExtenderToClosestBorder(Camera camera) { }
    private void SetExtenderAnchorPosToBorder(ExtenderBorderInfo info) { }
    public void CalculateExtenderBorderVertices(ExtenderBorderInfo info, ref Vector3 v1, ref Vector3 v2) { }
}
