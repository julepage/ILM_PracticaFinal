using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ColorUIElement : MonoBehaviour
{
    public TextMeshProUGUI textoNombreColor;
    public Slider sliderRojo;
    public Slider sliderVerde;
    public Slider sliderAzul;

    private System.Action<Color> onColorCambiadoCallback;
    private Color colorActual;

    public void Inicializar(string nombrePropiedadShader, Color colorInicial, System.Action<Color> alCambiarColor)
    {
        textoNombreColor.text = TraducirNombrePropiedad(nombrePropiedadShader);
        colorActual = colorInicial;
        onColorCambiadoCallback = alCambiarColor;

        sliderRojo.SetValueWithoutNotify(colorInicial.r);
        sliderVerde.SetValueWithoutNotify(colorInicial.g);
        sliderAzul.SetValueWithoutNotify(colorInicial.b);

        sliderRojo.onValueChanged.AddListener(val => { colorActual.r = val; onColorCambiadoCallback?.Invoke(colorActual); });
        sliderVerde.onValueChanged.AddListener(val => { colorActual.g = val; onColorCambiadoCallback?.Invoke(colorActual); });
        sliderAzul.onValueChanged.AddListener(val => { colorActual.b = val; onColorCambiadoCallback?.Invoke(colorActual); });
    }

    string TraducirNombrePropiedad(string prop)
    {
        if (prop == "_BaseColor" || prop == "_Color") return "Color Principal";
        if (prop == "_DefaultColor") return "Color Base";
        if (prop == "_Color1") return "Color Secundario";
        if (prop == "_Color2") return "Detalles / Llantas";
        return prop.Replace("_", ""); 
    }
}