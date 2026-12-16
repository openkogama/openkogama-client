using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class GizmoEngineSettings : Settings
    {
        [SerializeField]
        private bool _enableGizmoSorting = true;

        public bool EnableGizmoSorting
        {
            get
            {
                return _enableGizmoSorting;
            }
            set
            {
                _enableGizmoSorting = value;
            }
        }

        public GizmoEngineSettings() { }
    }
}
