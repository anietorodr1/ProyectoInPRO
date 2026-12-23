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
    }
}
