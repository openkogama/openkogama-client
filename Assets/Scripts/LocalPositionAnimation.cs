using System;
using UnityEngine;

public class LocalPositionAnimation : MonoBehaviour
{
    [SerializeField]
    private Vector3 deltaMovement;
    [Range(0.001f, 10f)]
    [SerializeField]
    private float animationTime;
    private Vector3 startPos;
    private Vector3 endPos;
    private float animatedTime;

    public LocalPositionAnimation() { }

    private void Awake()
    {
        startPos = transform.localPosition;
        endPos = startPos + deltaMovement;
        animatedTime = 0f;
    }

    private void Update()
    {
        animatedTime = (animatedTime + Time.deltaTime) % animationTime;
        transform.localPosition = Vector3.Lerp(startPos, endPos, (Mathf.Sin(animatedTime / animationTime * ((float)Math.PI * 2f)) + 1f) * 0.5f);
    }
}
