using System;
using UnityEngine;

public class CollectTheItemObject : ObjectPrefab
{
    [SerializeField]
    private Collider editCollider;
    [SerializeField]
    private RotateLocal rotator;
    [SerializeField]
    private GameObject visualObject;
    [SerializeField]
    private GameObject cullingObject;
    [SerializeField]
    private TriggerBoxEvents triggerBoxEvents;
    [SerializeField]
    private GreyOutObjectScript greyOutObject;
    [SerializeField]
    private GreyOutObjectScript greyOutScriptEditMode;
    [SerializeField]
    private CollectTheItemBlinker blinker;
    private const float timeBeforeBlink = 3f;
    private float fadeTimer;

    public Collider EditCollider { get => default; }
    public GameObject VisualObject { get => default; }
    public GameObject CullingObject { get => default; }
    public TriggerBoxEvents TriggerBoxEvents { get => default; }
    public RotateLocal RotateLocal { get => default; }
    public GreyOutObjectScript GreyOutObject { get => default; }
    public GreyOutObjectScript GreyOutScriptEditMode { get => default; }
    public CollectTheItemBlinker Blinker { get => default; }
    public bool EnableFading { get => default; set { } }

    public CollectTheItemObject() { }

    private void Update() { }
    private bool ShouldDoBlinking() { return default; }
    public void InitializeGreyOutScript() { }
    protected override void OnValidate() { }
}
