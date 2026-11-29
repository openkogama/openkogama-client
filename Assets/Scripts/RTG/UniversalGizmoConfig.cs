using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class UniversalGizmoConfig : Settings
    {
        [SerializeField]
        private UniversalGizmoSettingsCategory _inheritCategory;
        [SerializeField]
        private UniversalGizmoSettingsType _inheritType;
        [SerializeField]
        private UniversalGizmoSettingsCategory _displayCategory;

        public UniversalGizmoSettingsCategory InheritCategory { get => default; set { } }
        public UniversalGizmoSettingsType InheritType { get => default; set { } }
        public UniversalGizmoSettingsCategory DisplayCategory { get => default; set { } }

        public UniversalGizmoConfig() { }
    }
}
