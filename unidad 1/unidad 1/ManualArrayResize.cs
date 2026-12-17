// Redimensionamiento manual de arreglos.
// Demuestra cómo internamente se debe crear un arreglo nuevo
// y copiar los datos cuando se necesita cambiar el tamaño,
// ya que los arreglos en C# son de longitud fija.

namespace unidad_1;

public static class ManualArrayResize
{
    // Crea un arreglo más grande y transfiere los datos existentes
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
}
