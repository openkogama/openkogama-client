using System;
using TMPro;
using UGUI.Portal.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace UGUI.Portal.Scripts.Carousel
{
    public class GameCarouselError : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text errorText;
        [SerializeField]
        private UnityEngine.UI.Button tryAgainButton;

        public GameCarouselError() { }

        public void Show(WebResponse response)
        {
            errorText.text = response.ErrorMessage;
            gameObject.SetActive(true);
        }
    }
}
