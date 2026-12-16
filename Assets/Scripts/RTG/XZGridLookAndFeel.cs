using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class XZGridLookAndFeel : Settings
    {
        [SerializeField]
        private Color _lineColor = new Color(0.5019608f, 0.5019608f, 0.5019608f, 0.40000004f);
        [SerializeField]
        private bool _useCellFading = true;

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
