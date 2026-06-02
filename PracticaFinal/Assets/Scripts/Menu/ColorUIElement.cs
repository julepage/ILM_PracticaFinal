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
        if (prop == "_BaseColor" || prop == "_Color") return "COLOR";
        if (prop == "_DefaultColor") return "Base";
        if (prop == "_Color1") return "Color 1";
        if (prop == "_Color2") return "Color 2";
        return prop.Replace("_", ""); 
    }
}