
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public EventReference musicaAmbiente;
    private EventInstance ambienteInstance;

    public EventReference canticos;
    private EventInstance canticosInstance;

    public EventReference aplausos;
    private EventInstance aplausosInstance;

    public EventReference celebracionGol;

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

    private void Start()
    {
        //ambienteInstance = RuntimeManager.CreateInstance(musicaAmbiente);
        //ambienteInstance.start();

        //canticosInstance = RuntimeManager.CreateInstance(canticos);
        //canticosInstance.start();

        //aplausosInstance = RuntimeManager.CreateInstance(aplausos);
        //aplausosInstance.start();
    }

    public void IniciarAudioArena()
    {
        ambienteInstance = RuntimeManager.CreateInstance(musicaAmbiente);
        ambienteInstance.start();

        canticosInstance = RuntimeManager.CreateInstance(canticos);
        canticosInstance.start();

        aplausosInstance = RuntimeManager.CreateInstance(aplausos);
        aplausosInstance.start();
    }

    public void ReproducirCelebracionGol()
    {
        RuntimeManager.PlayOneShot(celebracionGol);
    }

    public void RegistrarCoches(GameObject jugador1, GameObject jugador2)
    {
        cocheJugador1 = jugador1;
        cocheJugador2 = jugador2;

        Debug.Log("AudioManager: coches registrados correctamente.");
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        ambienteInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        ambienteInstance.release();
        canticosInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        canticosInstance.release();
        aplausosInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        aplausosInstance.release();

        Instance = null;
    }
}
