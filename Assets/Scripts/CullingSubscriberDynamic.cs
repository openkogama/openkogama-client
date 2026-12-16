using System;
using UnityEngine;

public class CullingSubscriberDynamic : IUpdatecontrollerSubscriberUpdate, ICullingSubscriber
{
    private readonly int cullingBandIndex;
    private int overrideDistanceBandIndex = -1;
    private readonly bool keepRootAlive;
    private readonly GameObject root;
    private readonly GameObject[] cullingGroup;
    private readonly Transform rootTransform;

    public int CullingIndex { get; set; }

    public CullingSubscriberDynamic(float radius, int cullingBandIndex, GameObject root, GameObject[] cullingGroup = null, bool keepRootAlive = false)
    {
        this.cullingBandIndex = cullingBandIndex;
        this.keepRootAlive = keepRootAlive;
        this.root = root;
        this.cullingGroup = cullingGroup;
        rootTransform = root.transform;
        CullingApiWrapper.Subscribe(this);
        CullingApiWrapper.spheres[CullingIndex].position = rootTransform.position;
        CullingApiWrapper.spheres[CullingIndex].radius = radius;
        UpdateController.AddUpdateObject(this, UpdatePriority.UPDATEBUCKET_STANDARD);
    }

    public void OnStateChanged(CullingGroupEvent cullingGroupEvent)
    {
        bool flag = CullingApiWrapper.Visible(cullingGroupEvent, cullingBandIndex);
        if (overrideDistanceBandIndex != -1 && cullingGroupEvent.currentDistance <= overrideDistanceBandIndex)
        {
            flag = true;
        }
        SetStateRoot(flag);
        SetStateCullingGroupUpdate(flag);
    }

    private void SetStateRoot(bool visible)
    {
        if (!keepRootAlive)
        {
            root.SetActive(visible);
        }
    }

    private void SetStateCullingGroupUpdate(bool visible)
    {
        if (cullingGroup == null)
        {
            return;
        }
        GameObject[] array = cullingGroup;
        foreach (GameObject gameObject in array)
        {
            if (gameObject != null)
            {
                gameObject.SetActive(visible);
            }
        }
    }

    public void UpdateControllerUpdate()
    {
        CullingApiWrapper.spheres[CullingIndex].position = rootTransform.position;
    }

    public void SetCullingRadius(float radius)
    {
        CullingApiWrapper.spheres[CullingIndex].radius = radius;
    }

    public void UpdateControllerFixedUpdate()
    {
    }

    public void Destroy()
    {
        CullingApiWrapper.UnSubscribe(this);
        UpdateController.RemoveUpdateObject(this);
    }
}
