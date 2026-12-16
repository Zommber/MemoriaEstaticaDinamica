// Demostración de arreglos de tamaño fijo (a veces llamados "estáticos"
// en cursos introductorios). En C#, los arreglos creados con new viven
// normalmente en el heap administrado; "fijo" describe su longitud.
//
// En C#, un arreglo creado con new tiene longitud fija después de su
// creación. “Estático” en esta demostración describe la capacidad lógica,
// no una región física de memoria. Esto implica:
//   - Si se necesitan más posiciones, es necesario crear un arreglo
//     nuevo y copiar los datos manualmente.
//   - Si se declara un arreglo muy grande "por si acaso", se desperdicia
//     memoria en las posiciones que no se usan.
//   - El acceso por índice es O(1). La longitud no se puede cambiar.

namespace Tarea1_2_MemoriaEstaticaDinamica;

public class StaticMemoryDemo
{
    // Arreglo con capacidad fija para las demostraciones
    private const int FixedCapacity = 5;
    private int[] _fixedArray = new int[FixedCapacity];
    private int _usedSlots;

    public int UsedSlots => _usedSlots;
    public int Capacity => _fixedArray.Length;

    public void RunDemo()
    {
        ConsoleFormatter.PrintTitle(
            "DEMOSTRACIÓN DE ARREGLO DE LONGITUD FIJA");

        ShowFixedArrayCreation();
        ShowInitializationVariants();
        ShowAccessByIndex();
        ShowOverflowSimulation();

        ConsoleFormatter.Pause();
    }

    private void ShowFixedArrayCreation()
    {
        ConsoleFormatter.PrintSubtitle(
            "Creación de arreglo de tamaño fijo");

        // El arreglo se crea con exactamente 5 posiciones
        _fixedArray = new int[FixedCapacity];
        _usedSlots = 0;

        ConsoleFormatter.PrintInfo(
            $"Arreglo creado con capacidad fija de {FixedCapacity} elementos.");
        ConsoleFormatter.PrintInfo(
            "Valores iniciales (todos en cero por defecto en C#):");
        ConsoleFormatter.PrintArray("Arreglo", _fixedArray);
    }

    private void ShowInitializationVariants()
    {
        ConsoleFormatter.PrintSubtitle(
            "Inicialización con diferentes cantidades de datos");

        // Llenamos solo 3 de las 5 posiciones
        _fixedArray[0] = 10;
        _fixedArray[1] = 20;
        _fixedArray[2] = 30;
        _usedSlots = 3;

        ConsoleFormatter.PrintInfo(
            $"Se almacenaron {_usedSlots} de {FixedCapacity} posiciones.");
        ConsoleFormatter.PrintArray("Arreglo", _fixedArray);
        ConsoleFormatter.PrintWarning(
            $"Las posiciones [{_usedSlots}] a [{FixedCapacity - 1}] "
            + "siguen reservadas y tienen el valor inicial 0.");

        ConsoleFormatter.PrintSeparator();

        // Ahora llenamos todas las posiciones
        _fixedArray[3] = 40;
        _fixedArray[4] = 50;
        _usedSlots = 5;

        ConsoleFormatter.PrintInfo(
            $"Se llenaron las {FixedCapacity} posiciones.");
        ConsoleFormatter.PrintArray("Arreglo", _fixedArray);
        ConsoleFormatter.PrintSuccess(
            "El arreglo está completamente lleno.");
    }

    private void ShowAccessByIndex()
    {
        ConsoleFormatter.PrintSubtitle(
            "Acceso directo por índice (O(1))");

        for (int i = 0; i < _fixedArray.Length; i++)
        {
            Console.WriteLine(
                $"    arreglo[{i}] = {_fixedArray[i]}");
        }

        ConsoleFormatter.PrintInfo(
            "El acceso por índice es inmediato porque la memoria "
            + "es contigua.");
    }

    // Simula qué ocurre cuando se intenta almacenar más elementos
    // de los que permite el arreglo original.
    private void ShowOverflowSimulation()
    {
        ConsoleFormatter.PrintSubtitle(
            "Simulación de desbordamiento");

        ConsoleFormatter.PrintWarning(
            $"El arreglo tiene {FixedCapacity} posiciones y está lleno.");
        ConsoleFormatter.PrintWarning(
            "Se necesita almacenar el valor 60, pero no hay espacio.");

        ConsoleFormatter.PrintInfo(
            "Intentar acceder a arreglo[5] lanzaría "
            + "IndexOutOfRangeException.");
        ConsoleFormatter.PrintInfo(
            "Solución: crear un arreglo nuevo más grande y copiar "
            + "los datos.");

        int[] expandedArray = ManualArrayResize.Grow(
            _fixedArray, _fixedArray.Length + 1);
        expandedArray[_fixedArray.Length] = 60;

        ConsoleFormatter.PrintArray("Arreglo original", _fixedArray);
        ConsoleFormatter.PrintArray("Arreglo expandido", expandedArray);
        ConsoleFormatter.PrintSuccess(
            $"Se creó un nuevo arreglo de {expandedArray.Length} "
            + "posiciones y se copiaron los datos.");
    }

    // Permite agregar un elemento si hay espacio disponible
    public bool TryAdd(int value)
    {
        if (_usedSlots >= _fixedArray.Length)
            return false;

        _fixedArray[_usedSlots] = value;
        _usedSlots++;
        return true;
    }

    // Elimina el último elemento ocupado
    public bool TryRemoveLast()
    {
        if (_usedSlots <= 0)
            return false;

        _usedSlots--;
        _fixedArray[_usedSlots] = 0;
        return true;
    }

    public void PrintCurrentState()
    {
        ConsoleFormatter.PrintInfo(
            $"Capacidad fija: {_fixedArray.Length} | "
            + $"Posiciones usadas: {_usedSlots}");
        ConsoleFormatter.PrintArray("Arreglo de longitud fija", _fixedArray);
    }

    public int[] GetCurrentArray()
    {
        return (int[])_fixedArray.Clone();
    }

    public void Reset(IEnumerable<int> values, int capacity = FixedCapacity)
    {
        if (capacity < 1)
            throw new ArgumentOutOfRangeException(nameof(capacity));

        int[] items = values.Take(capacity).ToArray();
        _fixedArray = new int[capacity];
        Array.Copy(items, _fixedArray, items.Length);
        _usedSlots = items.Length;
    }
}
