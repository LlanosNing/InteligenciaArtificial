using System.Reflection;
using UnityEngine;

public class Colorinchis : MonoBehaviour
{
    public string colorinchi = "red";

    public float size = 2;

    private void OnDrawGizmos()
    {
        Gizmos.color = GetColor(colorinchi);
        Gizmos.DrawSphere(transform.position, size);
    }

    private Color GetColor(string nombre)
    {
        var flags = BindingFlags.Public | BindingFlags.Static;

        PropertyInfo propiedad = typeof(Color).GetProperty(nombre, flags);

        if (propiedad != null)
            return (Color)propiedad.GetValue(null);

        FieldInfo campo = typeof(Color).GetField(nombre, flags);

        if (campo != null)
            return (Color)campo.GetValue(null);

        return Color.white;
    }

    private void PruebaColor()
    {
        Gizmos.color = Color.white;
    }
}
