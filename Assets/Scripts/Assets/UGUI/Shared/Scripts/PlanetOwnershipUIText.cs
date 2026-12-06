using System;
using MV.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.UGUI.Shared.Scripts
{
    internal class PlanetOwnershipUIText : MonoBehaviour
    {
        private const float WidthPerLetter = 35f;
        [SerializeField]
        private UnityEngine.UI.Text text;

        public PlanetOwnershipUIText() { }

        private void Awake()
        {
            text.text = MVGameControllerBase.Game.LocalPlayer.PlanetPermissions.ToTitle();
            ((RectTransform)transform).SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (float)text.text.Length * 35f);
        }
    }
}
