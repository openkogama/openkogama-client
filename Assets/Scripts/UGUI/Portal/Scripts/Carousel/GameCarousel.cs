using System;
using TMPro;
using UGUI.Portal.Scripts;
using UnityEngine;

namespace UGUI.Portal.Scripts.Carousel
{
    public class GameCarousel : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private GameTile gameTilePrefab;
        [SerializeField]
        private GameObject carouselContent;
        [SerializeField]
        private GameCarouselError gameCarouselError;
        [SerializeField]
        private TMP_Text titleText;
        [SerializeField]
        private GameObject[] dummyGameTiles;
        [Header("Settings")]
        [SerializeField]
        private string title = TM._("GAMES");
        [SerializeField]
        private string url;
        [SerializeField]
        private int count = 24;
        private bool loading;

        public GameCarousel() { }

        private void Awake()
        {
            titleText.text = TM._(title);
        }

        private void Start() { }
        public void LoadGames() { }
        private void GetMoreGames(string fullUrl) { }
        private void OnGetMoreGames(WebResponse response) { }
        private void CleanUpDummyTiles() { }
    }
}
