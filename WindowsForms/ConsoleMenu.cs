// Menú interactivo principal de la aplicación.
// Coordina las demostraciones de arreglos de longitud fija y listas dinámicas,
// operaciones CRUD y pruebas comparativas.

namespace Tarea1_2_MemoriaEstaticaDinamica;

public class ConsoleMenu
{
    private readonly StaticMemoryDemo _staticDemo = new();
    private readonly DynamicMemoryDemo _dynamicDemo = new();

    public void Run()
    {
        bool running = true;

        while (running)
        {
            PrintMenuOptions();
            int option = ReadOption();

            running = ExecuteOption(option);
        }
    }

    private void PrintMenuOptions()
    {
        ConsoleFormatter.PrintTitle(
            "TAREA 1.2 — MEMORIA ESTÁTICA vs. MEMORIA DINÁMICA");

        Console.WriteLine("  1. Demostración de arreglo de longitud fija");
        Console.WriteLine("  2. Demostración de memoria dinámica");
        Console.WriteLine("  3. Agregar elementos");
        Console.WriteLine("  4. Eliminar elementos");
        Console.WriteLine("  5. Redimensionar arreglos");
        Console.WriteLine("  6. Ejecutar pruebas comparativas");
        Console.WriteLine("  7. Mostrar conclusión");
        Console.WriteLine("  8. Salir");
        ConsoleFormatter.PrintSeparator();
        Console.Write("  Seleccione una opción: ");
    }

    private int ReadOption()
    {
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int option))
            return option;

        return -1;
    }

    // Retorna false solo cuando el usuario elige salir
    private bool ExecuteOption(int option)
    {
        switch (option)
        {
            case 1:
                _staticDemo.RunDemo();
                break;
            case 2:
                _dynamicDemo.RunDemo();
                break;
            case 3:
                RunAddElements();
                break;
            case 4:
                RunRemoveElements();
                break;
            case 5:
                RunResizeDemo();
                break;
            case 6:
                ComparisonTest.RunAll();
                break;
            case 7:
                ShowConclusion();
                break;
            case 8:
                PrintExitMessage();
                return false;
            default:
                ConsoleFormatter.PrintWarning(
                    "Opción no válida. Intente de nuevo.");
                break;
        }

        return true;
    }

    private void RunAddElements()
    {
        ConsoleFormatter.PrintTitle("AGREGAR ELEMENTOS");
        Console.WriteLine("  1. Agregar al arreglo de longitud fija");
        Console.WriteLine("  2. Agregar a la lista dinámica");
        ConsoleFormatter.PrintSeparator();
        Console.Write("  Seleccione destino: ");

        int target = ReadOption();

        Console.Write("  Ingrese el valor entero a agregar: ");
        string? valueInput = Console.ReadLine();

        if (!int.TryParse(valueInput, out int value))
        {
            ConsoleFormatter.PrintWarning(
                "Valor no válido. Debe ser un número entero.");
            return;
        }

        HandleAddElement(target, value);
        ConsoleFormatter.Pause();
    }

    private void HandleAddElement(int target, int value)
    {
        switch (target)
        {
            case 1:
                AddToStaticArray(value);
                break;
            case 2:
                AddToDynamicList(value);
                break;
            default:
                ConsoleFormatter.PrintWarning("Opción no válida.");
                break;
        }
    }

    private void AddToStaticArray(int value)
    {
        bool added = _staticDemo.TryAdd(value);

        if (added)
        {
            ConsoleFormatter.PrintSuccess(
                $"Valor {value} agregado al arreglo de longitud fija.");
        }
        else
        {
            ConsoleFormatter.PrintWarning(
                "El arreglo de longitud fija está lleno. No se puede agregar "
                + "sin redimensionar.");
        }

        _staticDemo.PrintCurrentState();
    }

    private void AddToDynamicList(int value)
    {
        _dynamicDemo.AddElement(value);
        ConsoleFormatter.PrintSuccess(
            $"Valor {value} agregado a la lista dinámica.");
        _dynamicDemo.PrintCurrentState();
    }

    private void RunRemoveElements()
    {
        ConsoleFormatter.PrintTitle("ELIMINAR ELEMENTOS");
        Console.WriteLine("  1. Eliminar del arreglo fijo (último)");
        Console.WriteLine("  2. Eliminar de la lista dinámica (por valor)");
        ConsoleFormatter.PrintSeparator();
        Console.Write("  Seleccione origen: ");

        int target = ReadOption();

        HandleRemoveElement(target);
        ConsoleFormatter.Pause();
    }

    private void HandleRemoveElement(int target)
    {
        switch (target)
        {
            case 1:
                RemoveFromStaticArray();
                break;
            case 2:
                RemoveFromDynamicList();
                break;
            default:
                ConsoleFormatter.PrintWarning("Opción no válida.");
                break;
        }
    }

    private void RemoveFromStaticArray()
    {
        bool removed = _staticDemo.TryRemoveLast();

        if (removed)
        {
            ConsoleFormatter.PrintSuccess(
            "Último elemento eliminado del arreglo fijo.");
        }
        else
        {
            ConsoleFormatter.PrintWarning(
                "El arreglo de longitud fija está vacío.");
        }

        _staticDemo.PrintCurrentState();
    }

    private void RemoveFromDynamicList()
    {
        Console.Write("  Ingrese el valor a eliminar: ");
        string? valueInput = Console.ReadLine();

        if (!int.TryParse(valueInput, out int value))
        {
            ConsoleFormatter.PrintWarning(
                "Valor no válido. Debe ser un número entero.");
            return;
        }

        bool removed = _dynamicDemo.RemoveElement(value);

        if (removed)
        {
            ConsoleFormatter.PrintSuccess(
                $"Valor {value} eliminado de la lista dinámica.");
        }
        else
        {
            ConsoleFormatter.PrintWarning(
                $"El valor {value} no se encontró en la lista.");
        }

        _dynamicDemo.PrintCurrentState();
    }

    private void RunResizeDemo()
    {
        ConsoleFormatter.PrintTitle(
            "REDIMENSIONAMIENTO DE ARREGLOS");

        ConsoleFormatter.PrintSubtitle(
            "Redimensionamiento manual (arreglo de longitud fija)");

        int[] original = [10, 20, 30, 40, 50];
        ConsoleFormatter.PrintArray("Arreglo original (5)", original);

        Console.Write(
            "  ¿Nueva capacidad deseada? (mayor que 5): ");
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int newCapacity)
            || newCapacity < 1)
        {
            ConsoleFormatter.PrintWarning(
                "Capacidad no válida. Debe ser un número positivo.");
            ConsoleFormatter.Pause();
            return;
        }

        ExecuteResize(original, newCapacity);
        ConsoleFormatter.Pause();
    }

    private void ExecuteResize(int[] original, int newCapacity)
    {
        if (newCapacity >= original.Length)
        {
            int[] resized = ManualArrayResize.GrowWithTrace(
                original, newCapacity);
            ConsoleFormatter.PrintArray("Resultado", resized);
        }
        else
        {
            ConsoleFormatter.PrintWarning(
                "Se reducirá el arreglo. Se perderán elementos.");
            int[] resized = ManualArrayResize.Shrink(
                original, newCapacity);
            ConsoleFormatter.PrintArray("Resultado", resized);
        }

        ConsoleFormatter.PrintSeparator();

        ConsoleFormatter.PrintSubtitle(
            "Comparación con List<T> (automático)");
        var list = new List<int>(original);
        ConsoleFormatter.PrintInfo(
            $"List<T> con {list.Count} elementos — "
            + $"Capacidad: {list.Capacity}");

        for (int i = 1; i <= 5; i++)
        {
            list.Add(i * 100);
        }

        ConsoleFormatter.PrintInfo(
            $"Después de agregar 5 más — "
            + $"Elementos: {list.Count} | "
            + $"Capacidad: {list.Capacity}");
        ConsoleFormatter.PrintList("Contenido", list);
        ConsoleFormatter.PrintSuccess(
            "List<T> redimensionó automáticamente su arreglo interno.");
    }

    private void ShowConclusion()
    {
        ConsoleFormatter.PrintTitle("CONCLUSIÓN");

        Console.WriteLine(@"
  En esta práctica, “estático” se refiere al tamaño fijo del arreglo:
  su longitud no cambia después de crearlo. En C#, un arreglo creado
  con new normalmente vive en el heap administrado. Para ampliarlo se
  crea otro arreglo y se copian los datos.

  List<T> también es un objeto del heap administrado. Puede aumentar
  su capacidad interna cuando se agregan elementos. Add() tiene costo
  amortizado O(1), aunque una ampliación particular puede requerir O(n)
  tiempo para copiar. El acceso por índice es O(1) en ambos enfoques.

  El Garbage Collector administra la liberación de ambos tipos de
  objetos cuando dejan de ser alcanzables; la diferencia no es que un
  arreglo requiera liberación manual y List<T> no. La elección depende
  de si se necesita una longitud fija o una colección que pueda crecer.
");

        ConsoleFormatter.Pause();
    }

    private void PrintExitMessage()
    {
        ConsoleFormatter.PrintTitle("¡HASTA PRONTO!");
        Console.WriteLine(
            "  Gracias por usar el programa. ¡Éxito en la materia!");
        Console.WriteLine();
    }
}
