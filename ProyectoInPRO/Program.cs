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

        // --- 3.3 Y 3.4 SELECCIÓN DE CATÁLOGO, COMPLEMENTOS Y MODALIDAD ---

        static int ElegirConPrecio(string titulo, string[] nombres, decimal[] precios)
        {
            Console.WriteLine($"\n--- {titulo} ---");
            for (int i = 0; i < nombres.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {nombres[i]} ({precios[i]:F2} EUR)");
            }
            return LeerOpcion("Selecciona una opcion: ", 1, nombres.Length) - 1;
        }

        static List<string> ElegirServicios(decimal precioBaseActual)
        {
            List<string> disponibles = new List<string>(Servicios.Keys);
            List<string> elegidos = new List<string>();
            int opcion;

            do
            {
                Console.WriteLine("\n--- SERVICIOS ADICIONALES ---");
                for (int i = 0; i < disponibles.Count; i++)
                {
                    string nombre = disponibles[i];
                    string marca = elegidos.Contains(nombre) ? " [AÑADIDO]" : "";
                    Console.WriteLine($"{i + 1}. {nombre} (+{Servicios[nombre]:F2} EUR){marca}");
                }
                Console.WriteLine("0. Confirmar servicios y continuar");
                Console.WriteLine("-1. Quitar un servicio seleccionado");

                // Muestra cantidad y total provisional tras cada cambio
                decimal provisional = precioBaseActual + CalcularServicios(elegidos);
                Console.WriteLine($"[Seleccionados: {elegidos.Count} | Total provisional: {provisional:F2} EUR]");

                opcion = LeerOpcion("Elige opcion: ", -1, disponibles.Count);

                if (opcion > 0)
                {
                    string seleccionado = disponibles[opcion - 1];
                    if (elegidos.Contains(seleccionado))
                    {
                        Console.WriteLine("Aviso: Ese servicio ya esta en tu lista.");
                    }
                    else
                    {
                        elegidos.Add(seleccionado);
                        Console.WriteLine($"Servicio '{seleccionado}' añadido.");
                    }
                }
                else if (opcion == -1)
                {
                    QuitarServicio(elegidos);
                }

            } while (opcion != 0);

            return elegidos;
        }

        static void QuitarServicio(List<string> elegidos)
        {
            if (elegidos.Count == 0)
            {
                Console.WriteLine("No hay servicios seleccionados para quitar.");
                return;
            }

            Console.WriteLine("\nServicios actuales:");
            for (int i = 0; i < elegidos.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {elegidos[i]}");
            }

            int pos = LeerOpcion("Numero del servicio a quitar (0 para cancelar): ", 0, elegidos.Count);
            if (pos > 0)
            {
                string eliminado = elegidos[pos - 1];
                elegidos.RemoveAt(pos - 1);
                Console.WriteLine($"Servicio '{eliminado}' eliminado.");
            }
        }

        // --- 4.1 CÁLCULO Y VALIDACIÓN DE PAGO ---

        static decimal CalcularServicios(List<string> elegidos)
        {
            decimal suma = 0m;
            foreach (string item in elegidos)
            {
                suma += Servicios[item];
            }
            return suma;
        }

        static decimal CalcularDescuento(decimal subtotal, int cantidadServicios)
        {
            // Ajuste condicionado: 10% de descuento si contrata los 3 servicios
            return cantidadServicios == 3 ? subtotal * 0.10m : 0m;
        }

        static decimal CalcularTotalOperacion(decimal precioProd, decimal precioEnvio, List<string> servicios, out decimal descuentoAplicado)
        {
            decimal precioServ = CalcularServicios(servicios);
            decimal subtotal = precioProd + precioEnvio + precioServ;
            descuentoAplicado = CalcularDescuento(subtotal, servicios.Count);
            decimal total = subtotal - descuentoAplicado;

            Console.WriteLine("\n--- DESGLOSE ANTES DE CONFIRMAR ---");
            Console.WriteLine($"Producto base:    {precioProd:F2} EUR");
            Console.WriteLine($"Modalidad envio:  {precioEnvio:F2} EUR");
            Console.WriteLine($"Servicios ({servicios.Count}):    {precioServ:F2} EUR");
            Console.WriteLine($"Descuento pack:  -{descuentoAplicado:F2} EUR");
            Console.WriteLine($"TOTAL A PAGAR:    {total:F2} EUR");

            return total;
        }

        static decimal ValidarPagoYCalcularCambio(decimal totalAPagar)
        {
            decimal entregado;
            while (true)
            {
                entregado = LeerDecimalPositivo($"Introduce importe entregado (Total {totalAPagar:F2} EUR): ");
                if (entregado >= totalAPagar)
                {
decimal cambio = entregado - totalAPagar;
Console.WriteLine($"Pago aceptado. Cambio a devolver: {cambio:F2} EUR");
return entregado;
}
Console.WriteLine($"Pago insuficiente. Faltan {(totalAPagar - entregado):F2} EUR. Vuelve a introducir el importe completo.");
}
}

        // --- 4.2 GENERACIÓN DE JUSTIFICANTE ---

        static string GenerarJustificante(int numOp, string cliente, string producto, decimal precioProd,
                                        string entrega, decimal precioEnvio, string direccion,
                                        List<string> servicios, decimal descuento, decimal total, decimal entregado)
        {
            string listaServ = servicios.Count > 0 ? string.Join(", ", servicios) : "Ninguno";
            decimal cambio = entregado - total;
            string texto = $"\n========================================\n" +
                        $"JUSTIFICANTE DE OPERACION #{numOp}\n" +
                        $"Cliente:   {cliente}\n" +
                        $"Producto:  {producto} ({precioProd:F2} EUR)\n" +
                        $"Modalidad: {entrega} ({precioEnvio:F2} EUR)\n";
            if (!string.IsNullOrEmpty(direccion))
            {
                texto += $"Direccion: {direccion}\n";
            }
            texto += $"Servicios: {listaServ} ({CalcularServicios(servicios):F2} EUR)\n" +
                    $"Descuento: -{descuento:F2} EUR\n" +
                    $"----------------------------------------\n" +
                    $"TOTAL:     {total:F2} EUR\n" +
                    $"Entregado: {entregado:F2} EUR\n" +
                    $"Cambio:    {cambio:F2} EUR\n" +
                    $"========================================";
            return texto;
        }

        // --- REGISTRO COMPLETO DE PEDIDO ---

        static void RegistrarPedido(List<string> clientes, List<decimal> importes, Dictionary<int, string> tickets, int[,] ventasMatriz)
        {
            string cliente = LeerTextoObligatorio("\nIntroduce el nombre del cliente: ");
            int idxProducto = ElegirConPrecio("CATALOGO DE COMPONENTES", Productos, PreciosProductos);
            int idxEntrega = ElegirConPrecio("MODALIDAD DE ENTREGA", Entregas, Suplementos);

            // Dato adicional condicional si elige Envío a domicilio (índice 1)
            string direccion = "";
            if (idxEntrega == 1)
            {
                direccion = LeerTextoObligatorio("Introduce la direccion de entrega: ");
            }

            decimal baseActual = PreciosProductos[idxProducto] + Suplementos[idxEntrega];
            List<string> serviciosElegidos = ElegirServicios(baseActual);
            decimal total = CalcularTotalOperacion(PreciosProductos[idxProducto], Suplementos[idxEntrega], serviciosElegidos, out decimal descuento);

            int confirmar = LeerOpcion("¿Confirmar y pasar al cobro? (1 = Si, 0 = Cancelar): ", 0, 1);
            if (confirmar == 0)
            {
                Console.WriteLine("Operacion cancelada. No se ha registrado ningun dato.");
                return;
            }

            decimal entregado = ValidarPagoYCalcularCambio(total);

            // Registro único tras confirmar
            int numOperacion = tickets.Count + 1;
            clientes.Add(cliente);
            importes.Add(total);
            ventasMatriz[idxProducto, idxEntrega]++;

            string justificante = GenerarJustificante(
                numOperacion, cliente, Productos[idxProducto], PreciosProductos[idxProducto],
                Entregas[idxEntrega], Suplementos[idxEntrega], direccion,
                serviciosElegidos, descuento, total, entregado
            );

            tickets.Add(numOperacion, justificante);
            Console.WriteLine(justificante);
        }

        // --- 4.3 RESUMEN DE LA SESIÓN E HISTORIAL ---

        static void MostrarResumenSesion(List<string> clientes, List<decimal> importes)
        {
            Console.WriteLine("\n--- RESUMEN DE LA SESION ---");
            if (importes.Count == 0)
            {
                Console.WriteLine("La sesion esta vacia. Aun no hay operaciones confirmadas.");
                return;
            }

            decimal suma = 0m;
            decimal maxImporte = importes[0];
            int indiceMax = 0;

            for (int i = 0; i < importes.Count; i++)
            {
                suma += importes[i];
                // Conserva la primera operacion en caso de empate (estrictamente mayor '>')
                if (importes[i] > maxImporte)
                {
                    maxImporte = importes[i];
                    indiceMax = i;
                }
            }

            decimal media = suma / importes.Count;
            Console.WriteLine($"Operaciones confirmadas: {importes.Count}");
            Console.WriteLine($"Recaudacion total:       {suma:F2} EUR");
            Console.WriteLine($"Importe medio:           {media:F2} EUR");
            Console.WriteLine($"Mayor operacion:         {maxImporte:F2} EUR (Cliente: {clientes[indiceMax]})");
        }

        static void MostrarHistorial(List<string> clientes, List<decimal> importes, Dictionary<int, string> tickets)
        {
            Console.WriteLine("\n--- HISTORIAL DE OPERACIONES ---");
            if (clientes.Count == 0)
            {
                Console.WriteLine("No hay operaciones registradas en esta sesion.");
                return;
            }

            for (int i = 0; i < clientes.Count; i++)
            {
                Console.WriteLine($"Operacion #{i + 1} | Cliente: {clientes[i]} | Total: {importes[i]:F2} EUR");
            }

            int numConsulta = LeerOpcion("\nIntroduce el numero de operacion para ver su justificante (0 para volver): ", 0, int.MaxValue);
            if (numConsulta == 0) return;

            // Comprueba la clave antes de consultarla
            if (tickets.ContainsKey(numConsulta))
            {
                Console.WriteLine(tickets[numConsulta]);
            }
            else
            {
                Console.WriteLine($"Aviso: No existe ningun justificante con el numero #{numConsulta}.");
            }
        }

        // --- 4.4 INFORME DE ACTIVIDAD ---

        static void MostrarInformeActividad(int[,] ventasMatriz)
        {
            Console.WriteLine("\n--- INFORME DE ACTIVIDAD (CATEGORIA x MODALIDAD) ---");
            int filas = ventasMatriz.GetLength(0);
            int columnas = ventasMatriz.GetLength(1);

            int[] totalesPorCategoria = new int[filas];
            int[] totalesPorModalidad = new int[columnas];
            int totalSesion = 0;

            // Dos bucles para calcular todos los totales
            for (int f = 0; f < filas; f++)
            {
                for (int c = 0; c < columnas; c++)
                {
                    int valor = ventasMatriz[f, c];
                    totalesPorCategoria[f] += valor;
                    totalesPorModalidad[c] += valor;
                    totalSesion += valor;
                }
            }

            Console.WriteLine($"{"Categoria",-20} | {Entregas[0],-18} | {Entregas[1],-18} | Total Cat.");
            Console.WriteLine(new string('-', 76));

            for (int f = 0; f < filas; f++)
            {
                Console.WriteLine($"{Productos[f],-20} | {ventasMatriz[f, 0],-18} | {ventasMatriz[f, 1],-18} | {totalesPorCategoria[f]}");
            }

            Console.WriteLine(new string('-', 76));
            Console.WriteLine($"{"Total Modalidad",-20} | {totalesPorModalidad[0],-18} | {totalesPorModalidad[1],-18} | {totalSesion}");
        }
    }
}
