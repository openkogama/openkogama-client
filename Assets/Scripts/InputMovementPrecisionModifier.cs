using System;
using UnityEngine;
using UnityEngine.Events;

public class InputMovementPrecisionModifier : MonoBehaviour
{
    [SerializeField]
    private AnimationCurve inputMovementModificationCurve;
    private float maxMagnitude;

    public InputMovementPrecisionModifier() { }

    private void Start()
    {
        if (!ResolutionManager.Initialized)
        {
            ResolutionManager.OnReferenceResolution = (UnityAction<Vector2>)Delegate.Combine(ResolutionManager.OnReferenceResolution, new UnityAction<Vector2>(SetReferenceResolution));
        }
        else
        {
            SetReferenceResolution(ResolutionManager.ReferenceResolution);
        }
    }

    private void SetReferenceResolution(Vector2 referenceResolution)
    {
        maxMagnitude = referenceResolution.magnitude * 0.25f;
        ResolutionManager.OnReferenceResolution = (UnityAction<Vector2>)Delegate.Remove(ResolutionManager.OnReferenceResolution, new UnityAction<Vector2>(SetReferenceResolution));
    }

    public Vector3 GetPrecisionInput(Vector3 input)
    {
        float magnitude = input.magnitude;
        if (magnitude < 0.05f)
        {
            return input;
        }
        float num = Mathf.Clamp01(magnitude / maxMagnitude);
        float num2 = inputMovementModificationCurve.Evaluate(num);
        return input * (num2 * (1f / num));
    }
}
