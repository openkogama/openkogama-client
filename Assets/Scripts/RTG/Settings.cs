using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public abstract class Settings
    {
        [SerializeField]
        private bool _canBeDisplayed;
        [SerializeField]
        protected bool _isExpanded;
        private string _foldoutLabel;

        public bool CanBeDisplayed { get => default; set { } }
        public bool UsesFoldout { get; set; }
        public string FoldoutLabel { get => default; set { } }
        public bool IsExpanded { get => default; set { } }

        protected Settings() { }
    }
}
