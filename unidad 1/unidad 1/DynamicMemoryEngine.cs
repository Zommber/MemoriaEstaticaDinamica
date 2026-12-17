// Motor de memoria dinámica.
// Encapsula la lógica de List<T> y referencias en el Heap,
// reportando cada acción mediante una lista de mensajes de log.

namespace unidad_1;

public class DynamicMemoryEngine
{
    private List<int> _list = new();

    public int Count => _list.Count;
    public int Capacity => _list.Capacity;

    public List<string> RunFullDemo()
    {
        var log = new List<string>();

        log.Add("═══ DEMOSTRACIÓN DE MEMORIA DINÁMICA ═══");
        log.Add("");

        AppendCreation(log);
        AppendAddAndGrow(log);
        AppendRemoval(log);
        AppendHeapReferences(log);

        return log;
    }

    public List<string> AddElement(int value)
    {
        var log = new List<string>();
        int previousCapacity = _list.Capacity;

        _list.Add(value);

        if (_list.Capacity != previousCapacity)
        {
            log.Add($"⚠ ¡Redimensionamiento automático! Capacidad: {previousCapacity} → {_list.Capacity}");
        }

        log.Add($"✔ Valor {value} agregado. Elementos: {_list.Count} | Capacidad: {_list.Capacity}");
        AppendState(log);
        return log;
    }

    public List<string> RemoveElement(int value)
    {
        var log = new List<string>();

        if (!_list.Contains(value))
        {
            log.Add($"⚠ El valor {value} no se encontró en la lista.");
            AppendState(log);
            return log;
        }

        _list.Remove(value);
        log.Add($"✔ Valor {value} eliminado. Elementos: {_list.Count} | Capacidad: {_list.Capacity}");
        log.Add("ℹ La capacidad NO se reduce automáticamente al eliminar.");
        AppendState(log);
        return log;
    }

    public List<string> GetState()
    {
        var log = new List<string>();
        AppendState(log);
        return log;
    }

    public List<int> GetListCopy()
    {
        return new List<int>(_list);
    }

    private void AppendCreation(List<string> log)
    {
        log.Add("── Creación de lista dinámica (List<int>) ──");
        _list = new List<int>();
        log.Add($"ℹ Lista creada — Elementos: {_list.Count} | Capacidad interna: {_list.Capacity}");
        log.Add("ℹ La lista empieza vacía. Su capacidad crece automáticamente.");
        log.Add("");
    }

    private void AppendAddAndGrow(List<string> log)
    {
        log.Add("── Agregar elementos y crecimiento automático ──");

        int[] values = [10, 20, 30, 40, 50, 60, 70, 80];

        foreach (int value in values)
        {
            int previousCapacity = _list.Capacity;
            _list.Add(value);

            if (_list.Capacity != previousCapacity)
            {
                log.Add($"  ⚠ ¡Redimensionamiento! Capacidad: {previousCapacity} → {_list.Capacity}");
            }

            log.Add($"    Agregado: {value} | Elementos: {_list.Count} | Capacidad: {_list.Capacity}");
        }

        log.Add($"  Lista actual: [{string.Join(", ", _list)}]");
        log.Add("");
    }

    private void AppendRemoval(List<string> log)
    {
        log.Add("── Eliminación de elementos ──");

        log.Add("ℹ Eliminando el valor 30...");
        _list.Remove(30);
        log.Add($"  Después de eliminar 30: [{string.Join(", ", _list)}]");

        log.Add("ℹ Eliminando el elemento en índice 0...");
        _list.RemoveAt(0);
        log.Add($"  Después de eliminar índice 0: [{string.Join(", ", _list)}]");

        log.Add($"ℹ Elementos restantes: {_list.Count} | Capacidad interna: {_list.Capacity}");
        log.Add("ℹ La capacidad NO se reduce automáticamente al eliminar.");
        log.Add("");
    }

    private void AppendHeapReferences(List<string> log)
    {
        log.Add("── Referencias a objetos en el Heap ──");
        log.Add("");

        var originalList = new List<int> { 1, 2, 3 };
        // 'alias' NO es una copia: apunta al mismo objeto en Heap
        List<int> alias = originalList;

        log.Add("Se creó 'originalList' con [1, 2, 3].");
        log.Add("'alias' apunta al MISMO objeto en el Heap.");
        log.Add("");

        alias.Add(99);

        log.Add($"  originalList: [{string.Join(", ", originalList)}]");
        log.Add($"  alias:        [{string.Join(", ", alias)}]");
        log.Add("⚠ Al agregar 99 a 'alias', también aparece en 'originalList'");
        log.Add("   porque son la misma instancia en memoria.");
        log.Add("");
        log.Add("ℹ Si se asigna 'alias = null' y 'originalList = null',");
        log.Add("  el objeto en Heap queda sin referencias.");
        log.Add("ℹ El Garbage Collector lo liberará en su próxima recolección.");
    }

    private void AppendState(List<string> log)
    {
        log.Add($"ℹ Elementos: {_list.Count} | Capacidad interna: {_list.Capacity}");
        log.Add($"  Lista: [{string.Join(", ", _list)}]");
    }
}
