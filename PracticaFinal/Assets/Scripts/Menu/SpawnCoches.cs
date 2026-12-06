
using UnityEngine;

public class SpawnCoches : MonoBehaviour
{
    private const string NOMBRE_PIEZA_OBJETIVO = "CarUP_LP_UpCar_M1_0.006";

    public static GameObject jugador1;
    public static GameObject jugador2;

    void Start()
    {
        GameManager gm = GameManager.instance;

        GameObject p1 = Instantiate(gm.personajes[gm.personajeJugador1], new Vector3(-1.2f, 0.429f, -50.2f), Quaternion.identity);
        GameObject p2 = Instantiate(gm.personajes[gm.personajeJugador2], new Vector3(-1.5f, 0.43f, 52.79f), Quaternion.Euler(0f, -180f, 0f));

        jugador1 = p1;
        jugador2 = p2;

        AplicarTodosLosColoresCarrera(p1, gm.coloresJugador1);
        AplicarTodosLosColoresCarrera(p2, gm.coloresJugador2);

        Camera cam1 = p1.GetComponentInChildren<Camera>();
        Camera cam2 = p2.GetComponentInChildren<Camera>();

        if (cam1 != null) cam1.rect = new Rect(0f, 0f, 0.5f, 1f);
        if (cam2 != null) cam2.rect = new Rect(0.5f, 0f, 0.5f, 1f);

        InputCocheWASD wasdP1 = p1.GetComponentInChildren<InputCocheWASD>();
        InputCocheFlechas flechasP1 = p1.GetComponentInChildren<InputCocheFlechas>();
        InputCocheMandoFinal mandoP1 = p1.GetComponentInChildren<InputCocheMandoFinal>();

        InputCocheWASD wasdP2 = p2.GetComponentInChildren<InputCocheWASD>();
        InputCocheFlechas flechasP2 = p2.GetComponentInChildren<InputCocheFlechas>();
        InputCocheMandoFinal mandoP2 = p2.GetComponentInChildren<InputCocheMandoFinal>();

        if (DatosControladores.idFisicoJ1 == -1)
        {
            if (wasdP1 != null) wasdP1.enabled = true;
            if (flechasP1 != null) flechasP1.enabled = false;
            if (mandoP1 != null) mandoP1.enabled = false;

            if (wasdP2 != null) wasdP2.enabled = false;
            if (flechasP2 != null) flechasP2.enabled = true;
            if (mandoP2 != null) mandoP2.enabled = false;
        }
        else
        {
            if (wasdP1 != null) wasdP1.enabled = false;
            if (flechasP1 != null) flechasP1.enabled = false;
            if (mandoP1 != null)
            {
                mandoP1.numeroJugador = 1;
                mandoP1.enabled = true;
            }

            if (wasdP2 != null) wasdP2.enabled = false;
            if (flechasP2 != null) flechasP2.enabled = false;
            if (mandoP2 != null)
            {
                mandoP2.numeroJugador = 2;
                mandoP2.enabled = true;
            }
        }
    }

    void AplicarTodosLosColoresCarrera(GameObject coche, System.Collections.Generic.Dictionary<string, Color> diccionarioColores)
    {
        if (coche == null || diccionarioColores == null || diccionarioColores.Count == 0) return;

        Transform piezaObjetivo = EncontrarHijoRecursivo(coche.transform, NOMBRE_PIEZA_OBJETIVO);
        if (piezaObjetivo != null)
        {
            Renderer rendererObjetivo = piezaObjetivo.GetComponent<Renderer>();
            if (rendererObjetivo != null && rendererObjetivo.sharedMaterial != null)
            {
                Material materialOriginal = rendererObjetivo.sharedMaterial;
                Material materialInstanciado = new Material(materialOriginal);

                foreach (var datos in diccionarioColores)
                {
                    if (materialInstanciado.HasProperty(datos.Key))
                    {
                        materialInstanciado.SetColor(datos.Key, datos.Value);
                    }
                }

                Renderer[] todosLosRenderers = coche.GetComponentsInChildren<Renderer>();
                foreach (Renderer r in todosLosRenderers)
                {
                    if (r.sharedMaterial == materialOriginal) r.sharedMaterial = materialInstanciado;
                }
            }
        }
    }

    Transform EncontrarHijoRecursivo(Transform padre, string nombreBuscado)
    {
        if (padre.name == nombreBuscado) return padre;
        foreach (Transform hijo in padre)
        {
            Transform resultado = EncontrarHijoRecursivo(hijo, nombreBuscado);
            if (resultado != null) return resultado;
        }
        return null;
    }
}
