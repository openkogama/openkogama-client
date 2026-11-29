using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AvatarAccessoryPreviewer : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerClickHandler
{
    [SerializeField]
    private AvatarPreviewer previewer;
    [SerializeField]
    private RawImage toImage;
    [SerializeField]
    private int previewDimensionsX;
    [SerializeField]
    private int previewDimensionsY;
    [SerializeField]
    private float rotationSensitivity;
    [SerializeField]
    private float zoomSpeed;
    [SerializeField]
    private GameObject dropShadowPlane;
    private float currentRotationSpeed;
    private Transform avatarResetToTransform;
    private AvatarPreviewer toPreviewer;
    private const string mouseX = "Mouse X";
    private const string mouseY = "Mouse Y";
    private bool imagesReady;
    private int currentAnimation;
    private List<string> animations;
    private MVBody avatarBody;
    private GameObject bodyClone;
    private Animation goAnimation;
    private ActivateOnAnimationBase[] OnAnimationActivators;
    private const float animationLoopTimes = 3f;
    private float startFov;
    private bool pickedAccessory;

    public AvatarAccessoryPreviewer() { }

    public void SetupPreviewer(MVBody avatarBody) { }
    public void ResetPreviewTransform() { }
    private bool PickAccessory(Ray ray, out GameObject gameObject, out UnityEngine.RaycastHit raycastHit) { gameObject = default; raycastHit = default; return default; }
    private void Start() { }
    private void Update() { }
    private void OnDestroy() { }
    public void OnDrag(PointerEventData data) { }
    public void OnPointerDown(PointerEventData eventData) { }
    public void OnPointerClick(PointerEventData eventData) { }
    public void ChangeAnimation() { }
    public void OnRestartAnimation() { }
    private void PlayAnimation() { }
    private void PlayAnimation(string animationName) { }
    private IEnumerator AnimationEndTrack(float resetDelay) { return default; }
    private void RemoveSkinnedMeshOptimizers() { }
}
