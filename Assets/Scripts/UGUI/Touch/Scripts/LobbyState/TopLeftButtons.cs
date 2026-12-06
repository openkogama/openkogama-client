using System;
using UnityEngine;

namespace UGUI.Touch.Scripts.LobbyState
{
    public class TopLeftButtons : MonoBehaviour
    {
        [SerializeField]
        private GameObject resetGameButton;
        [SerializeField]
        private GameObject fullscreenButton;

        public TopLeftButtons() { }

        private void Awake()
        {
            fullscreenButton.SetActive(false);
        }
    }
}
