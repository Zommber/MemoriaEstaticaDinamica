
using System.Diagnostics;

namespace Tarea12
{
    // Nodo de una lista enlazada. Al ser 'class' (tipo por referencia),
    // cada instancia vive en el Heap y se accede mediante una referencia.
    class Nodo
    {
        public int Dato;
        public Nodo? Siguiente; // referencia al siguiente objeto en el Heap

        public Nodo(int dato) { Dato = dato; }
    }

    // TDA sencillo: lista enlazada simple con inserción al inicio.
    class ListaEnlazada
    {
        private Nodo? cabeza;
        public int Cuenta { get; private set; }

        public void InsertarInicio(int dato)
        {
            Nodo nuevo = new Nodo(dato); // asignación dinámica en el Heap
            nuevo.Siguiente = cabeza;
            cabeza = nuevo;
            Cuenta++;
        }

        public long Sumar()
        {
            long suma = 0;
            for (Nodo? actual = cabeza; actual != null; actual = actual.Siguiente)
                suma += actual.Dato;
            return suma;
        }

        public void Imprimir(int max = 10)
        {
            int i = 0;
            for (Nodo? actual = cabeza; actual != null && i < max; actual = actual.Siguiente, i++)
                Console.Write($"[{actual.Dato}] -> ");
            Console.WriteLine(Cuenta > max ? "..." : "null");
        }
    }

    class Program
    {
        static void Main()
        {
            int opcion;
            do
            {
                Console.WriteLine("\n===== MEMORIA ESTATICA vs DINAMICA =====");
                Console.WriteLine("1. Arreglo con tamaño en tiempo de ejecucion y redimensionado");
                Console.WriteLine("2. Memoria dinamica: lista enlazada (objetos en Heap)");
                Console.WriteLine("3. Comparativa de desempeno y memoria");
                Console.WriteLine("0. Salir");
                Console.Write("Opcion: ");
                if (!int.TryParse(Console.ReadLine(), out opcion)) opcion = -1;

                switch (opcion)
                {
                    case 1: ProgramaArreglos(); break;
                    case 2: ProgramaMemoriaDinamica(); break;
                    case 3: Comparativa(); break;
                    case 0: Console.WriteLine("Fin."); break;
                    default: Console.WriteLine("Opcion no valida."); break;
                }
            } while (opcion != 0);
        }

        // ---------------------------------------------------------------
        // PROGRAMA 1: arreglo cuyo tamaño se define en ejecucion
        // ---------------------------------------------------------------
        static void ProgramaArreglos()
        {
            Console.Write("Tamano inicial del arreglo: ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
            {
                Console.WriteLine("Tamano invalido.");
                return;
            }

            int[] arreglo = new int[n]; // tamano decidido en tiempo de ejecucion
            for (int i = 0; i < n; i++) arreglo[i] = (i + 1) * 10;
            Console.WriteLine("Arreglo original : " + string.Join(", ", arreglo));

            Console.Write("Nuevo tamano: ");
            if (!int.TryParse(Console.ReadLine(), out int nuevoTam) || nuevoTam <= 0)
            {
                Console.WriteLine("Tamano invalido.");
                return;
            }

            // Un arreglo NO crece: Array.Resize crea uno nuevo y copia los
            // elementos (costo O(n)). La referencia 'arreglo' apunta al nuevo.
            Array.Resize(ref arreglo, nuevoTam);
            Console.WriteLine("Arreglo redimens.: " + string.Join(", ", arreglo));
            Console.WriteLine("(Las posiciones nuevas se inicializan en 0)");
        }

        // ---------------------------------------------------------------
        // PROGRAMA 2: memoria dinamica con objetos y referencias en Heap
        // ---------------------------------------------------------------
        static void ProgramaMemoriaDinamica()
        {
            ListaEnlazada lista = new ListaEnlazada();
            for (int i = 1; i <= 5; i++) lista.InsertarInicio(i * 100);

            Console.WriteLine("Lista enlazada (cada nodo es un objeto en el Heap):");
            lista.Imprimir();

            // Dos referencias al MISMO objeto (no se copia el objeto)
            Nodo a = new Nodo(42);
            Nodo b = a;
            b.Dato = 99;
            Console.WriteLine($"\na.Dato = {a.Dato} (cambio hecho desde b)");
            Console.WriteLine($"ReferenceEquals(a, b) = {ReferenceEquals(a, b)}");

            // En C# no existe 'free': el Garbage Collector libera objetos
            // que ya no tienen referencias. Lo comprobamos con WeakReference.
            WeakReference debil = CrearObjetoTemporal();
            Console.WriteLine($"\nObjeto vivo antes de GC.Collect: {debil.IsAlive}");
            GC.Collect();
            GC.WaitForPendingFinalizers();
            Console.WriteLine($"Objeto vivo despues de GC.Collect: {debil.IsAlive}");
        }

        // Metodo aparte para que el objeto quede sin referencias al salir
        static WeakReference CrearObjetoTemporal()
        {
            Nodo temporal = new Nodo(7);
            return new WeakReference(temporal);
        }

        // ---------------------------------------------------------------
        // COMPARATIVA: tiempo y memoria
        // ---------------------------------------------------------------
        static void Comparativa()
        {
            int[] tamanos = { 10_000, 100_000, 1_000_000 };
            Console.WriteLine("\n{0,10} | {1,12} | {2,12} | {3,12} | {4,12}",
                "N", "Arr ms", "Lista ms", "Arr KB", "Lista KB");
            Console.WriteLine(new string('-', 70));

            foreach (int n in tamanos)
            {
                // --- Arreglo ---
                long memAntes = GC.GetTotalMemory(true);
                var sw = Stopwatch.StartNew();
                int[] arr = new int[n];
                for (int i = 0; i < n; i++) arr[i] = i;
                long sumaArr = 0;
                for (int i = 0; i < n; i++) sumaArr += arr[i];
                sw.Stop();
                double msArr = sw.Elapsed.TotalMilliseconds;
                long kbArr = (GC.GetTotalMemory(true) - memAntes) / 1024;

                // --- Lista enlazada ---
                arr = null!; // liberamos el arreglo para medir limpio
                memAntes = GC.GetTotalMemory(true);
                sw.Restart();
                ListaEnlazada lista = new ListaEnlazada();
                for (int i = 0; i < n; i++) lista.InsertarInicio(i);
                long sumaLista = lista.Sumar();
                sw.Stop();
                double msLista = sw.Elapsed.TotalMilliseconds;
                long kbLista = (GC.GetTotalMemory(true) - memAntes) / 1024;

                GC.KeepAlive(lista);
                Console.WriteLine("{0,10} | {1,12:F2} | {2,12:F2} | {3,12} | {4,12}",
                    n, msArr, msLista, kbArr, kbLista);
            }

            // Costo de redimensionar: +1 cada vez vs. duplicar capacidad
            int total = 50_000;
            var sw2 = Stopwatch.StartNew();
            int[] r1 = new int[0];
            for (int i = 0; i < total; i++)
            {
                Array.Resize(ref r1, r1.Length + 1); // copia O(n) en cada paso
                r1[i] = i;
            }
            sw2.Stop();
            double ms1 = sw2.Elapsed.TotalMilliseconds;

            sw2.Restart();
            int[] r2 = new int[1];
            int usados = 0;
            for (int i = 0; i < total; i++)
            {
                if (usados == r2.Length) Array.Resize(ref r2, r2.Length * 2);
                r2[usados++] = i;
            }
            sw2.Stop();

            Console.WriteLine($"\nRedimensionar +1 cada vez ({total} elem.): {ms1:F2} ms");
            Console.WriteLine($"Redimensionar duplicando  ({total} elem.): {sw2.Elapsed.TotalMilliseconds:F2} ms");
        }
    }
}
