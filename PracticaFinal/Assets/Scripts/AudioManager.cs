using UnityEngine;
using FMODUnity;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public EventReference musicaAmbiente;

    private GameObject cocheJugador1;
    private GameObject cocheJugador2;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void RegistrarCoches(GameObject jugador1, GameObject jugador2)
    {
        cocheJugador1 = jugador1;
        cocheJugador2 = jugador2;

        Debug.Log("AudioManager: coches registrados correctamente.");
    }
}
