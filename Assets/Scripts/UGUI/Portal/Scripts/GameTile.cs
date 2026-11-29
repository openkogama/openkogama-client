using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UGUI.Portal.Scripts
{
    public class GameTile : MonoBehaviour
    {
        [SerializeField]
        private Image image;
        [SerializeField]
        private TMP_Text titleText;
        private GameDto gameDto;

        public GameTile() { }

        public void UpdateContent(GameDto gameDto) { }
        private void SetDefaultImage() { }
        public void OpenGameInfo() { }
    }
}
