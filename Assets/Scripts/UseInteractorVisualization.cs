using System;
using System.Collections.Generic;
using UnityEngine;

public class UseInteractorVisualization : MonoBehaviour
{
    private readonly List<UseRequirement> useRequirements = new List<UseRequirement>();
    private Vector3 pivot;
    private const float BaseDist = 1.3f;
    private float dist = 0.01f;
    private float spacing = 120f;
    private float scale = 1f;
    private int active;
    private CullingSubscriberBase cullingSubscriberBase;
    private bool hasInputBlockingRequirement;
    private bool visible;
    private const float ScaleTime = 1f;
    private MVWorldObjectClient wo;

    public bool HasUseRequirements { get; private set; }

    public UseInteractorVisualization() { }

    public void Initialize(float yOffset, MVWorldObjectClient wo) { }
    private void SetupCulling() { }
    private void ChangeUseRequirements(Func<UseRequirement, bool> includeUseRequirementInUpdate, Func<UseRequirement, bool> updateRequirement) { }

    private static bool UseRequirementActive(UseRequirement useRequirement)
    {
        return useRequirement.IsActive();
    }

    private static bool SetUseRequirementActive(UseRequirement useRequirement, bool b)
    {
        useRequirement.GameObject.SetActive(b);
        return true;
    }

    private void OnStateChanged(CullingGroupEvent cullingGroupEvent) { }

    private void OnPositionChanged(MVWorldObjectClient arg0, PositionChangedEventArgs positionChangedEventArgs)
    {
        UpdatePosition(positionChangedEventArgs.NewPos);
    }

    private void UpdatePosition(Vector3 pos) { }
    private void OnDestroy() { }
    private void RemoveCulling() { }
    private void CalculateSpacing() { }
    private void CalculateScale() { }
    private void Update() { }
    private void ChangeLOD(float distance) { }
    private static bool SetUseRequirementScale(UseRequirement useRequirement, Vector3 scale) { return default; }
    public void Show() { }
    public void Hide() { }
    public void Disable() { }
    private void OnDisable() { }
    private void OnEnable() { }
    public void UpdateData(Dictionary<object, object> data, int ownerID) { }
    private void CheckCullingSetup() { }
    public void AddUseRequirement(UseRequirement useRequirement) { }
    public UseGUIResult EvaluateUsability() { return default; }
    public ShowUseOption GetShowOptions() { return default; }
    public void PayUseCost() { }
    public void DestroyRequirementObjects(Dictionary<object, object> data) { }
}
