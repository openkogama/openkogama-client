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
                AttachedBubble.HideBubble();
            }
            else if (snapTracking)
            {
                snapTracking = false;
            }
        }
    }

    public bool BindAttachedBubble(ChatBubble value, string ownerName)
    {
        if (AttachedBubble != value)
        {
            AttachedBubble = value;
            OwnerName = ownerName;
            AttachedBubble.Anchor = this;
            snapTracking = true;
            return true;
        }
        return false;
    }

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
            position.z = AttachedBubble.RectTransform.position.z;
            position = HandleOffScreenChatBubble(mainCamera, position);
            InterpolateToNewBubblePosition(position);
        }
    }

    private Vector3 HandleOffScreenChatBubble(Camera camera, Vector3 adjustedPosition)
    {
        float num = AttachedBubble.RectTransform.rect.width * AttachedBubble.RectTransform.lossyScale.x * AttachedBubble.RectTransform.pivot.x + 40f;
        float num2 = (float)camera.pixelWidth - AttachedBubble.RectTransform.rect.width * AttachedBubble.RectTransform.lossyScale.x * (1f - AttachedBubble.RectTransform.pivot.x) - 40f;
        float num3 = AttachedBubble.RectTransform.rect.height * AttachedBubble.RectTransform.lossyScale.y * AttachedBubble.RectTransform.pivot.y + 40f;
        float num4 = (float)camera.pixelHeight - AttachedBubble.RectTransform.rect.height * AttachedBubble.RectTransform.lossyScale.y * (1f - AttachedBubble.RectTransform.pivot.y) - 40f;
        if (KeepInView)
        {
            adjustedPosition.x = Mathf.Clamp(adjustedPosition.x, num, num2);
            adjustedPosition.y = Mathf.Clamp(adjustedPosition.y, num3, num4);
        }
        Vector3 vector = camera.WorldToViewportPoint(transform.position);
        if (!(vector.z > 0f) || !(vector.x > 0f) || !(vector.x < 1f) || !(vector.y > 0f) || !(vector.y < 1f))
        {
            switch (AttachedBubble.ExtenderDock)
            {
            case ExtenderBorderEnum.Bottom:
                adjustedPosition.y = num3;
                break;
            case ExtenderBorderEnum.Left:
                adjustedPosition.x = num;
                break;
            case ExtenderBorderEnum.Right:
                adjustedPosition.x = num2;
                break;
            case ExtenderBorderEnum.Top:
                adjustedPosition.y = num4;
                break;
            }
        }
        return adjustedPosition;
    }

    private void InterpolateToNewBubblePosition(Vector3 adjustedPosition)
    {
        previousAdjustedPosition.z = adjustedPosition.z;
        if (adjustedPosition != previousAdjustedPosition)
        {
            currentInterpolationProgress = 0f;
        }
        currentInterpolationProgress += Time.deltaTime * TrackingSpeed;
        AttachedBubble.RectTransform.position = Vector3.Lerp(AttachedBubble.RectTransform.position, adjustedPosition, (!snapTracking) ? currentInterpolationProgress : 1f);
        AttachedBubble.RectTransform.rotation = AttachedBubble.RectTransform.rotation;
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
