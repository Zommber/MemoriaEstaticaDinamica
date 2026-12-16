// Redimensionamiento manual de arreglos.
// Demuestra cómo internamente se debe crear un arreglo nuevo
// y copiar los datos cuando se necesita cambiar el tamaño,
// ya que los arreglos en C# son de longitud fija.

namespace Tarea1_2_MemoriaEstaticaDinamica;

public static class ManualArrayResize
{
    // Crea un arreglo más grande y transfiere los datos existentes.
// List<T> también puede crear un arreglo interno mayor y copiar elementos;
// la política exacta y sus optimizaciones dependen de la implementación.
    public static int[] Grow(int[] source, int newCapacity)
    {
        if (newCapacity < source.Length)
        {
            throw new ArgumentException(
                $"La nueva capacidad ({newCapacity}) no puede ser "
                + $"menor que la actual ({source.Length}).",
                nameof(newCapacity));
        }

        int[] destination = new int[newCapacity];

        // Copia elemento por elemento para hacer visible el proceso
        for (int i = 0; i < source.Length; i++)
        {
            destination[i] = source[i];
        }

        return destination;
    }

    // Crea un arreglo más pequeño descartando los elementos sobrantes
    public static int[] Shrink(int[] source, int newCapacity)
    {
        if (newCapacity < 0)
        {
            throw new ArgumentException(
                "La nueva capacidad no puede ser negativa.",
                nameof(newCapacity));
        }

        int[] destination = new int[newCapacity];
        int elementsToCopy = Math.Min(source.Length, newCapacity);

        for (int i = 0; i < elementsToCopy; i++)
        {
            destination[i] = source[i];
        }

        return destination;
    }

    // Muestra paso a paso el proceso de redimensionamiento
    public static int[] GrowWithTrace(
        int[] source,
        int newCapacity)
    {
        ConsoleFormatter.PrintInfo(
            $"Arreglo original — longitud: {source.Length}");
        ConsoleFormatter.PrintArray("  Antes", source);

        int[] result = Grow(source, newCapacity);

        ConsoleFormatter.PrintInfo(
            $"Nuevo arreglo creado — longitud: {result.Length}");
        ConsoleFormatter.PrintArray("  Después", result);
        ConsoleFormatter.PrintSuccess(
            $"Se copiaron {source.Length} elementos al nuevo arreglo.");

        return result;
    }
}
