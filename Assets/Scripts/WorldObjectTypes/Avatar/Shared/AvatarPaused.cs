using UnityEngine.Events;
using MV.Common;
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

        public void Init(int ownerActorNr)
        {
            this.ownerActorNr = ownerActorNr;
            MVPlayer playerUnsafe = MVGameControllerBase.Game.MVPlayerContainer.GetPlayerUnsafe(ownerActorNr);
            playerUnsafe.OnPause = (UnityAction)Delegate.Combine(playerUnsafe.OnPause, new UnityAction(OnPause));
            MVPlayer playerUnsafe2 = MVGameControllerBase.Game.MVPlayerContainer.GetPlayerUnsafe(ownerActorNr);
            playerUnsafe2.OnResume = (UnityAction)Delegate.Combine(playerUnsafe2.OnResume, new UnityAction(OnResume));
            if (MVGameControllerBase.Game.MVPlayerContainer.ContainsKey(ownerActorNr) && MVGameControllerBase.Game.MVPlayerContainer.GetPlayerUnsafe(ownerActorNr).PlayerState == PlayerGameState.Paused)
            {
                if (MVGameControllerBase.Game.LocalPlayer.IsReady)
                {
                    OnPause();
                }
                else
                {
                    delayedPlay = true;
                }
            }
        }

        private void OnPause()
        {
            avatarParticleSystem.gameObject.SetActive(value: true);
            avatarParticleSystem.Play(withChildren: true);
        }

        private void OnResume()
        {
            if (avatarParticleSystem != null)
            {
                avatarParticleSystem.Stop(withChildren: true);
                avatarParticleSystem.gameObject.SetActive(value: false);
            }
        }

        private void OnDestroy()
        {
            if (MVGameControllerBase.IsAlive && MVGameControllerBase.Game != null && MVGameControllerBase.Game.MVPlayerContainer.ContainsKey(ownerActorNr))
            {
                MVPlayer playerUnsafe = MVGameControllerBase.Game.MVPlayerContainer.GetPlayerUnsafe(ownerActorNr);
                playerUnsafe.OnPause = (UnityAction)Delegate.Remove(playerUnsafe.OnPause, new UnityAction(OnPause));
                MVPlayer playerUnsafe2 = MVGameControllerBase.Game.MVPlayerContainer.GetPlayerUnsafe(ownerActorNr);
                playerUnsafe2.OnResume = (UnityAction)Delegate.Remove(playerUnsafe2.OnResume, new UnityAction(OnResume));
            }
        }

        private void Update()
        {
            if (delayedPlay && MVGameControllerBase.Game.LocalPlayer.IsReady)
            {
                OnPause();
                delayedPlay = false;
            }
        }
    }
}
