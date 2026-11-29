using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Pool
{
    [SerializeField]
    private MonoBehaviour prefab;
    [SerializeField]
    private int poolSize;
    [SerializeField]
    private PoolEnums poolEnum;
    private Transform parent;
    private List<int> available;
    private MonoBehaviour[] pool;

    public int ObjectsAvailable { get => default; }
    public PoolEnums PoolType { get => default; }
    public MonoBehaviour Prefab { get => default; }
    public MonoBehaviour Next { get => default; }
    public MonoBehaviour Return { set { } }

    public Pool() { }

    public T Instantiate<T>() where T : MonoBehaviour { return default; }
    public void ReturnObject(MonoBehaviour obj) { }
    public void Initialize(Transform parent) { }
}
