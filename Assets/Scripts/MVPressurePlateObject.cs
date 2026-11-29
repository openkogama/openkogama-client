using System;
using UnityEngine;

public class MVPressurePlateObject : ObjectPrefab
{
    [SerializeField]
    private TriggerBoxEvents triggerBoxEvents;
    [SerializeField]
    private Transform plateModelTransform;
    [SerializeField]
    private PressurePlateTintObject tintObject;
    [SerializeField]
    private GameObject plateLogicModel;
    public GameObject useInteractionRotator;

    public TriggerBoxEvents TriggerBoxEvents { get => default; }
    public GameObject TriggerBoxLogic { get => default; }
    public Transform PlateModelTranform { get => default; }
    public PressurePlateTintObject TintObject { get => default; }

    public MVPressurePlateObject() { }

    protected override void OnValidate() { }
}
