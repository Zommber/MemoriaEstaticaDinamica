# Práctica 1.2 - Memoria estática vs. memoria dinámica

Aplicación de Windows Forms desarrollada en C# y .NET 8 para comparar un arreglo de longitud fija con una lista dinámica (`List<int>`).

## Abrir el proyecto correcto

Abre la solución principal:

`MemoriaEstaticaDinamica.slnx`

La solución carga el proyecto de Windows Forms ubicado en `WindowsForms/Tarea1_2_MemoriaEstaticaDinamica.csproj`.

## Ejecutar desde Visual Studio

1. Abre `MemoriaEstaticaDinamica.slnx`.
2. Selecciona `Tarea1_2_MemoriaEstaticaDinamica` como proyecto de inicio si Visual Studio lo solicita.
3. Presiona `F5` para ejecutar.

## Ejecutar desde terminal

```powershell
dotnet run --project .\WindowsForms\Tarea1_2_MemoriaEstaticaDinamica.csproj
```

## Funciones incluidas

- Agregar y eliminar elementos en un arreglo de tamaño fijo.
- Cambiar manualmente la capacidad del arreglo.
- Agregar y eliminar elementos en una lista dinámica.
- Observar el crecimiento automático de capacidad de `List<int>`.
- Ejecutar una comparación orientativa de inserciones.
- Consultar una conclusión sobre capacidad y memoria administrada.

> Nota: en C#, tanto los arreglos como `List<T>` son objetos administrados por el recolector de basura. En esta práctica, “estática” se refiere a la capacidad fija del arreglo y “dinámica” a la capacidad adaptable de la lista.
