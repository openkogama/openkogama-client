using System;

namespace RTG
{
    public abstract class Singleton<T>
        where T : class, new()
    {
        private static T _instance;

        public static T Get => _instance;

        protected Singleton() { }

        static Singleton()
        {
            _instance = new T();
        }
    }
}
