using System;
using UnityEngine;

namespace RTG
{
    public class MonoSingleton<T> : MonoBehaviour
        where T : MonoBehaviour
    {
        private static object _singletonLock;
        private static T _instance;

        public static T Get
        {
            get
            {
                if (_instance == null)
                {
                    lock (_singletonLock)
                    {
                        T[] array = FindObjectsByType(typeof(T), FindObjectsSortMode.None) as T[];
                        if (array == null || array.Length == 0)
                        {
                            return null;
                        }
                        if (array.Length > 1)
                        {
                            if (Application.isEditor)
                            {
                                Debug.LogWarning("MonoSingleton<T>.Instance: Only 1 singleton instance can exist in the scene. Null will be returned.");
                            }
                            return null;
                        }
                        _instance = array[0];
                    }
                }
                return _instance;
            }
        }

        public MonoSingleton() { }

        static MonoSingleton()
        {
            _singletonLock = new object();
        }
    }
}
