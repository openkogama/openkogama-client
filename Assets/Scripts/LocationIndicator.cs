using System.Text;
using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using UnityEngine.UI;

internal class LocationIndicator : MonoBehaviour
{
    private static readonly Vector3 AvatarPosOffset = Vector3.up * 1.5f;
    private const float ZThreshold = 0.75f;
    [SerializeField]
    private LayoutGroup layoutGroup;
    [SerializeField]
    private RectTransform textRectTransform;
    [SerializeField]
    private UnityEngine.UI.Text nameText;
    [SerializeField]
    private UnityEngine.UI.Text ownershipText;
    [SerializeField]
    private UnityEngine.UI.Text distanceText;
    [SerializeField]
    private RectTransform arrow;
    private MVPlayer player;
    private MVWorldObjectClient avatar;
    private RectTransform rectTransform;
    private float width;
    private float height;

    private Vector2 Padding
    {
        get => new Vector2(Screen.height * 0.03f, Screen.height * 0.03f);
    }

    private Vector2 Min => new Vector2(width * 0.5f + Padding.x, Padding.y);

    private Vector2 Max
    {
        get => new Vector2(Screen.width - (width * 0.5f + Padding.x), Screen.height - Padding.y - height);
    }

    public LocationIndicator() { }

    public void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void Initialize(MVPlayer player)
    {
        this.player = player;
        nameText.text = player.UserProfileData.UserName;
    }

    public void SetPermisisons(List<PlanetPermissionType> permissions)
    {
        ownershipText.text = permissions.ToTitle();
    }

    private void SetTextRectSize()
    {
        float num = nameText.fontSize * 0.16f * (1f / nameText.transform.lossyScale.x);
        float num2 = ownershipText.fontSize * 0.16f * (1f / ownershipText.transform.lossyScale.x);
        float num3 = distanceText.fontSize * 0.16f * (1f / distanceText.transform.lossyScale.x);
        float num4 = Mathf.Max(nameText.text.Length * num, ownershipText.text.Length * num2, distanceText.text.Length * num3);
        textRectTransform.sizeDelta = new Vector2(num4, textRectTransform.sizeDelta.y);
        width = Mathf.Max(textRectTransform.lossyScale.x * num4, rectTransform.rect.width * rectTransform.lossyScale.x);
        height = rectTransform.rect.height * rectTransform.lossyScale.x;
    }

    private void Update()
    {
        if (player == null)
        {
            return;
        }
        avatar = MVGameControllerBase.WOCM.GetWorldObjectClient(player.WoId);
        if (avatar == null || !avatar.IsTransformDefined)
        {
            return;
        }
        Vector3 vector = avatar.WorldPosition + AvatarPosOffset;
        float num = Vector3.Distance(vector, MVGameControllerBase.MainCameraManager.MainCamera.transform.position);
        Vector3 avatarScreenPoint = GetAvatarScreenPoint(vector, num);
        if (!SetIndicatorPosition(avatarScreenPoint) && num < 50f)
        {
            SetVisibility(isVisible: false);
            return;
        }
        SetVisibility(isVisible: true);
        SetDistanceText(num);
        SetTextRectSize();
        SetAlignments(avatarScreenPoint);
        SetArrowVisibilityAndRotation(avatarScreenPoint);
    }

    private Vector3 GetAvatarScreenPoint(Vector3 avatarPos, float distance)
    {
        Vector3 vector = MVGameControllerBase.MainCameraManager.MainCamera.WorldToScreenPoint(avatarPos);
        float num = vector.z / distance;
        if (num < 0f)
        {
            vector = FlipScreenPoint(vector);
        }
        if (Mathf.Abs(num) < ZThreshold)
        {
            vector = CompensateSideTargetAccuracy(vector, num);
        }
        return vector;
    }

    private Vector3 FlipScreenPoint(Vector3 screenPoint)
    {
        float num = Screen.width;
        float num2 = Screen.height;
        Vector3 vector = new Vector3(num - screenPoint.x, num2 - screenPoint.y, 0f - screenPoint.z);
        Vector3 normalized = new Vector3(vector.x - num * 0.5f, vector.y - num2 * 0.5f, 0f).normalized;
        return normalized * Mathf.Max(Screen.width, Screen.height) + vector;
    }

    private Vector3 CompensateSideTargetAccuracy(Vector3 screenPoint, float sideMeasurement)
    {
        Vector3 result = screenPoint;
        bool flag = screenPoint.x < 0f || screenPoint.x > Screen.width;
        bool flag2 = screenPoint.y < 0f || screenPoint.y > Screen.height;
        float t = (ZThreshold - Mathf.Abs(sideMeasurement)) / ZThreshold;
        if (flag && (!flag2 || Mathf.Abs(screenPoint.x) > Mathf.Abs(screenPoint.y)))
        {
            result.y = Mathf.Lerp(result.y, Screen.height / 2, t);
        }
        else if (flag2)
        {
            result.x = Mathf.SmoothStep(result.x, Screen.width / 2, t);
        }
        return result;
    }

    private void SetVisibility(bool isVisible)
    {
        arrow.gameObject.SetActive(isVisible);
        textRectTransform.gameObject.SetActive(isVisible);
    }

    private bool SetIndicatorPosition(Vector3 screenPoint)
    {
        Vector2 vector = screenPoint;
        if (vector.x < Min.x)
        {
            vector.x = Padding.x;
        }
        else if (vector.x > Max.x)
        {
            vector.x = Screen.width - Padding.x;
        }
        if (vector.y < Min.y)
        {
            vector.y = Padding.y;
        }
        else if (vector.y > Max.y)
        {
            vector.y = Screen.height - Padding.y;
        }
        rectTransform.transform.position = new Vector3(vector.x, vector.y, screenPoint.z);
        return screenPoint.x < 0f || screenPoint.x > Screen.width || screenPoint.y < 0f || screenPoint.y > Screen.height;
    }

    private void SetArrowVisibilityAndRotation(Vector3 screenPoint)
    {
        if (!(screenPoint.x < Min.x) && !(screenPoint.x > Max.x) && !(screenPoint.y < Min.y) && !(screenPoint.y > Max.y))
        {
            arrow.gameObject.SetActive(value: false);
            return;
        }
        Vector3 normalized = (screenPoint - new Vector3(Screen.width / 2, Screen.height / 2, 0f)).normalized;
        float z = Mathf.Atan2(normalized.y, normalized.x) * 360f / ((float)Math.PI * 2f);
        arrow.rotation = Quaternion.Euler(0f, 0f, z);
    }

    private void SetAlignments(Vector3 screenPoint)
    {
        if (screenPoint.x < Min.x)
        {
            rectTransform.anchorMin = new Vector2(0f, rectTransform.anchorMin.y);
            rectTransform.anchorMax = new Vector2(0f, rectTransform.anchorMax.y);
            rectTransform.pivot = new Vector2(0f, rectTransform.pivot.y);
            textRectTransform.anchorMin = new Vector2(0f, 0.5f);
            textRectTransform.anchorMax = new Vector2(0f, 0.5f);
            textRectTransform.pivot = new Vector2(0f, 0.5f);
            layoutGroup.childAlignment = TextAnchor.MiddleLeft;
            nameText.alignment = TextAnchor.LowerLeft;
            ownershipText.alignment = TextAnchor.MiddleLeft;
            distanceText.alignment = TextAnchor.UpperLeft;
        }
        else if (screenPoint.x > Max.x)
        {
            rectTransform.anchorMin = new Vector2(1f, rectTransform.anchorMin.y);
            rectTransform.anchorMax = new Vector2(1f, rectTransform.anchorMax.y);
            rectTransform.pivot = new Vector2(1f, rectTransform.pivot.y);
            textRectTransform.anchorMin = new Vector2(1f, 0.5f);
            textRectTransform.anchorMax = new Vector2(1f, 0.5f);
            textRectTransform.pivot = new Vector2(1f, 0.5f);
            layoutGroup.childAlignment = TextAnchor.MiddleRight;
            nameText.alignment = TextAnchor.LowerRight;
            ownershipText.alignment = TextAnchor.MiddleRight;
            distanceText.alignment = TextAnchor.UpperRight;
        }
        else
        {
            rectTransform.anchorMin = new Vector2(0.5f, rectTransform.anchorMin.y);
            rectTransform.anchorMax = new Vector2(0.5f, rectTransform.anchorMax.y);
            rectTransform.pivot = new Vector2(0.5f, rectTransform.pivot.y);
            textRectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            textRectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            textRectTransform.pivot = new Vector2(0.5f, 0.5f);
            layoutGroup.childAlignment = TextAnchor.MiddleCenter;
            nameText.alignment = TextAnchor.LowerCenter;
            ownershipText.alignment = TextAnchor.MiddleCenter;
            distanceText.alignment = TextAnchor.UpperCenter;
            SetIndicatorPosition(screenPoint);
        }
        if (screenPoint.y > Max.y)
        {
            rectTransform.anchorMin = new Vector2(rectTransform.anchorMin.x, 1f);
            rectTransform.anchorMax = new Vector2(rectTransform.anchorMax.x, 1f);
            rectTransform.pivot = new Vector2(rectTransform.pivot.x, 1f);
        }
        else
        {
            rectTransform.anchorMin = new Vector2(rectTransform.anchorMin.x, 0f);
            rectTransform.anchorMax = new Vector2(rectTransform.anchorMax.x, 0f);
            rectTransform.pivot = new Vector2(rectTransform.pivot.x, 0f);
        }
        textRectTransform.anchoredPosition = Vector3.zero;
    }

    private void SetDistanceText(float distance)
    {
        string text = string.Format("{0}", Mathf.Floor(distance));
        StringBuilder stringBuilder = new StringBuilder();
        int num = text.Length / 3;
        if (num > 0)
        {
            int num2 = text.Length % 3;
            if (num2 > 0)
            {
                stringBuilder.Append(text.Substring(0, num2));
                stringBuilder.Append(",");
                text = text.Remove(0, num2);
            }
        }
        for (int i = 0; i < num - 1; i++)
        {
            stringBuilder.Append(text.Substring(0, 3));
            stringBuilder.Append(",");
            text = text.Remove(0, 3);
        }
        stringBuilder.Append(text);
        distanceText.text = string.Format("{0} m", stringBuilder);
    }
}
