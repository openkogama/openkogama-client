using System;
using System.Collections.Generic;
using UnityEngine;

public class CullingApiTest : MonoBehaviour
{
    private List<TestClass> testClasses;
    [SerializeField]
    private bool addBoundingSphere;
    [SerializeField]
    private bool unSubscribe;
    [SerializeField]
    private bool distancesChange;
    [SerializeField]
    private Transform movingTransform;
    private Camera mainCamera;

    private class TestClass : ICullingSubscriber
    {
        public int CullingIndex { get; set; }

        public TestClass() { }

        public void OnStateChanged(CullingGroupEvent cullingGroupEvent) { }
    }

    public CullingApiTest() { }

    private void Start() { }
    private void Subscribe() { }
    private void UnSubscribe() { }
    private void Update() { }
    private void OnDestroy() { }
}
