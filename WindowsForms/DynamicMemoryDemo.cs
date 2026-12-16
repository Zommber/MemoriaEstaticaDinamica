// Demostración de memoria dinámica usando List<T> y referencias en Heap.
//
// En C#, los objetos se almacenan en el heap administrado y las variables
// contienen referencias. La ubicación física de una variable depende del
// contexto de ejecución y no debe reducirse a la regla "referencia en Stack".
//
// List<T> es la estructura dinámica por excelencia en C#:
//   - Internamente usa un arreglo que puede reemplazar por otro mayor
//     al necesitar más capacidad. La política exacta es detalle de runtime.
//   - Permite agregar y eliminar elementos sin que el programador
//     gestione el tamaño manualmente.
//   - El Garbage Collector (GC) libera la memoria del arreglo antiguo
//     cuando ya no hay referencias apuntando a él.
//
// A diferencia de C/C++, en C# NO se necesita liberar la memoria
// manualmente (free/delete). El GC se encarga automáticamente.

namespace Tarea1_2_MemoriaEstaticaDinamica;

public class DynamicMemoryDemo
{
    private List<int> _dynamicList = new();

    public int Count => _dynamicList.Count;

    public void RunDemo()
    {
        ConsoleFormatter.PrintTitle(
            "DEMOSTRACIÓN DE MEMORIA DINÁMICA");

        ShowDynamicCreation();
        ShowAddAndGrow();
        ShowRemoveElements();
        ShowHeapReferences();

        ConsoleFormatter.Pause();
    }

    private void ShowDynamicCreation()
    {
        ConsoleFormatter.PrintSubtitle(
            "Creación de lista dinámica (List<int>)");

        _dynamicList = new List<int>();

        ConsoleFormatter.PrintInfo(
            $"Lista creada — Elementos: {_dynamicList.Count} | "
            + $"Capacidad interna: {_dynamicList.Capacity}");
        ConsoleFormatter.PrintInfo(
            "La lista empieza vacía. Su capacidad interna crece "
            + "automáticamente al agregar elementos.");
    }

    private void ShowAddAndGrow()
    {
        ConsoleFormatter.PrintSubtitle(
            "Agregar elementos y crecimiento automático");

        int[] valuesToAdd = [10, 20, 30, 40, 50, 60, 70, 80];

        foreach (int value in valuesToAdd)
        {
            int previousCapacity = _dynamicList.Capacity;
            _dynamicList.Add(value);

            // Cuando la capacidad cambia, List<T> creó internamente
            // un arreglo nuevo más grande y copió los datos
            if (_dynamicList.Capacity != previousCapacity)
            {
                ConsoleFormatter.PrintWarning(
                    $"¡Redimensionamiento! Capacidad: "
                    + $"{previousCapacity} → {_dynamicList.Capacity}");
            }

            Console.WriteLine(
                $"    Agregado: {value} | "
                + $"Elementos: {_dynamicList.Count} | "
                + $"Capacidad: {_dynamicList.Capacity}");
        }

        ConsoleFormatter.PrintList("Lista actual", _dynamicList);
    }

    private void ShowRemoveElements()
    {
        ConsoleFormatter.PrintSubtitle(
            "Eliminación de elementos");

        ConsoleFormatter.PrintInfo("Eliminando el valor 30...");
        _dynamicList.Remove(30);
        ConsoleFormatter.PrintList("Después de eliminar 30", _dynamicList);

        ConsoleFormatter.PrintInfo(
            "Eliminando el elemento en índice 0...");
        _dynamicList.RemoveAt(0);
        ConsoleFormatter.PrintList(
            "Después de eliminar índice 0", _dynamicList);

        ConsoleFormatter.PrintInfo(
            $"Elementos restantes: {_dynamicList.Count} | "
            + $"Capacidad interna: {_dynamicList.Capacity}");
        ConsoleFormatter.PrintInfo(
            "La capacidad NO se reduce automáticamente al eliminar. "
            + "Se puede llamar a TrimExcess() para liberarla.");
    }

    // Demuestra cómo las variables de tipo referencia apuntan a
    // objetos en el Heap, y cómo múltiples referencias pueden
    // apuntar al mismo objeto.
    private void ShowHeapReferences()
    {
        ConsoleFormatter.PrintSubtitle(
            "Referencias a objetos en el Heap");

        var originalList = new List<int> { 1, 2, 3 };
        // 'alias' NO es una copia: apunta al mismo objeto en Heap
        List<int> alias = originalList;

        ConsoleFormatter.PrintInfo(
            "Se creó 'originalList' con [1, 2, 3].");
        ConsoleFormatter.PrintInfo(
            "'alias' apunta al MISMO objeto en el Heap.");

        alias.Add(99);

        ConsoleFormatter.PrintList("originalList", originalList);
        ConsoleFormatter.PrintList("alias", alias);
        ConsoleFormatter.PrintWarning(
            "Al agregar 99 a 'alias', también aparece en "
            + "'originalList' porque son la misma instancia.");

        ConsoleFormatter.PrintSeparator();

        // Ahora demostramos que al perder todas las referencias,
        // el GC puede liberar la memoria.
        ConsoleFormatter.PrintInfo(
            "Si se asigna 'alias = null' y 'originalList = null', "
            + "el objeto en Heap queda sin referencias.");
        ConsoleFormatter.PrintInfo(
            "El Garbage Collector lo liberará en su próxima "
            + "recolección.");
    }

    public void AddElement(int value)
    {
        _dynamicList.Add(value);
    }

    public bool RemoveElement(int value)
    {
        return _dynamicList.Remove(value);
    }

    public void PrintCurrentState()
    {
        ConsoleFormatter.PrintInfo(
            $"Elementos: {_dynamicList.Count} | "
            + $"Capacidad interna: {_dynamicList.Capacity}");
        ConsoleFormatter.PrintList("Lista dinámica", _dynamicList);
    }

    public List<int> GetCurrentList()
    {
        return new List<int>(_dynamicList);
    }

    public void Reset(IEnumerable<int> values)
    {
        _dynamicList = new List<int>(values);
    }
}
