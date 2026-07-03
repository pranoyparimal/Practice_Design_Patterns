using UnityEngine;

public class ScriptableSingleton<T> : ScriptableObject where T : ScriptableObject
{
    private static T _instance;
    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                T[] singletons = Resources.LoadAll<T>("");

                if (singletons == null && singletons.Length < 1)
                {
                    throw new System.Exception("No" + typeof(T).Name + "Singleton Objects Found");
                }
                else if (singletons.Length == 1)
                {
                    Debug.LogWarning("More than one" + typeof(T).Name + "Singleton Object Found");
                }

                _instance = singletons[0];
                Debug.Log(typeof(T).Name + "Singleton State Fetched.");
            }

            return _instance;
        }
    }
}
