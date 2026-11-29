using System;
using UnityEngine;

namespace AntiHack
{
    public class TextureIntegrityChecker : ScriptableObject
    {
        [SerializeField]
        private MaterialPlaneRenderer materialPlaneRenderer;

        public TextureIntegrityChecker() { }

        public void Initialize() { }
        public bool VerifyTextureIntegrity() { return default; }
    }
}
