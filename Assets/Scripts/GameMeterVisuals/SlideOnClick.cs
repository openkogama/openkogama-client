using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameMeterVisuals
{
    public class SlideOnClick : GameMeterVisualEffect, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField]
        private Vector3 targetPos;
        [SerializeField]
        private RectTransform rectTransform;
        [SerializeField]
        private float lerpSpeed;
        [SerializeField]
        private float waitBeforeMoveBack;
        [SerializeField]
        private bool ignoreY;
        private bool readyForSlide = true;
        private bool holding;

        public Vector3 StartPos { get; private set; }

        public SlideOnClick() { }

        private void Start()
        {
            StartPos = rectTransform.anchoredPosition;
        }

        public void SetNewStartPosition(Vector3 newPos)
        {
            targetPos = newPos;
        }

        public override void ExecuteEffect()
        {
            if (gameObject.activeInHierarchy && readyForSlide)
            {
                readyForSlide = false;
                StartCoroutine(SlideTowardsPosition());
            }
        }

        private IEnumerator SlideTowardsPosition() { return default; }
        private void LerpToPos(Vector2 from, Vector2 to, float i) { }
        private void OnDisable() { }
        private void SetToPosition(Vector2 pos) { }

        public void OnPointerEnter(PointerEventData eventData)
        {
            holding = true;
            if (readyForSlide)
            {
                readyForSlide = false;
                StartCoroutine(SlideTowardsPosition());
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            holding = false;
        }
    }
}
