using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    // Personajes
    public int personajeJugador1 = 0;
    public int personajeJugador2 = 0;
    public System.Collections.Generic.Dictionary<string, Color> coloresJugador1 = new System.Collections.Generic.Dictionary<string, Color>();
    public System.Collections.Generic.Dictionary<string, Color> coloresJugador2 = new System.Collections.Generic.Dictionary<string, Color>();
    public GameObject[] personajes; // Aquí metemos los prefabs de coches distintos en orden

    void Awake()
    {
        // Singleton
        if (instance == null)
        {
            instance = this;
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
            // Solo se permite desde la escena del Menú
            if (SceneManager.GetActiveScene().name == "Menu")
            {
                CambiarEscena("Arena");
            }
        }
    }

    //Cambio de escena
    public void CambiarEscena(string nombreEscena)
    {
        SceneManager.LoadScene(nombreEscena);
    }
}