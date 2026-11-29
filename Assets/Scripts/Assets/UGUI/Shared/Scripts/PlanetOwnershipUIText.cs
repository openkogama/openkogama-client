using System;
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

        private void Awake() { }
    }
}
