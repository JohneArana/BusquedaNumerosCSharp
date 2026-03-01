// ===============================
// LIBRERÍAS NECESARIAS
// ===============================
using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using BusquedaNumerosCSharp.Structures;

class Program
{
    // ===============================
    // FUNCIÓN PRINCIPAL
    // ===============================
    static void Main()
    {
        int cantidad = 50000000;

        int min = -50000000;
        int max = 50000000;

        string archivo = "numeros.txt";

        Console.WriteLine("GENERANDO NUMEROS...");
        GenerarArchivo(archivo, cantidad, min, max);

        Console.WriteLine("\nCARGANDO DATOS...");

        int[] datos = File.ReadAllLines(archivo)
                          .Select(int.Parse)
                          .ToArray();

        Console.WriteLine($"Datos cargados: {datos.Length}");

        // ===============================
        // ARREGLO
        // ===============================
        Console.WriteLine("Construyendo arreglo...");
        int[] arreglo = datos;

        // ===============================
        // HASHSET
        // ===============================
        Console.WriteLine("Construyendo HashSet...");
        HashSet<int> tablaHash = new HashSet<int>(datos);

        // ===============================
        // ARBOL BINARIO
        // ===============================
        Console.WriteLine("Construyendo Árbol Binario...");

        BinarySearchTree arbol = new BinarySearchTree();

        foreach (int num in datos)
        {
            arbol.Insertar(num);
        }

        // ===============================
        // BUSQUEDA MANUAL
        // ===============================
        Console.Write("\nIngrese un número a buscar: ");
        int numeroBuscar = int.Parse(Console.ReadLine());

        Stopwatch sw = new Stopwatch();

        // ---- ARREGLO ----
        sw.Start();
        bool encontradoArreglo =
            BuscarEnArreglo(arreglo, numeroBuscar);
        sw.Stop();

        Console.WriteLine(
            $"Arreglo -> {encontradoArreglo} | {sw.ElapsedTicks} ticks"
        );

        // ---- HASH ----
        sw.Restart();
        bool encontradoHash =
            tablaHash.Contains(numeroBuscar);
        sw.Stop();

        Console.WriteLine(
            $"HashSet -> {encontradoHash} | {sw.ElapsedTicks} ticks"
        );

        // ---- ARBOL ----
        sw.Restart();
        bool encontradoArbol =
            arbol.Buscar(numeroBuscar);
        sw.Stop();

        Console.WriteLine(
            $"Arbol -> {encontradoArbol} | {sw.ElapsedTicks} ticks"
        );

        // ===============================
        // PRUEBAS AUTOMATICAS
        // ===============================
        Console.WriteLine("\n=== PRUEBA AUTOMATICA ===");

        PruebaAutomatica(arreglo, tablaHash, arbol, min, max);
    }

    // ===============================
    // GENERAR NUMEROS
    // ===============================
    static void GenerarArchivo(string archivo,
                               int cantidad,
                               int min,
                               int max)
    {
        Random random = new Random();

        using (StreamWriter writer = new StreamWriter(archivo))
        {
            for (int i = 0; i < cantidad; i++)
            {
                writer.WriteLine(random.Next(min, max));
            }
        }

        Console.WriteLine("Archivo generado.");
    }

    // ===============================
    // BUSQUEDA LINEAL
    // O(n)
    // ===============================
    static bool BuscarEnArreglo(int[] arreglo, int valor)
    {
        foreach (int num in arreglo)
        {
            if (num == valor)
                return true;
        }

        return false;
    }

    // ===============================
    // PRUEBAS AUTOMATICAS
    // ===============================
    static void PruebaAutomatica(
        int[] arreglo,
        HashSet<int> hash,
        BinarySearchTree arbol,
        int min,
        int max)
    {
        Random random = new Random();

        int pruebas = 1000;

        long tiempoArreglo = 0;
        long tiempoHash = 0;
        long tiempoArbol = 0;

        Stopwatch sw = new Stopwatch();

        for (int i = 0; i < pruebas; i++)
        {
            int numero = random.Next(min, max);

            // ---- ARREGLO ----
            sw.Restart();
            BuscarEnArreglo(arreglo, numero);
            sw.Stop();
            tiempoArreglo += sw.ElapsedTicks;

            // ---- HASH ----
            sw.Restart();
            hash.Contains(numero);
            sw.Stop();
            tiempoHash += sw.ElapsedTicks;

            // ---- ARBOL ----
            sw.Restart();
            arbol.Buscar(numero);
            sw.Stop();
            tiempoArbol += sw.ElapsedTicks;
        }

        Console.WriteLine("\n===== RESULTADOS =====");

        Console.WriteLine(
            $"Tiempo promedio Arreglo: {tiempoArreglo / pruebas} ticks"
        );

        Console.WriteLine(
            $"Tiempo promedio Arbol: {tiempoArbol / pruebas} ticks"
        );

        Console.WriteLine(
            $"Tiempo promedio HashSet: {tiempoHash / pruebas} ticks"
        );
    }
}