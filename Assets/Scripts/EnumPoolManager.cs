using System;
using System.Collections.Generic;
using UnityEngine;

public class EnumPoolManager : MonoBehaviour
{
    [SerializeField]
    private List<Pool> pool;
    private Pool[] lookupTable;

    public EnumPoolManager() { }

    private void Awake() { }
    public Pool GetPool(PoolEnums pEnum) { return default; }
    public T Instantiate<T>(PoolEnums pEnum) where T : MonoBehaviour { return default; }
    public void Return(MonoBehaviour obj, PoolEnums pEnum) { }
}
