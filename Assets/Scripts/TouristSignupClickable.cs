using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class TouristSignupClickable : MonoBehaviour
{
    [SerializeField]
    private GameObject redirectNotAllowedPopup;
    [SerializeField]
    private EmbeddedPlayerConfig embeddedPlayerConfig;
    [SerializeField]
    private GameObject signupBtn;

    public TouristSignupClickable() { }

    public void Start() { }
    public void OnClick() { }
}
