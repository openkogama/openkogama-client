using System;
using UnityEngine;

public class MeleeWeaponAnimationEventHandler : MonoBehaviour
{
    public PickupItemMeleeWeapon meleeWeaponItem;
    public Transform target;
    public TrailArc trailArcPrefab;
    private TrailArc arcInstance;

    public MeleeWeaponAnimationEventHandler() { }

    public void MeleeWeaponArcEnd()
    {
        if (arcInstance != null)
        {
            arcInstance.Emit = false;
            arcInstance.transform.parent = null;
        }
    }

    private void MeleeWeaponArcStart()
    {
        arcInstance = Instantiate(trailArcPrefab);
        arcInstance.transform.parent = target;
        arcInstance.transform.localPosition = Vector3.zero;
        arcInstance.transform.localRotation = Quaternion.identity;
        arcInstance.SetTrailColor(meleeWeaponItem.TrailColor);
    }

    private void OnDisable()
    {
        if (arcInstance != null)
        {
            MeleeWeaponArcEnd();
        }
    }
}
