using UnityEngine;

public class ControlNiebla : MonoBehaviour
{
    KeyCode teclaNiebla = KeyCode.N;

    public Material materialNiebla;

    public float distanciaConNiebla = 5000f;
    public float distanciaSinNiebla = 100000000f;

    private bool estaActiva = false;

    void Start() 
    {
        //if (materialNiebla == null)
        //{
        //    enabled = false;
        //    return;
        //}

        //AplicarDistancia(distanciaConNiebla);
    }

    void Update()
    {
       // bool cambiarNiebla = Input.GetKeyDown(teclaNiebla);

        //if (DatosControladores.idFisicoJ1 != -1 && Input.GetKeyDown($"joystick {DatosControladores.idFisicoJ1} button 2"))
        //{
        //    cambiarNiebla = false;
        //}

        //if (DatosControladores.idFisicoJ2 != -1 && Input.GetKeyDown($"joystick {DatosControladores.idFisicoJ2} button 2"))
        //{
        //    cambiarNiebla = false;
        //}

        //if (cambiarNiebla)
        //{
        //    //estaActiva = !estaActiva;

        //    if (estaActiva)
        //    {
        //        AplicarDistancia(distanciaConNiebla);
        //    }
        //    else
        //    {
        //        AplicarDistancia(distanciaSinNiebla);
        //    }
        //}
    }

    void AplicarDistancia(float valor)
    {
       // materialNiebla.SetFloat("_DistanciaNiebla", valor);
    }
}