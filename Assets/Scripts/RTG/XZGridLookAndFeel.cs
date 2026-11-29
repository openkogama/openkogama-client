using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class XZGridLookAndFeel : Settings
    {
        [SerializeField]
        private Color _lineColor;
        [SerializeField]
        private bool _useCellFading;

        public Color LineColor { get => default; set { } }
        public bool UseCellFading { get => default; set { } }

        public XZGridLookAndFeel() { }
    }
}
