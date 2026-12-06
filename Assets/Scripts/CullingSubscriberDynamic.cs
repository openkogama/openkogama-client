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

    public CullingSubscriberDynamic(float radius, int cullingBandIndex, GameObject root, GameObject[] cullingGroup = null, bool keepRootAlive = false) { }

    public void OnStateChanged(CullingGroupEvent cullingGroupEvent)
    {
        bool active = CullingApiWrapper.Visible(cullingGroupEvent, cullingBandIndex);
        if (overrideDistanceBandIndex != -1 && cullingGroupEvent.currentDistance <= overrideDistanceBandIndex)
        {
            active = true;
        }
        root.SetActive(active);
        if (children != null)
        {
            GameObject[] array = children;
            foreach (GameObject gameObject in array)
            {
                gameObject.SetActive(active);
            }
        }
    }

    private void SetStateRoot(bool visible) { }
    private void SetStateCullingGroupUpdate(bool visible) { }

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
