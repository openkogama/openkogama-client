using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using UnityEngine.UI;

internal class LocationIndicator : MonoBehaviour
{
    private static readonly Vector3 AvatarPosOffset;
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

    private Vector2 Padding { get => default; }
    private Vector2 Min => new Vector2(width * 0.5f + Padding.x, Padding.y);
    private Vector2 Max { get => default; }

    public LocationIndicator() { }
    static LocationIndicator() { }

    public void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void Initialize(MVPlayer player) { }

    public void SetPermisisons(List<PlanetPermissionType> permissions)
    {
        ownershipText.text = permissions.ToTitle();
    }

    private void SetTextRectSize() { }
    private void Update() { }
    private Vector3 GetAvatarScreenPoint(Vector3 avatarPos, float distance) { return default; }
    private Vector3 FlipScreenPoint(Vector3 screenPoint) { return default; }
    private Vector3 CompensateSideTargetAccuracy(Vector3 screenPoint, float sideMeasurement) { return default; }
    private void SetVisibility(bool isVisible) { }
    private bool SetIndicatorPosition(Vector3 screenPoint) { return default; }
    private void SetArrowVisibilityAndRotation(Vector3 screenPoint) { }
    private void SetAlignments(Vector3 screenPoint) { }
    private void SetDistanceText(float distance) { }
}
