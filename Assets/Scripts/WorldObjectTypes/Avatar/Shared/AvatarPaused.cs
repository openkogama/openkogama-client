using System;
using UnityEngine;

namespace WorldObjectTypes.Avatar.Shared
{
    public class AvatarPaused : MonoBehaviour
    {
        [SerializeField]
        private ParticleSystem avatarParticleSystem;
        private int ownerActorNr;
        private bool delayedPlay;

        public AvatarPaused() { }

        public void Init(int ownerActorNr) { }
        private void OnPause() { }
        private void OnResume() { }
        private void OnDestroy() { }
        private void Update() { }
    }
}
