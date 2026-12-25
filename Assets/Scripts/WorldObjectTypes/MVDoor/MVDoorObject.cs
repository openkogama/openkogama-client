using System;
using Assets.Scripts.WorldObjectTypes.MVDoor;
using UnityEngine;

namespace WorldObjectTypes.MVDoor
{
    public class MVDoorObject : ObjectPrefab
    {
        [HideInInspector]
        public MVDoor doorLogic;
        [Header("Door Object Management")]
        public GameObject useInteractionRotator;
        public Transform animationRoot;
        public Collider useCollider;
        public Transform cube;
        [SerializeField]
        private TriggerBoxEvents triggerBoxEvents;
        [Header("Door Audio")]
        [SerializeField]
        private AudioSource audioSource;
        [SerializeField]
        private StreamedAudioClipManual doorOpenSoundStream;
        [SerializeField]
        private StreamedAudioClipManual slidingDoorOpenSoundStream;
        [SerializeField]
        private StreamedAudioClipManual trapDoorOpenSoundStream;

        public TriggerBoxEvents TriggerBoxEvents => triggerBoxEvents;

        public MVDoorObject() { }

        public float GetCurrentValue(DoorType doorType)
        {
            int doorAxis = (int)DoorData.GetDoorAxis(doorType);
            if (doorType == DoorType.SlidingDoor)
            {
                return animationRoot.localPosition[doorAxis];
            }
            MVDoor.DoorConfiguration doorConfig = doorLogic.DoorConfig;
            float num = animationRoot.localRotation.eulerAngles[doorAxis];
            if (num <= Mathf.Abs(doorConfig.openValue) + Mathf.Epsilon || num <= Mathf.Abs(doorConfig.closeValue) + Mathf.Epsilon)
            {
                return num;
            }
            return num - 360f;
        }

        public void SetCurrentValue(float value, DoorType doorType)
        {
            int doorAxis = (int)DoorData.GetDoorAxis(doorType);
            if (doorType == DoorType.SlidingDoor)
            {
                Vector3 localPosition = animationRoot.localPosition;
                localPosition[doorAxis] = value;
                animationRoot.localPosition = localPosition;
            }
            else
            {
                Vector3 eulerAngles = animationRoot.localRotation.eulerAngles;
                eulerAngles[doorAxis] = value;
                animationRoot.localRotation = Quaternion.Euler(eulerAngles);
            }
        }

        public void playOpenDoorSound(DoorType doorType)
        {
            switch (doorType)
            {
                case DoorType.Door:
                    audioSource.clip = doorOpenSoundStream.Clip;
                    MVGameControllerBase.AudioManager.Play("Door", audioSource, transform.position);
                    break;
                case DoorType.SlidingDoor:
                    audioSource.clip = slidingDoorOpenSoundStream.Clip;
                    MVGameControllerBase.AudioManager.Play("SlidingDoor", audioSource, transform.position);
                    break;
                case DoorType.TrapDoor:
                    audioSource.clip = trapDoorOpenSoundStream.Clip;
                    MVGameControllerBase.AudioManager.Play("TrapDoor", audioSource, transform.position);
                    break;
            }
        }

        protected override void OnValidate() { }
    }
}
