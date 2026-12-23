using System;
using System.Collections;
using System.Collections.Generic;

namespace StockPC
{
    class Program
    {
        // Catálogo estático (Arrays paralelos y Diccionario)
        static string[] Productos = { "Procesador", "Tarjeta Grafica", "Memoria RAM(8gb)" };
        static decimal[] PreciosProductos = { 250m, 400m, 150m };

        static string[] Entregas = { "Recoger en tienda", "Envio a domicilio" };
        static decimal[] Suplementos = { 0m, 5m };

        static Dictionary<string, decimal> Servicios = new Dictionary<string, decimal>
        {
            { "Instalacion", 5m },
            { "Garantia", 30m },
            { "Revision", 50m }
        };

        static void Main(string[] args)
        {
            // Estructuras de datos principales en memoria
            List<string> clientes = new List<string>();
            List<decimal> importes = new List<decimal>();
            Dictionary<int, string> tickets = new Dictionary<int, string>();
            int[,] ventasMatriz = new int[Productos.Length, Entregas.Length];

            int opcion;
            do
            {
                MostrarMenu();
                opcion = LeerOpcion("Elige una opcion: ", 0, 4);

                switch (opcion)
                {
                    case 1:
                        RegistrarPedido(clientes, importes, tickets, ventasMatriz);
                        break;
                    case 2:
                        MostrarResumenSesion(clientes, importes);
                        break;
                    case 3:
                        MostrarHistorial(clientes, importes, tickets);
                        break;
                    case 4:
                        MostrarInformeActividad(ventasMatriz);
                        break;
                    case 0:
                        decimal totalSalir = 0m;
                        foreach (decimal imp in importes)
                        {
                            totalSalir += imp;
                        }
                        Console.WriteLine($"\nSaliendo... Operaciones confirmadas: {importes.Count} | Total acumulado: {totalSalir:F2} EUR");
                        break;
                }
            } while (opcion != 0);
        }

        // --- 3.1 MENÚ PRINCIPAL ---

        static void MostrarMenu()
        {
            Console.WriteLine("\n=== GESTION STOCK PC (UT3) ===");
            Console.WriteLine("1. Nueva operacion (Pedido)");
            Console.WriteLine("2. Resumen de la sesion");
            Console.WriteLine("3. Historial y consulta de justificantes");
            Console.WriteLine("4. Informe de actividad");
            Console.WriteLine("0. Salir");
        }

        // --- 3.2 LECTURA VALIDADA DE DATOS ---

        static string LeerTextoObligatorio(string mensaje)
        {
            string texto;
            do
            {
                Console.Write(mensaje);
                texto = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(texto))
                {
                    Console.WriteLine("Error: Este campo es obligatorio y no puede estar vacio.");
                }
            } while (string.IsNullOrWhiteSpace(texto));

            return texto.Trim();
        }

        static int LeerOpcion(string mensaje, int min, int max)
        {
            int valor;
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out valor) && valor >= min && valor <= max)
                {
                    return valor;
                }
                Console.WriteLine($"Opcion fuera de rango. Introduce un numero entre {min} y {max}.");
            }
        }

        static decimal LeerDecimalPositivo(string mensaje)
        {
            decimal valor;
            while (true)
            {
                Console.Write(mensaje);
                if (decimal.TryParse(Console.ReadLine(), out valor) && valor >= 0m)
                {
                    return valor;
                }
                Console.WriteLine("Importe no valido. Introduce una cantidad numerica valida.");
            }
        }
    }
}
