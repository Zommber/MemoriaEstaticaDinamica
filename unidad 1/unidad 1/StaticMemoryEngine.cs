// Motor de memoria estática.
// Encapsula la lógica de un arreglo de tamaño fijo, con operaciones
// de agregar, eliminar y consultar, reportando cada acción mediante
// una lista de mensajes de log.

namespace unidad_1;

public class StaticMemoryEngine
{
    private int[] _array;
    private int _usedSlots;

    public int UsedSlots => _usedSlots;
    public int Capacity => _array.Length;

    public StaticMemoryEngine(int capacity)
    {
        _array = new int[capacity];
        _usedSlots = 0;
    }

    public List<string> RunFullDemo()
    {
        var log = new List<string>();

        log.Add("═══ DEMOSTRACIÓN DE MEMORIA ESTÁTICA ═══");
        log.Add("");

        AppendCreationDemo(log);
        AppendPartialFill(log);
        AppendFullFill(log);
        AppendIndexAccess(log);
        AppendOverflowSimulation(log);

        return log;
    }

    public List<string> AddElement(int value)
    {
        var log = new List<string>();

        if (_usedSlots >= _array.Length)
        {
            log.Add("⚠ El arreglo estático está lleno. No se puede agregar sin redimensionar.");
            AppendState(log);
            return log;
        }

        _array[_usedSlots] = value;
        _usedSlots++;
        log.Add($"✔ Valor {value} agregado en posición [{_usedSlots - 1}].");
        AppendState(log);
        return log;
    }

    public List<string> RemoveLastElement()
    {
        var log = new List<string>();

        if (_usedSlots <= 0)
        {
            log.Add("⚠ El arreglo estático está vacío. No hay nada que eliminar.");
            return log;
        }

        int removed = _array[_usedSlots - 1];
        _array[_usedSlots - 1] = 0;
        _usedSlots--;
        log.Add($"✔ Elemento {removed} eliminado de posición [{_usedSlots}].");
        AppendState(log);
        return log;
    }

    public List<string> GetState()
    {
        var log = new List<string>();
        AppendState(log);
        return log;
    }

    public int[] GetArrayCopy()
    {
        return (int[])_array.Clone();
    }

    public List<string> ResizeTo(int newCapacity)
    {
        var log = new List<string>();

        log.Add($"── Redimensionamiento manual ──");
        log.Add($"Arreglo original — longitud: {_array.Length}");
        log.Add($"  Contenido: [{string.Join(", ", _array)}]");
        log.Add("");

        if (newCapacity >= _array.Length)
        {
            _array = ManualArrayResize.Grow(_array, newCapacity);
        }
        else
        {
            log.Add("⚠ Se reducirá el arreglo. Se perderán elementos.");
            _array = ManualArrayResize.Shrink(_array, newCapacity);
            _usedSlots = Math.Min(_usedSlots, newCapacity);
        }

        log.Add($"Nuevo arreglo — longitud: {_array.Length}");
        log.Add($"  Contenido: [{string.Join(", ", _array)}]");
        log.Add($"✔ Redimensionamiento completado.");
        return log;
    }

    private void AppendCreationDemo(List<string> log)
    {
        log.Add("── Creación de arreglo de tamaño fijo ──");
        _array = new int[_array.Length];
        _usedSlots = 0;
        log.Add($"ℹ Arreglo creado con capacidad fija de {_array.Length} elementos.");
        log.Add("ℹ Valores iniciales (todos en cero por defecto en C#):");
        log.Add($"  Arreglo: [{string.Join(", ", _array)}]");
        log.Add("");
    }

    private void AppendPartialFill(List<string> log)
    {
        log.Add("── Inicialización parcial ──");
        _array[0] = 10;
        _array[1] = 20;
        _array[2] = 30;
        _usedSlots = 3;
        log.Add($"ℹ Se almacenaron {_usedSlots} de {_array.Length} posiciones.");
        log.Add($"  Arreglo: [{string.Join(", ", _array)}]");
        log.Add($"⚠ Las posiciones [{_usedSlots}] a [{_array.Length - 1}] quedan con valor 0 (memoria desperdiciada).");
        log.Add("");
    }

    private void AppendFullFill(List<string> log)
    {
        log.Add("── Inicialización completa ──");
        _array[3] = 40;
        _array[4] = 50;
        _usedSlots = 5;
        log.Add($"ℹ Se llenaron las {_array.Length} posiciones.");
        log.Add($"  Arreglo: [{string.Join(", ", _array)}]");
        log.Add("✔ El arreglo está completamente lleno.");
        log.Add("");
    }

    private void AppendIndexAccess(List<string> log)
    {
        log.Add("── Acceso directo por índice (O(1)) ──");
        for (int i = 0; i < _array.Length; i++)
        {
            log.Add($"    arreglo[{i}] = {_array[i]}");
        }
        log.Add("ℹ El acceso por índice es inmediato porque la memoria es contigua.");
        log.Add("");
    }

    private void AppendOverflowSimulation(List<string> log)
    {
        log.Add("── Simulación de desbordamiento ──");
        log.Add($"⚠ El arreglo tiene {_array.Length} posiciones y está lleno.");
        log.Add("⚠ Se necesita almacenar el valor 60, pero no hay espacio.");
        log.Add("ℹ Intentar acceder a arreglo[5] lanzaría IndexOutOfRangeException.");
        log.Add("ℹ Solución: crear un arreglo nuevo más grande y copiar los datos.");
        log.Add("");

        int[] expanded = ManualArrayResize.Grow(_array, _array.Length + 1);
        expanded[_array.Length] = 60;

        log.Add($"  Arreglo original:  [{string.Join(", ", _array)}]");
        log.Add($"  Arreglo expandido: [{string.Join(", ", expanded)}]");
        log.Add($"✔ Se creó un nuevo arreglo de {expanded.Length} posiciones y se copiaron los datos.");
    }

    private void AppendState(List<string> log)
    {
        log.Add($"ℹ Capacidad fija: {_array.Length} | Posiciones usadas: {_usedSlots}");
        log.Add($"  Arreglo: [{string.Join(", ", _array)}]");
    }
}
