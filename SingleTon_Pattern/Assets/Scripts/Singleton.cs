using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Singleton<T>: MonoBehaviour where T : MonoBehaviour
{
    #region Thread Safety
    private static readonly object _threadLock = new();
    private static bool _isQuitting = false;
    #endregion

    private static T _instance;

    public static T Instance
    {
        get
        {
            if (_isQuitting)
            {
                return null;
            }

            if (_instance == null)
            {
                _instance = FindAnyObjectByType<T>();

                lock (_threadLock)
                {
                    if (_instance == null)
                    {
                        var singletonGo = new GameObject
                        {
                            name = typeof(T).Name + " (Persists)"
                        };
                        _instance = singletonGo.AddComponent<T>();

                        DontDestroyOnLoad(singletonGo);
                        Debug.Log($"New Instance Created");
                    }
                }
            }
            return _instance;
        }
    }

    public void OnDestroy()
    {
        _isQuitting = true;
    }
}
