using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public abstract class Settings
    {
        [SerializeField]
        private bool _canBeDisplayed = true;
        [SerializeField]
        protected bool _isExpanded;
        private string _foldoutLabel = "Settings";

        public bool CanBeDisplayed
        {
            get
            {
                return _canBeDisplayed;
            }
            set
            {
                _canBeDisplayed = value;
            }
        }

        public bool UsesFoldout { get; set; }
        public string FoldoutLabel { get => default; set { } }

        public bool IsExpanded
        {
            get
            {
                return _isExpanded;
            }
            set
            {
                _isExpanded = value;
            }
        }

        protected Settings() { }
    }
}
