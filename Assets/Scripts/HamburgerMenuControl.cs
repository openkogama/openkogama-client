using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class HamburgerMenuControl : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private GameObject sideMenu;
    [SerializeField]
    private GameObject overlay;
    [Header("Settings")]
    [SerializeField]
    private float animationTime = 0.3f;
    private bool isHamburgerMenuOpen;

    public HamburgerMenuControl() { }

    public void OpenHamburgerMenu()
    {
        if (isHamburgerMenuOpen)
        {
            return;
        }
        overlay.SetActive(value: true);
        overlay.GetComponent<Button>().interactable = true;
        Color color = overlay.GetComponent<Image>().color;
        DOTween.To(() => overlay.GetComponent<Image>().color, x => overlay.GetComponent<Image>().color = x, new Color(color.r, color.g, color.b, 0.5f), animationTime);
        if (Screen.orientation == ScreenOrientation.LandscapeLeft)
        {
            DOTween.To(() => sideMenu.transform.localPosition, x => sideMenu.transform.localPosition = x, new Vector3(sideMenu.transform.localPosition.x + sideMenu.GetComponent<RectTransform>().sizeDelta.x, 0f, 0f), animationTime);
        }
        if (Screen.orientation == ScreenOrientation.Portrait)
        {
            DOTween.To(() => sideMenu.transform.localPosition, x => sideMenu.transform.localPosition = x, new Vector3(0f, sideMenu.transform.localPosition.y + sideMenu.GetComponent<RectTransform>().sizeDelta.y, 0f), animationTime);
        }
        isHamburgerMenuOpen = true;
    }

    private IEnumerator CloseHamburgerMenuFunction()
    {
        if (isHamburgerMenuOpen)
        {
            overlay.GetComponent<Button>().interactable = false;
            Color color = overlay.GetComponent<Image>().color;
            DOTween.To(() => overlay.GetComponent<Image>().color, x => overlay.GetComponent<Image>().color = x, new Color(color.r, color.g, color.b, 0f), animationTime);
            if (Screen.orientation == ScreenOrientation.LandscapeLeft)
            {
                DOTween.To(() => sideMenu.transform.localPosition, x => sideMenu.transform.localPosition = x, new Vector3(sideMenu.transform.localPosition.x - sideMenu.GetComponent<RectTransform>().sizeDelta.x, 0f, 0f), animationTime);
            }
            if (Screen.orientation == ScreenOrientation.Portrait)
            {
                DOTween.To(() => sideMenu.transform.localPosition, x => sideMenu.transform.localPosition = x, new Vector3(0f, sideMenu.transform.localPosition.y - sideMenu.GetComponent<RectTransform>().sizeDelta.y, 0f), animationTime);
            }
            yield return new WaitForSeconds(animationTime);
            overlay.SetActive(value: false);
            isHamburgerMenuOpen = false;
        }
    }

    public void CloseHamburgerMenu()
    {
        StartCoroutine(CloseHamburgerMenuFunction());
    }

    public void ExitApplication()
    {
        Application.Quit();
    }
}
