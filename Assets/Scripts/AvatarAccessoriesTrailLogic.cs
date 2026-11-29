using System;
using UnityEngine;

public class AvatarAccessoriesTrailLogic : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem particles;
    private Vector3 lastPosition;
    private float mininumMovementRequirement;

    public AvatarAccessoriesTrailLogic() { }

    private void Update() { }
}
