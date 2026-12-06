using System;
using UnityEngine;

namespace WorldObjectInteractionSystem.UseSystem
{
    public class RewardedAdDisplayObject : MonoBehaviour
    {
        public RewardedAdDisplayObject() { }

        public void Destroy() { }

        public void SetScale(Vector3 size)
        {
            transform.localScale = size;
        }
    }
}
