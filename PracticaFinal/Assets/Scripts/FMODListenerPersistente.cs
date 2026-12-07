using UnityEngine;

public class FMODListenerPersistente : MonoBehaviour
{
    private static FMODListenerPersistente instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
