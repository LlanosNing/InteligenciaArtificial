using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Linq;
using System.Reflection;

public class GachaColores : MonoBehaviour
{
    [Header("Interfaz")]
    public Button boton;
    public TMP_Text texto;

    private string[] nombresColores;
    private Color[] colores;

    private void Awake()
    {
        ObtenerColores();
    }

    private void Start()
    {
        texto.text = "Pulsa para sacar un color";
        texto.color = Color.white;

        boton.onClick.AddListener(SacarColor);
    }

    private void ObtenerColores()
    {
        var flags = BindingFlags.Public | BindingFlags.Static;

        var propiedades = typeof(Color)
            .GetProperties(flags)
            .Where(p => p.PropertyType == typeof(Color))
            .Where(p => p.GetIndexParameters().Length == 0)
            .Select(p => new
            {
                Nombre = p.Name,
                Color = (Color)p.GetValue(null)
            });

        var campos = typeof(Color)
            .GetFields(flags)
            .Where(f => f.FieldType == typeof(Color))
            .Select(f => new
            {
                Nombre = f.Name,
                Color = (Color)f.GetValue(null)
            });

        var todos = propiedades
            .Concat(campos)
            .GroupBy(c => c.Nombre)
            .Select(g => g.First())
            .OrderBy(c => c.Nombre)
            .ToArray();

        nombresColores = todos.Select(c => c.Nombre).ToArray();
        colores = todos.Select(c => c.Color).ToArray();
    }

    public void SacarColor()
    {
        if (nombresColores == null || nombresColores.Length == 0)
            return;

        int indice = UnityEngine.Random.Range(0, nombresColores.Length);

        string nombreObtenido = nombresColores[indice];
        Color colorObtenido = colores[indice];

        texto.text = "Te ha tocado " + nombreObtenido + " :D";
        texto.color = colorObtenido;
    }

    private void OnDestroy()
    {
        if (boton != null)
            boton.onClick.RemoveListener(SacarColor);
    }
}
