using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FirstTimeSystemPopupMovementHeight : MonoBehaviour
{
    [SerializeField]
    private List<ControlImage> controlImages;
    [SerializeField]
    private float fadeDuration;
    [SerializeField]
    private CanvasGroup group;
    [SerializeField]
    private Color deactivated;
    private float currentFade;

    private bool IsFinished { get => default; set { } }

    [Serializable]
    private struct ControlImage
    {
        public KogamaControls key;
        public Image control;
        public GameObject checkMark;
    }

    public FirstTimeSystemPopupMovementHeight() { }

    private void Update() { }
    private void SetControl(KogamaControls control) { }
}
