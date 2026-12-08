
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    //sonidos ambiente
    public EventReference musicaAmbiente;
    private EventInstance ambienteInstance;

    public EventReference canticos;
    private EventInstance canticosInstance;

    public EventReference aplausos;
    private EventInstance aplausosInstance;

    public EventReference celebracionGol;

    public EventReference cheers;
    private EventInstance cheersInstance;

    private float parametroActual = 0f;
    private float parametroObjetivo = 0f;

    [SerializeField]
    public float velocidadPan = 0.5f;//cuanto mas peque mas lento
    //--------------

    //sonidos choques
    public EventReference impactoSoft;
    public EventReference impactoHeavy;

    public EventReference impactoBalon;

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

    private void Update()
    {
        parametroActual = Mathf.MoveTowards(parametroActual, parametroObjetivo, velocidadPan * Time.deltaTime);

        if (cheersInstance.isValid())
        {
            cheersInstance.setParameterByName("JugadorConBalon", parametroActual);
            ambienteInstance.setParameterByName("JugadorConBalon", parametroActual);
            canticosInstance.setParameterByName("JugadorConBalon", parametroActual);
        }
    }

    public void IniciarAudioArena()
    {
        ambienteInstance = RuntimeManager.CreateInstance(musicaAmbiente);
        ambienteInstance.start();

        canticosInstance = RuntimeManager.CreateInstance(canticos);
        canticosInstance.start();

        aplausosInstance = RuntimeManager.CreateInstance(aplausos);
        aplausosInstance.start();

        cheersInstance = RuntimeManager.CreateInstance(cheers);
        cheersInstance.setParameterByName("JugadorConBalon", 0);
        cheersInstance.start();
    }

    public void CambiarJugadorConBalon(int jugador)
    {
        parametroObjetivo = jugador;
    }

    public void ReproducirImpactoSoft()
    {
        RuntimeManager.PlayOneShot(impactoSoft);
    }

    public void ReproducirImpactoHeavy()
    {
        RuntimeManager.PlayOneShot(impactoHeavy);
    }

    public void ReproducirImpactoBalon(float fuerza)
    {
        float volumen = Mathf.Clamp01(fuerza / 40f) * 0.35f;

        EventInstance impacto = RuntimeManager.CreateInstance(impactoBalon);
        impacto.setVolume(volumen);
        impacto.start();
        impacto.release();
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
        cheersInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        cheersInstance.release();

        Instance = null;
    }
}
