# Práctica 1.2 — Arreglos de longitud fija y memoria dinámica

Aplicación de escritorio Windows Forms en C# y .NET 8. Permite explorar las diferencias entre un arreglo de longitud fija y `List<int>` mediante una interfaz gráfica.

## Funciones

- Agregar y quitar valores en el arreglo fijo y en la lista dinámica.
- Cambiar manualmente la capacidad del arreglo, conservando los datos que caben.
- Cargar una demostración con datos de ejemplo.
- Ejecutar una comparación exploratoria de inserciones.
- Consultar una conclusión sobre capacidad y memoria administrada.

## Ejecutar

Requiere Windows y un SDK de .NET 8 o posterior con el targeting pack de Windows Forms.

```powershell
dotnet run --project .\Tarea1_2_MemoriaEstaticaDinamica.csproj
```

La comparación de tiempos es orientativa: una sola ejecución depende del equipo y no sirve como benchmark concluyente.

## Precisión conceptual

En esta práctica, “estático” describe la longitud fija del arreglo. En C#, tanto un arreglo como `List<T>` son objetos del heap administrado. `List<T>` utiliza internamente un arreglo cuya capacidad puede aumentar. El Garbage Collector administra la memoria de ambos cuando dejan de ser alcanzables.
