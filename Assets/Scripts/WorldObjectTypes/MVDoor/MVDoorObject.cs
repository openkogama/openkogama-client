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

        public float GetCurrentValue(DoorType doorType) { return default; }
        public void SetCurrentValue(float value, DoorType doorType) { }
        public void playOpenDoorSound(DoorType doorType) { }
        protected override void OnValidate() { }
    }
}
