using System.Collections;

namespace Contactos;

/// <summary>Lista enlazada simple usada como estructura de datos de la agenda.</summary>
public sealed class ListaEnlazadaSimple<T> : IEnumerable<T>
{
    private Nodo? primero;
    public int Cantidad { get; private set; }

    public void Agregar(T valor)
    {
        var nuevo = new Nodo(valor);
        if (primero is null) primero = nuevo;
        else
        {
            var actual = primero;
            while (actual.Siguiente is not null) actual = actual.Siguiente;
            actual.Siguiente = nuevo;
        }
        Cantidad++;
    }

    public bool Eliminar(T valor)
    {
        Nodo? anterior = null;
        var actual = primero;
        while (actual is not null)
        {
            if (EqualityComparer<T>.Default.Equals(actual.Valor, valor))
            {
                if (anterior is null) primero = actual.Siguiente;
                else anterior.Siguiente = actual.Siguiente;
                Cantidad--;
                return true;
            }
            anterior = actual;
            actual = actual.Siguiente;
        }
        return false;
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (var actual = primero; actual is not null; actual = actual.Siguiente)
            yield return actual.Valor;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private sealed class Nodo
    {
        public Nodo(T valor) => Valor = valor;
        public T Valor { get; }
        public Nodo? Siguiente { get; set; }
    }
}
