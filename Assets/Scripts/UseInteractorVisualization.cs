using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class UseInteractorVisualization : MonoBehaviour
{
    private readonly List<UseRequirement> useRequirements = new List<UseRequirement>();
    private Vector3 pivot = new Vector3(0f, 2.5f, 0f);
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

    public void Initialize(float yOffset, MVWorldObjectClient wo)
    {
        this.wo = wo;
        pivot.y = yOffset;
        CalculateSpacing();
        CalculateScale();
        enabled = false;
    }

    private void SetupCulling()
    {
        cullingSubscriberBase = new CullingSubscriberBase(OnStateChanged);
        cullingSubscriberBase.Radius = 2f;
        cullingSubscriberBase.DistanceBandIndex = 1;
        wo.PositionChanged = (UnityAction<MVWorldObjectClient, PositionChangedEventArgs>)Delegate.Combine(wo.PositionChanged, new UnityAction<MVWorldObjectClient, PositionChangedEventArgs>(OnPositionChanged));
        UpdatePosition(wo.WorldPosition);
    }

    private void ChangeUseRequirements(Func<UseRequirement, bool> includeUseRequirementInUpdate, Func<UseRequirement, bool> updateRequirement)
    {
        foreach (UseRequirement useRequirement in useRequirements)
        {
            if (includeUseRequirementInUpdate(useRequirement))
            {
                updateRequirement(useRequirement);
            }
        }
    }

    private static bool UseRequirementActive(UseRequirement useRequirement)
    {
        return useRequirement.IsActive();
    }

    private static bool SetUseRequirementActive(UseRequirement useRequirement, bool b)
    {
        useRequirement.GameObject.SetActive(b);
        return true;
    }

    private void OnStateChanged(CullingGroupEvent cullingGroupEvent)
    {
        bool visibility = CullingApiWrapper.Visible(cullingGroupEvent, cullingSubscriberBase.DistanceBandIndex);
        ChangeUseRequirements(UseRequirementActive, (UseRequirement useRequirement) => SetUseRequirementActive(useRequirement, visibility));
        enabled = visibility;
    }

    private void OnPositionChanged(MVWorldObjectClient arg0, PositionChangedEventArgs positionChangedEventArgs)
    {
        UpdatePosition(positionChangedEventArgs.NewPos);
    }

    private void UpdatePosition(Vector3 pos)
    {
        if (cullingSubscriberBase != null)
        {
            cullingSubscriberBase.Position = pos + pivot;
        }
    }

    private void OnDestroy()
    {
        RemoveCulling();
    }

    private void RemoveCulling()
    {
        if (cullingSubscriberBase != null)
        {
            if (wo != null)
            {
                wo.PositionChanged = (UnityAction<MVWorldObjectClient, PositionChangedEventArgs>)Delegate.Remove(wo.PositionChanged, new UnityAction<MVWorldObjectClient, PositionChangedEventArgs>(OnPositionChanged));
            }
            cullingSubscriberBase.Destroy();
            cullingSubscriberBase = null;
        }
        enabled = false;
    }

    private void CalculateSpacing()
    {
        active = 0;
        dist = BaseDist;
        foreach (UseRequirement useRequirement in useRequirements)
        {
            if (useRequirement.IsActive())
            {
                active++;
            }
        }
        if (active == 1)
        {
            dist = 0.01f;
        }
        if (active != 0)
        {
            spacing = 360 / active;
        }
        HasUseRequirements = active != 0;
        float num = 0f;
        foreach (UseRequirement useRequirement2 in useRequirements)
        {
            if (useRequirement2.IsActive())
            {
                useRequirement2.CalculatePosAroundPivot(pivot, num, dist);
                num += spacing;
            }
        }
        CheckCullingSetup();
        enabled = HasUseRequirements;
    }

    private void CalculateScale()
    {
        scale = Mathf.Lerp(1f, 3f, Mathf.InverseLerp(10f, 30f, MainCameraManager.DistanceToAvatarBase));
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, Time.deltaTime * 20f);
        ChangeLOD((transform.position - MVGameControllerBase.SpawnRoleDataMediatorLocal.Position).magnitude);
        if (!hasInputBlockingRequirement)
        {
            return;
        }
        foreach (UseRequirement useRequirement in useRequirements)
        {
            if (useRequirement.IsInputBlockingNow)
            {
                MVInputWrapper.SuppressAllInput();
                break;
            }
        }
    }

    private void ChangeLOD(float distance)
    {
        if (distance < 25f)
        {
            if (!visible)
            {
                Show();
            }
        }
        else if (visible)
        {
            Hide();
        }
    }

    private static bool SetUseRequirementScale(UseRequirement useRequirement, Vector3 scale)
    {
        useRequirement.SetScale(scale);
        return true;
    }

    private void SetActiveScale(float t)
    {
        Vector3 activeScale = new Vector3(t, t, t);
        ChangeUseRequirements(UseRequirementActive, (UseRequirement useRequirement) => SetUseRequirementScale(useRequirement, activeScale));
    }

    public void Show()
    {
        StopAllCoroutines();
        StartCoroutine(pTween.To(ScaleTime, 0f, scale, SetActiveScale));
        visible = true;
    }

    public void Hide()
    {
        StopAllCoroutines();
        StartCoroutine(pTween.To(ScaleTime, scale, 0f, SetActiveScale));
        visible = false;
    }

    public void Disable()
    {
        ChangeUseRequirements((UseRequirement useRequirement) => true, (UseRequirement useRequirement) => SetUseRequirementActive(useRequirement, b: false));
    }

    private void OnDisable()
    {
        ChangeUseRequirements(UseRequirementActive, (UseRequirement useRequirement) => SetUseRequirementScale(useRequirement, Vector3.zero));
    }

    private void OnEnable()
    {
        ChangeUseRequirements(UseRequirementActive, (UseRequirement useRequirement) => SetUseRequirementScale(useRequirement, Vector3.zero));
        Show();
    }

    public void UpdateData(Dictionary<object, object> data, int ownerID)
    {
        ChangeUseRequirements((UseRequirement useRequirement) => true, (UseRequirement useRequirement) =>
        {
            useRequirement.OnDataUpdate(data, ownerID);
            return true;
        });
        CalculateSpacing();
    }

    private void CheckCullingSetup()
    {
        if (HasUseRequirements && cullingSubscriberBase == null)
        {
            SetupCulling();
        }
        if (!HasUseRequirements)
        {
            RemoveCulling();
        }
    }

    public void AddUseRequirement(UseRequirement useRequirement)
    {
        useRequirements.Add(useRequirement);
        hasInputBlockingRequirement = hasInputBlockingRequirement || useRequirement.IsInputBlocking;
        CalculateSpacing();
    }

    public UseGUIResult EvaluateUsability()
    {
        if (useRequirements.Count == 0)
        {
            return UseGUIResult.NoCost;
        }
        UseGUIResult useGUIResult = 0;
        foreach (UseRequirement useRequirement in useRequirements)
        {
            useGUIResult |= useRequirement.GetCanUseGUIResult();
        }
        return useGUIResult;
    }

    public ShowUseOption GetShowOptions()
    {
        ShowUseOption showUseOption = ShowUseOption.Normal;
        foreach (UseRequirement useRequirement in useRequirements)
        {
            showUseOption |= useRequirement.GetShowOption();
        }
        return showUseOption;
    }

    public void PayUseCost()
    {
        ChangeUseRequirements((UseRequirement useRequirement) => true, (UseRequirement useRequirement) =>
        {
            useRequirement.PayUseCost();
            return true;
        });
    }

    public void DestroyRequirementObjects(Dictionary<object, object> data)
    {
        ChangeUseRequirements((UseRequirement useRequirement) => true, (UseRequirement useRequirement) =>
        {
            useRequirement.DestroyRequirement(data);
            return true;
        });
    }
}
