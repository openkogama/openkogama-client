using System;
using UnityEngine;

namespace Assets.Scripts.IngameController.CubeModeling
{
    internal class MuzzleEditController : MonoBehaviour
    {
        private static bool InMuzzleEdit;
        [SerializeField]
        private GameObject resetPositionButton;
        [SerializeField]
        private GameObject resetRotationButton;

        public MuzzleEditController() { }

        private void Awake()
        {
            if (InMuzzleEdit)
            {
                resetPositionButton.SetActive(value: true);
                resetRotationButton.SetActive(value: true);
            }
        }

        private void OnDisable()
        {
            resetPositionButton.SetActive(value: false);
            resetRotationButton.SetActive(value: false);
        }

        public static void EnterMuzzleEdit()
        {
            InMuzzleEdit = true;
        }

        public static void ExitMuzzleEdit()
        {
            InMuzzleEdit = false;
        }
    }
}
