using System.Diagnostics;

namespace Tarea1_2_MemoriaEstaticaDinamica;

public sealed partial class MainForm
{
    private void Compare()
    {
        const int count = 100_000;
        var timer = Stopwatch.StartNew();
        int[] array = new int[count];
        for (int i = 0; i < count; i++) array[i] = i;
        timer.Stop();
        long arrayTicks = timer.ElapsedTicks;

        timer.Restart();
        var list = new List<int>();
        for (int i = 0; i < count; i++) list.Add(i);
        timer.Stop();
        Write($"Comparación exploratoria ({count:N0} elementos):\r\nArreglo: {arrayTicks:N0} ticks para crear y asignar.\r\nList<int>: {timer.ElapsedTicks:N0} ticks para insertar.\r\nUna sola medición depende del equipo y no determina cuál opción es siempre más rápida.");
    }

    private void ShowConclusion() => Write("En C#, tanto los arreglos como List<T> son objetos administrados. El arreglo tiene longitud fija; para cambiarla se crea otro y se copian los elementos. List<T> puede aumentar su capacidad interna y facilita agregar o quitar datos. El Garbage Collector administra ambos objetos cuando dejan de ser alcanzables.");
}

