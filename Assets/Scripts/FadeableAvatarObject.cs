using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class FadeableAvatarObject : MonoBehaviour
{
    private GameObject avatarObject;
    private List<Material> materials;

    public FadeableAvatarObject() { }

    private void Start() { }
    public void Initialize(GameObject avatarObject) { }
    private void AddMaterialsToAvatarFader() { }
    private void OnDestroy() { }
}
