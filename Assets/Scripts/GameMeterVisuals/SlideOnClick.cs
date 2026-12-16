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

        private IEnumerator SlideTowardsPosition()
        {
            for (float i = 0f; i < 1f; i += Time.deltaTime * lerpSpeed)
            {
                LerpToPos(StartPos, targetPos, i);
                yield return null;
            }
            SetToPosition(targetPos);
            for (float i = 0f; i < waitBeforeMoveBack; i += Time.deltaTime)
            {
                yield return null;
            }
            while (holding)
            {
                yield return null;
            }
            for (float i = 0f; i < 1f; i += Time.deltaTime * lerpSpeed)
            {
                LerpToPos(targetPos, StartPos, i);
                yield return null;
            }
            SetToPosition(StartPos);
            readyForSlide = true;
        }

        private void LerpToPos(Vector2 from, Vector2 to, float i)
        {
            SetToPosition(Vector2.Lerp(from, to, i));
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            readyForSlide = true;
            SetToPosition(StartPos);
        }

        private void SetToPosition(Vector2 pos)
        {
            if (ignoreY)
            {
                pos.y = rectTransform.anchoredPosition.y;
            }
            rectTransform.anchoredPosition = pos;
        }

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
