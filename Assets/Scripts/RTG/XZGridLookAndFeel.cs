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

        public Color LineColor
        {
            get
            {
                return _lineColor;
            }
            set
            {
                _lineColor = value;
            }
        }

        public bool UseCellFading
        {
            get
            {
                return _useCellFading;
            }
            set
            {
                _useCellFading = value;
            }
        }

        public XZGridLookAndFeel() { }
    }
}
