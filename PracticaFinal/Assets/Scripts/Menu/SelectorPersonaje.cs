using TMPro;
using UnityEngine;

public class SelectorPersonaje : MonoBehaviour
{
    public GameObject[] coches;
    public string[] nombresCoches;
    public Transform spawnPoint;
    public TextMeshProUGUI textoNombre;

    [Range(1, 2)] public int numeroJugador; //1 Izquierda, 2 Derecha

    private int indiceActual = 0;
    private GameObject cocheActual;
    private bool stickSuelto = true;

    public GameObject prefabUIColor; 
    public Transform contenedorUI; 

    private readonly string[] posiblesPropiedadesColor = { "_BaseColor", "_Color", "_DefaultColor", "_Color1", "_Color2" };
    private Material materialInstanciadoActual;
    private const string NOMBRE_PIEZA_OBJETIVO = "CarUP_LP_UpCar_M1_0.006";

    void Start()
    {
        if (coches == null || coches.Length == 0) return;
        ActualizarCoche();
        Actualizar();
    }

    void Update()
    {
        if (numeroJugador == 1)
        {
            if (DatosControladores.idFisicoJ1 == -1)
            {
                if (Input.GetKeyDown(KeyCode.A)) Anterior();
                if (Input.GetKeyDown(KeyCode.D)) Siguiente();
            }
            else { ProcesarInputMando(DatosControladores.idFisicoJ1); }
        }
        else if (numeroJugador == 2)
        {
            if (DatosControladores.idFisicoJ2 == -1)
            {
                if (Input.GetKeyDown(KeyCode.LeftArrow)) Anterior();
                if (Input.GetKeyDown(KeyCode.RightArrow)) Siguiente();
            }
            else { ProcesarInputMando(DatosControladores.idFisicoJ2); }
        }
    }

    void ProcesarInputMando(int idMandoFisico)
    {
        float inputJoystickX = Input.GetAxis("Giro_M" + idMandoFisico);
        if (stickSuelto)
        {
            if (inputJoystickX > 0.5f) { Siguiente(); stickSuelto = false; }
            else if (inputJoystickX < -0.5f) { Anterior(); stickSuelto = false; }
        }
        else if (Mathf.Abs(inputJoystickX) < 0.2f) { stickSuelto = true; }
    }

    public void Siguiente() { CambiarCoche(1); }
    public void Anterior() { CambiarCoche(-1); }

    void CambiarCoche(int direccion)
    {
        if (coches == null || coches.Length == 0) return;
        indiceActual = (indiceActual + direccion + coches.Length) % coches.Length;
        ActualizarCoche();
        Actualizar();
    }

    void ActualizarCoche()
    {
        if (cocheActual != null) Destroy(cocheActual);

        foreach (Transform hijo in contenedorUI) { Destroy(hijo.gameObject); }

        if (numeroJugador == 1) GameManager.instance.coloresJugador1.Clear();
        else GameManager.instance.coloresJugador2.Clear();

        cocheActual = Instantiate(coches[indiceActual], spawnPoint.parent);
        cocheActual.transform.localPosition = Vector3.zero;

        if (numeroJugador == 1) GameManager.instance.personajeJugador1 = indiceActual;
        else if (numeroJugador == 2) GameManager.instance.personajeJugador2 = indiceActual;

        Transform piezaObjetivo = EncontrarHijoRecursivo(cocheActual.transform, NOMBRE_PIEZA_OBJETIVO);
        if (piezaObjetivo != null)
        {
            Renderer rendererObjetivo = piezaObjetivo.GetComponent<Renderer>();
            if (rendererObjetivo != null && rendererObjetivo.sharedMaterial != null)
            {
                Material materialOriginal = rendererObjetivo.sharedMaterial;
                materialInstanciadoActual = new Material(materialOriginal);

                Renderer[] todosLosRenderers = cocheActual.GetComponentsInChildren<Renderer>();
                foreach (Renderer r in todosLosRenderers)
                {
                    if (r.sharedMaterial == materialOriginal) r.sharedMaterial = materialInstanciadoActual;
                }

                foreach (string prop in posiblesPropiedadesColor)
                {
                    if (materialOriginal.HasProperty(prop))
                    {
                        Color colorOriginal = materialOriginal.GetColor(prop);

                        GuardarColorEnGameManager(prop, colorOriginal);

                        GameObject nuevoGrupoUI = Instantiate(prefabUIColor, contenedorUI);
                        ColorUIElement scriptUI = nuevoGrupoUI.GetComponent<ColorUIElement>();

                        string propiedadFija = prop;
                        scriptUI.Inicializar(propiedadFija, colorOriginal, (colorSeleccionado) =>
                        {
                            if (materialInstanciadoActual != null)
                            {
                                materialInstanciadoActual.SetColor(propiedadFija, colorSeleccionado);
                                GuardarColorEnGameManager(propiedadFija, colorSeleccionado);
                            }
                        });
                    }
                }
            }
        }
    }

    void GuardarColorEnGameManager(string propiedad, Color color)
    {
        if (numeroJugador == 1) GameManager.instance.coloresJugador1[propiedad] = color;
        else if (numeroJugador == 2) GameManager.instance.coloresJugador2[propiedad] = color;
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

    void Actualizar()
    {
        if (textoNombre != null && nombresCoches != null && indiceActual < nombresCoches.Length)
        {
            textoNombre.text = nombresCoches[indiceActual];
        }
    }
}