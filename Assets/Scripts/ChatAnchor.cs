using System;
using UnityEngine;
using Object = UnityEngine.Object;

[ExecuteInEditMode]
[RequireComponent(typeof(Transform))]
public class ChatAnchor : MonoBehaviour
{
    private const float screenEdgeOffset = 40f;
    [Tooltip("Chat Bubble that should be anchored at this transform.")]
    public ChatBubble AttachedBubble;
    [Tooltip("Radius in world units from the anchor transform to the bubble's pivot.")]
    public float AttachedRadius = 1f;
    [Range(-180f, 180f)]
    [Tooltip("Angle in degrees around the transform to the bubble's pivot.")]
    public float AttachedAngle = 90f;
    [Tooltip("Smoothing speed as the bubble follows the anchor transform.")]
    public float TrackingSpeed = 15f;
    [Tooltip("True if the bubble should stay within the screen bounds until the anchor position is no longer visible.")]
    public bool KeepInView = true;
    private bool snapTracking;
    private bool inViewport;
    private bool isLocal;
    private Avatar avatar;
    private float currentInterpolationProgress;
    private Vector3 previousAdjustedPosition;

    public string OwnerName { get; private set; }

    public ChatAnchor() { }

    public void Initialize(bool isLocal, Avatar avatar)
    {
        this.isLocal = isLocal;
        this.avatar = avatar;
    }

    private void OnEnable()
    {
        snapTracking = true;
    }

    private void OnValidate()
    {
        if (AttachedRadius < 0f)
        {
            AttachedRadius = 0f;
        }
    }

    private void OnDestroy()
    {
        if (AttachedBubble != null)
        {
            Object.Destroy(AttachedBubble.gameObject);
        }
    }

    private void Update()
    {
        if ((bool)AttachedBubble)
        {
            if (isLocal && avatar.mvAvatar.CurrentPickup != null && avatar.mvAvatar.CurrentPickup.IsInFirstPersonMode)
            {
                AttachedBubble.SetChatBubbleVisibility(shouldBeVisible: false);
            }
            else if (snapTracking)
            {
                snapTracking = false;
            }
        }
    }

    public bool BindAttachedBubble(ChatBubble value, string ownerName) { return default; }

    public void UpdateAttachedBubblePosition()
    {
        if ((bool)AttachedBubble)
        {
            if (!Application.isPlaying)
            {
                snapTracking = true;
            }
            Camera mainCamera = MVGameControllerBase.MainCameraManager.MainCamera;
            Vector3 position = transform.position;
            position = mainCamera.WorldToScreenPoint(position);
            position.z = AttachedBubble.rectTransform.position.z;
            position = HandleOfScreenChatBubble(mainCamera, position);
            InterpolateToNewBubblePosition(position);
        }
    }

    private Vector3 HandleOffScreenChatBubble(Camera camera, Vector3 adjustedPosition) { return default; }

    private void InterpolateToNewBubblePosition(Vector3 adjustedPosition)
    {
        previousAdjustedPosition.z = adjustedPosition.z;
        if (adjustedPosition != previousAdjustedPosition)
        {
            currentInterpolationProgress = 0f;
        }
        currentInterpolationProgress += Time.deltaTime * TrackingSpeed;
        AttachedBubble.rectTransform.position = Vector3.Lerp(AttachedBubble.rectTransform.position, adjustedPosition, (!snapTracking) ? currentInterpolationProgress : 1f);
        AttachedBubble.rectTransform.rotation = AttachedBubble.rectTransform.rotation;
        previousAdjustedPosition = adjustedPosition;
    }

    public void SkipInterpolation()
    {
        snapTracking = true;
    }

    public void HideChatBubble()
    {
        if (AttachedBubble != null)
        {
            AttachedBubble.HideBubble();
        }
    }
}
