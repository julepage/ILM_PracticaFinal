using TMPro;
using UnityEngine;

public class ConfiguradorMandosUI : MonoBehaviour
{
    public TMP_Text textoIndicador;
    public GameObject panelConfigurador;

    public GameObject grupoEleccionModo;

    private int pasoAsignacion = 0;
    private static bool yaConfigurado = false;

    void Start()
    {
        if (yaConfigurado)
        {
            if (panelConfigurador != null) panelConfigurador.SetActive(false);
            if (grupoEleccionModo != null) grupoEleccionModo.SetActive(false);
            pasoAsignacion = 3;
            return;
        }

        if (panelConfigurador != null) panelConfigurador.SetActive(true);
        if (grupoEleccionModo != null) grupoEleccionModo.SetActive(true);

        ActualizarTextoUI("¿Como    quieres    jugar?");
    }

    void Update()
    {
        if (pasoAsignacion < 1 || pasoAsignacion > 2) return;

        for (int i = 1; i <= 8; i++)
        {
            if (Input.GetKeyDown($"joystick {i} button 0"))
            {
                if (pasoAsignacion == 2 && i == DatosControladores.idFisicoJ1) continue;

                ProcesarAsignacion(i);
                break;
            }
        }
    }

    public void OpcionTecladoSeleccionada()
    {
        DatosControladores.idFisicoJ1 = -1;
        DatosControladores.idFisicoJ2 = -1;

        pasoAsignacion = 3;
        FinalizarConfiguracion();
    }

    public void OpcionMandoSeleccionada()
    {
        if (grupoEleccionModo != null) grupoEleccionModo.SetActive(false);

        pasoAsignacion = 1;
        ActualizarTextoUI("JUGADOR  1: Pulsa  'A'  en  tu  mando");
    }

    void ProcesarAsignacion(int idMandoDetectado)
    {
        if (pasoAsignacion == 1)
        {
            DatosControladores.idFisicoJ1 = idMandoDetectado;
            Debug.Log($"Mando  físico  {idMandoDetectado}  asignado  al  Jugador  1");

            pasoAsignacion = 2;
            ActualizarTextoUI("JUGADOR  2:  Pulsa  'A'  en  tu  mando");//he dejado dos espacios porque se ve un poco junto con la letra que usamos
        }
        else if (pasoAsignacion == 2)
        {
            DatosControladores.idFisicoJ2 = idMandoDetectado;
            Debug.Log($"Mando  físico  {idMandoDetectado}  asignado  al  Jugador  2");

            pasoAsignacion = 3;
            FinalizarConfiguracion();
        }
    }

    void FinalizarConfiguracion()
    {
        yaConfigurado = true;
        ActualizarTextoUI("¡Todo  listo!");
        if (panelConfigurador != null)
            panelConfigurador.SetActive(false);
    }

    void ActualizarTextoUI(string mensaje)
    {
        if (textoIndicador != null)
            textoIndicador.text = mensaje;
    }
}