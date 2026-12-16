// Pruebas comparativas entre arreglos de longitud fija y listas dinámicas.
// Mide tiempos de inserción, acceso y redimensionamiento para
// evidenciar las diferencias de desempeño y flexibilidad.

using System.Diagnostics;

namespace Tarea1_2_MemoriaEstaticaDinamica;

public static class ComparisonTest
{
    private const int SmallSize = 10;
    private const int LargeSize = 100_000;

    public static void RunAll()
    {
        ConsoleFormatter.PrintTitle(
            "PRUEBAS COMPARATIVAS: ESTÁTICA vs. DINÁMICA");

        TestArrayCreation();
        TestElementInsertion();
        TestElementAccess();
        TestResize();
        PrintSummaryTable();

        ConsoleFormatter.Pause();
    }

    private static void TestArrayCreation()
    {
        ConsoleFormatter.PrintSubtitle(
            "Prueba 1: Creación de arreglos pequeños y grandes");

        var stopwatch = Stopwatch.StartNew();
        int[] smallStatic = new int[SmallSize];
        stopwatch.Stop();
        ConsoleFormatter.PrintTimeMeasurement(
            $"Arreglo fijo [{SmallSize}]",
            stopwatch.ElapsedTicks);

        stopwatch.Restart();
        var smallDynamic = new List<int>(SmallSize);
        stopwatch.Stop();
        ConsoleFormatter.PrintTimeMeasurement(
            $"Lista dinámica (cap. {SmallSize})",
            stopwatch.ElapsedTicks);

        ConsoleFormatter.PrintSeparator();

        stopwatch.Restart();
        int[] largeStatic = new int[LargeSize];
        stopwatch.Stop();
        ConsoleFormatter.PrintTimeMeasurement(
            $"Arreglo fijo [{LargeSize:N0}]",
            stopwatch.ElapsedTicks);

        stopwatch.Restart();
        var largeDynamic = new List<int>(LargeSize);
        stopwatch.Stop();
        ConsoleFormatter.PrintTimeMeasurement(
            $"Lista dinámica (cap. {LargeSize:N0})",
            stopwatch.ElapsedTicks);

        // Suprimir advertencias de variables no usadas
        SuppressUnused(smallStatic, smallDynamic);
        SuppressUnused(largeStatic, largeDynamic);
    }

    private static void TestElementInsertion()
    {
        ConsoleFormatter.PrintSubtitle(
            "Prueba 2: Inserción de elementos");

        int iterations = 10_000;

        // Asignación por índice en un arreglo de tamaño conocido.
        int[] staticArray = new int[iterations];
        var stopwatch = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            staticArray[i] = i;
        }
        stopwatch.Stop();
        ConsoleFormatter.PrintTimeMeasurement(
            $"Arreglo fijo — {iterations:N0} asignaciones por índice",
            stopwatch.ElapsedTicks);

        // Inserción en lista dinámica (sin capacidad preasignada)
        var dynamicList = new List<int>();
        stopwatch.Restart();
        for (int i = 0; i < iterations; i++)
        {
            dynamicList.Add(i);
        }
        stopwatch.Stop();
        ConsoleFormatter.PrintTimeMeasurement(
            $"Lista dinámica — {iterations:N0} inserciones",
            stopwatch.ElapsedTicks);

        ConsoleFormatter.PrintInfo(
            "Esta pasada mide una sola ejecución en este equipo; no "
            + "basta para concluir que un enfoque sea siempre más rápido.");
    }

    private static void TestElementAccess()
    {
        ConsoleFormatter.PrintSubtitle(
            "Prueba 3: Acceso a elementos por índice");

        int iterations = 100_000;
        int[] staticArray = Enumerable.Range(0, iterations).ToArray();
        var dynamicList = new List<int>(staticArray);
        long accumulator = 0;

        var stopwatch = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            accumulator += staticArray[i];
        }
        stopwatch.Stop();
        ConsoleFormatter.PrintTimeMeasurement(
            $"Arreglo fijo — {iterations:N0} lecturas",
            stopwatch.ElapsedTicks);

        stopwatch.Restart();
        for (int i = 0; i < iterations; i++)
        {
            accumulator += dynamicList[i];
        }
        stopwatch.Stop();
        ConsoleFormatter.PrintTimeMeasurement(
            $"Lista dinámica — {iterations:N0} lecturas",
            stopwatch.ElapsedTicks);

        ConsoleFormatter.PrintInfo(
            "El acceso por índice es O(1) en ambos casos; List<T> "
            + "usa un arreglo interno.");

        // Evita que el JIT elimine las lecturas por optimización
        SuppressUnused(accumulator);
    }

    private static void TestResize()
    {
        ConsoleFormatter.PrintSubtitle(
            "Prueba 4: Redimensionamiento de arreglos");

        // Redimensionamiento manual (arreglo de longitud fija)
        int[] source = Enumerable.Range(1, 1000).ToArray();

        var stopwatch = Stopwatch.StartNew();
        int[] resized = ManualArrayResize.Grow(source, 2000);
        stopwatch.Stop();
        ConsoleFormatter.PrintTimeMeasurement(
            "Manual: 1,000 → 2,000 elementos",
            stopwatch.ElapsedTicks);

        // Redimensionamiento automático (List<T> crece sola)
        var list = new List<int>();
        stopwatch.Restart();
        for (int i = 0; i < 1000; i++)
        {
            list.Add(i);
        }
        stopwatch.Stop();
        ConsoleFormatter.PrintTimeMeasurement(
            "List<T>: 0 → 1,000 elementos (crece sola)",
            stopwatch.ElapsedTicks);

        ConsoleFormatter.PrintInfo(
            "List<T> maneja el redimensionamiento internamente, "
            + "pero el costo acumulado es similar.");

        SuppressUnused(resized);
    }

    private static void PrintSummaryTable()
    {
        ConsoleFormatter.PrintSubtitle(
            "Resumen comparativo");

        static void Row(string left, string middle, string right) =>
            Console.WriteLine(
                $"  │ {left,-20} │ {middle,-16} │ {right,-16} │");

        Console.WriteLine();
        Console.WriteLine(
            "  ┌──────────────────────┬──────────────────┬──────────────────┐");
        Row("Característica", "Arreglo fijo", "List<T>");
        Console.WriteLine(
            "  ├──────────────────────┼──────────────────┼──────────────────┤");
        Row("Capacidad", "Longitud fija", "Variable");
        Row("Redimensionar", "Manual y copia", "Automático");
        Row("Acceso por índice", "O(1)", "O(1)");
        Row("Agregar", "Por índice", "Add amort. O(1)");
        Row("Eliminar", "Manual", "Remove()");
        Row("Capacidad sobrante", "No", "Puede ocurrir");
        Row("Memoria administrada", "GC", "GC");
        Console.WriteLine(
            "  └──────────────────────┴──────────────────┴──────────────────┘");
    }

    // Evita advertencias del compilador por variables sin usar
    private static void SuppressUnused(params object[] values)
    {
        _ = values;
    }
}
