using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class SceneSettings : Settings
    {
        [SerializeField]
        private ScenePhysicsMode _physicsMode = ScenePhysicsMode.RTG;

        public ScenePhysicsMode PhysicsMode { get => default; set { } }

        public SceneSettings() { }
    }
}
