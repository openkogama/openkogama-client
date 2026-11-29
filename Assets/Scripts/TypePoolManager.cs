using System;
using System.Collections.Generic;
using UnityEngine;

public class TypePoolManager : MonoBehaviour
{
    [SerializeField]
    private List<Pool> pool;
    private Dictionary<System.Type, Pool> poolAsDictionary;

    public TypePoolManager() { }

    private void Awake() { }
    public Pool GetPool<T>() where T : MonoBehaviour { return default; }
    public T Instantiate<T>() where T : MonoBehaviour { return default; }
    public void Return<T>(T obj) where T : MonoBehaviour { }
    private void Update() { }
}
