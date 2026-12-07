using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    //personajes
    public int personajeJugador1 = 0;
    public int personajeJugador2 = 0;
    public System.Collections.Generic.Dictionary<string, Color> coloresJugador1 = new System.Collections.Generic.Dictionary<string, Color>();
    public System.Collections.Generic.Dictionary<string, Color> coloresJugador2 = new System.Collections.Generic.Dictionary<string, Color>();
    public GameObject[] personajes;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;//singleton
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown("joystick button 3"))
        {
            Application.Quit();
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown("joystick button 1"))
        {
            //solo desde menu
            if (SceneManager.GetActiveScene().name == "Menu")
            {
                CambiarEscena("Arena");
            }
        }

        if (Input.GetKeyDown(KeyCode.M) || Input.GetKeyDown("joystick button 1"))
        {
            if (SceneManager.GetActiveScene().name == "Arena")
            {
                CambiarEscena("Menu");
            }
        }
    }

  
    public void CambiarEscena(string nombreEscena)
    {
        SceneManager.LoadScene(nombreEscena);
        if (nombreEscena == "Arena")
        {
            AudioManager.Instance.IniciarAudioArena();
        }
    }
}