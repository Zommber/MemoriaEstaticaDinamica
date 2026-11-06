namespace Contactos;

/// <summary>Representa un contacto de la agenda.</summary>
public sealed class Contacto
{
    public Contacto(string nombre, string telefono)
    {
        Nombre = nombre;
        Telefono = telefono;
    }

    public string Nombre { get; set; }
    public string Telefono { get; set; }
}
