// Utilidades para dar formato a la salida de consola.
// Centraliza títulos, separadores y pausas para evitar duplicación.

namespace Tarea1_2_MemoriaEstaticaDinamica;

public static class ConsoleFormatter
{
    private const int LineWidth = 60;
    private const char SeparatorChar = '═';
    private const char ThinSeparatorChar = '─';

    public static void PrintTitle(string title)
    {
        Console.WriteLine();
        Console.WriteLine(new string(SeparatorChar, LineWidth));
        Console.WriteLine($"  {title}");
        Console.WriteLine(new string(SeparatorChar, LineWidth));
    }

    public static void PrintSubtitle(string subtitle)
    {
        Console.WriteLine();
        Console.WriteLine($"  ── {subtitle} ──");
    }

    public static void PrintSeparator()
    {
        Console.WriteLine(new string(ThinSeparatorChar, LineWidth));
    }

    public static void PrintArray(string label, int[] array)
    {
        Console.Write($"  {label}: [");
        Console.Write(string.Join(", ", array));
        Console.WriteLine("]");
    }

    public static void PrintList(string label, List<int> list)
    {
        Console.Write($"  {label}: [");
        Console.Write(string.Join(", ", list));
        Console.WriteLine("]");
    }

    public static void PrintInfo(string message)
    {
        Console.WriteLine($"   {message}");
    }

    public static void PrintWarning(string message)
    {
        Console.WriteLine($"   {message}");
    }

    public static void PrintSuccess(string message)
    {
        Console.WriteLine($"   {message}");
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("  Presione cualquier tecla para continuar...");

        // Si la entrada está redirigida (ejecución automatizada),
        // se omite ReadKey para evitar InvalidOperationException
        if (Console.IsInputRedirected)
        {
            Console.ReadLine();
            return;
        }

        Console.ReadKey(true);
    }

    public static void PrintTimeMeasurement(
        string operation,
        long elapsedTicks)
    {
        double microseconds = elapsedTicks * 1_000_000.0
            / System.Diagnostics.Stopwatch.Frequency;
        Console.WriteLine(
            $"   {operation}: {microseconds:F2} μs");
    }
}
