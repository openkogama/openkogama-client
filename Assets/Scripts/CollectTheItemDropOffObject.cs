using System;
using UnityEngine;

public class CollectTheItemDropOffObject : ObjectPrefab
{
    [SerializeField]
    private Collider editCollider;
    [SerializeField]
    private GameObject visualObject;
    [SerializeField]
    private TriggerBoxEvents triggerBoxEvents;
    [SerializeField]
    private CollectTheItemBlinker blinker;
    [SerializeField]
    private GameObject cullingObject;
    [SerializeField]
    private GreyOutObjectScript greyout;

    public GameObject CullingObject { get => default; }
    public CollectTheItemBlinker Blinker { get => default; }
    public GameObject VisualObject { get => default; }
    public TriggerBoxEvents TriggerBoxEvents { get => default; }
    public Collider EditCollider { get => default; }
    public GreyOutObjectScript GreyOutScript { get => default; }

    public CollectTheItemDropOffObject() { }

    protected override void OnValidate() { }
}
