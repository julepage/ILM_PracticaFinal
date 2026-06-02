using UnityEngine;

public class InputCocheMandoFinal : MonoBehaviour
{
    public MovimientoCoche coche;
    public CamaraCoche camara;

    [Range(1, 2)] public int numeroJugador = 1;

    private int idMandoFisico = -1;
    private string sufijoInputManager = "";

    void Start()
    {
        if (numeroJugador == 1)
        {
            idMandoFisico = DatosControladores.idFisicoJ1;
        }
        else if (numeroJugador == 2)
        {
            idMandoFisico = DatosControladores.idFisicoJ2;
        }

        if (idMandoFisico != -1)
        {
            sufijoInputManager = "_M" + idMandoFisico;
        }
    }

    void Update()
    {
        if (idMandoFisico == -1 || coche == null) return;

        // Ejes analógicos
        float evaluarAcelerar = Input.GetAxis("Acelerar" + sufijoInputManager);
        float evaluarGiro = Input.GetAxis("Giro" + sufijoInputManager);

        bool freno = Input.GetAxis("Freno" + sufijoInputManager) > 0.1f;
        bool derrape = Input.GetAxis("Derrape" + sufijoInputManager) > 0.1f;

        if (Input.GetKeyDown($"joystick {idMandoFisico} button 0") && camara != null)
            camara.CambiarVista();

        if (Input.GetKeyDown($"joystick {idMandoFisico} button 9"))
            coche.TocarClaxon();

        coche.SetInput(evaluarAcelerar, evaluarGiro, freno, derrape);
    }
}