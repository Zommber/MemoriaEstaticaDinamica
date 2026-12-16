namespace Tarea1_2_MemoriaEstaticaDinamica;

public sealed partial class MainForm
{
    private void AddFixed()
    {
        if (!TryReadValue(out int value)) return;
        Write(_fixed.TryAdd(value) ? $"Se agregó {value} al arreglo fijo." : "El arreglo está lleno. Redimensiónalo para agregar más elementos.");
        RefreshCollections();
    }

    private void AddDynamic()
    {
        if (!TryReadValue(out int value)) return;
        _dynamic.AddElement(value);
        Write($"Se agregó {value} a la lista dinámica.");
        RefreshCollections();
    }

    private void RemoveFixed()
    {
        Write(_fixed.TryRemoveLast() ? "Se quitó el último elemento del arreglo fijo." : "El arreglo está vacío.");
        RefreshCollections();
    }

    private void RemoveDynamic()
    {
        if (!TryReadValue(out int value)) return;
        Write(_dynamic.RemoveElement(value) ? $"Se quitó {value} de la lista." : $"No se encontró {value} en la lista.");
        RefreshCollections();
    }

    private void ResizeArray()
    {
        if (!int.TryParse(_capacity.Text, out int capacity) || capacity < 1)
        {
            MessageBox.Show(this, "La capacidad debe ser un entero positivo.", "Dato no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int[] current = _fixed.GetCurrentArray();
        int used = _fixed.UsedSlots;
        int[] resized = capacity >= current.Length
            ? ManualArrayResize.Grow(current, capacity)
            : ManualArrayResize.Shrink(current, capacity);
        int[] usedValues = resized.Take(Math.Min(used, capacity)).ToArray();
        _fixed.Reset(usedValues, capacity);
        Write($"Arreglo redimensionado: capacidad {current.Length} → {capacity}. Se conservaron {usedValues.Length} valores.");
        RefreshCollections();
    }

    private void Demonstrate()
    {
        int[] initial = [10, 20, 30];
        _fixed.Reset(initial, 5);
        _dynamic.Reset([10, 20, 30]);
        Write("Demostración cargada: ambos colecciones contienen [10, 20, 30]. El arreglo tiene capacidad 5; la lista administra su capacidad automáticamente.");
        RefreshCollections();
    }
}

