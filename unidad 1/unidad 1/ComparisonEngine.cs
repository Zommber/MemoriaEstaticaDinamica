// Motor de pruebas comparativas entre memoria estática y dinámica.
// Mide tiempos de creación, inserción, acceso y redimensionamiento,
// reportando todo como lista de strings para mostrar en la UI.

using System.Diagnostics;

namespace unidad_1;

public static class ComparisonEngine
{
    private const int SmallSize = 10;
    private const int LargeSize = 100_000;

    public static List<string> RunAll()
    {
        var log = new List<string>();

        log.Add("═══ PRUEBAS COMPARATIVAS: ESTÁTICA vs. DINÁMICA ═══");
        log.Add("");

        AppendCreationTest(log);
        AppendInsertionTest(log);
        AppendAccessTest(log);
        AppendResizeTest(log);
        AppendSummaryTable(log);

        return log;
    }

    private static void AppendCreationTest(List<string> log)
    {
        log.Add("── Prueba 1: Creación de arreglos pequeños y grandes ──");

        var sw = Stopwatch.StartNew();
        _ = new int[SmallSize];
        sw.Stop();
        log.Add($"  ⏱ Arreglo estático [{SmallSize}]: {TicksToMicroseconds(sw.ElapsedTicks):F2} μs");

        sw.Restart();
        _ = new List<int>(SmallSize);
        sw.Stop();
        log.Add($"  ⏱ Lista dinámica (cap. {SmallSize}): {TicksToMicroseconds(sw.ElapsedTicks):F2} μs");

        log.Add("");

        sw.Restart();
        _ = new int[LargeSize];
        sw.Stop();
        log.Add($"  ⏱ Arreglo estático [{LargeSize:N0}]: {TicksToMicroseconds(sw.ElapsedTicks):F2} μs");

        sw.Restart();
        _ = new List<int>(LargeSize);
        sw.Stop();
        log.Add($"  ⏱ Lista dinámica (cap. {LargeSize:N0}): {TicksToMicroseconds(sw.ElapsedTicks):F2} μs");

        log.Add("");
    }

    private static void AppendInsertionTest(List<string> log)
    {
        log.Add("── Prueba 2: Inserción de 10,000 elementos ──");
        int iterations = 10_000;

        int[] staticArray = new int[iterations];
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            staticArray[i] = i;
        }
        sw.Stop();
        log.Add($"  ⏱ Arreglo estático — {iterations:N0} inserciones: {TicksToMicroseconds(sw.ElapsedTicks):F2} μs");

        var dynamicList = new List<int>();
        sw.Restart();
        for (int i = 0; i < iterations; i++)
        {
            dynamicList.Add(i);
        }
        sw.Stop();
        log.Add($"  ⏱ Lista dinámica — {iterations:N0} inserciones: {TicksToMicroseconds(sw.ElapsedTicks):F2} μs");

        log.Add("  ℹ El arreglo es más rápido porque no verifica capacidad ni redimensiona.");
        log.Add("");
    }

    private static void AppendAccessTest(List<string> log)
    {
        log.Add("── Prueba 3: Acceso a 100,000 elementos por índice ──");
        int iterations = 100_000;

        int[] staticArray = Enumerable.Range(0, iterations).ToArray();
        var dynamicList = new List<int>(staticArray);
        long accumulator = 0;

        var sw = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            accumulator += staticArray[i];
        }
        sw.Stop();
        log.Add($"  ⏱ Arreglo estático — {iterations:N0} lecturas: {TicksToMicroseconds(sw.ElapsedTicks):F2} μs");

        sw.Restart();
        for (int i = 0; i < iterations; i++)
        {
            accumulator += dynamicList[i];
        }
        sw.Stop();
        log.Add($"  ⏱ Lista dinámica — {iterations:N0} lecturas: {TicksToMicroseconds(sw.ElapsedTicks):F2} μs");

        log.Add("  ℹ El acceso es similar; List<T> usa un arreglo internamente.");
        // Evita optimización del JIT
        GC.KeepAlive(accumulator);
        log.Add("");
    }

    private static void AppendResizeTest(List<string> log)
    {
        log.Add("── Prueba 4: Redimensionamiento ──");

        int[] source = Enumerable.Range(1, 1000).ToArray();

        var sw = Stopwatch.StartNew();
        _ = ManualArrayResize.Grow(source, 2000);
        sw.Stop();
        log.Add($"  ⏱ Manual: 1,000 → 2,000 elementos: {TicksToMicroseconds(sw.ElapsedTicks):F2} μs");

        var list = new List<int>();
        sw.Restart();
        for (int i = 0; i < 1000; i++)
        {
            list.Add(i);
        }
        sw.Stop();
        log.Add($"  ⏱ List<T>: 0 → 1,000 (crece sola): {TicksToMicroseconds(sw.ElapsedTicks):F2} μs");

        log.Add("  ℹ List<T> automatiza el redimensionamiento; el costo acumulado es similar.");
        log.Add("");
    }

    private static void AppendSummaryTable(List<string> log)
    {
        log.Add("── Resumen comparativo ──");
        log.Add("");
        log.Add("  ┌──────────────────────┬──────────────────┬──────────────────┐");
        log.Add("  │ Característica       │ Mem. Estática    │ Mem. Dinámica    │");
        log.Add("  ├──────────────────────┼──────────────────┼──────────────────┤");
        log.Add("  │ Tamaño               │ Fijo             │ Variable         │");
        log.Add("  │ Redimensionar        │ Manual (copiar)  │ Automático       │");
        log.Add("  │ Velocidad acceso     │ Muy rápida       │ Rápida           │");
        log.Add("  │ Inserción            │ Por índice       │ Add() flexible   │");
        log.Add("  │ Eliminación          │ No nativa        │ Remove() nativa  │");
        log.Add("  │ Desperdicio memoria  │ Posible          │ Mínimo           │");
        log.Add("  │ Gestión memoria      │ Programador      │ GC automático    │");
        log.Add("  └──────────────────────┴──────────────────┴──────────────────┘");
    }

    private static double TicksToMicroseconds(long ticks)
    {
        return ticks * 1_000_000.0 / Stopwatch.Frequency;
    }
}
