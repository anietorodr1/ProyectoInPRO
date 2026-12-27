# STOCK PC - Gestión de una tienda de informática

## 1. Descripción del proyecto
**Stock PC** es una aplicación de consola desarrollada en C# para gestionar las ventas y pedidos de una tienda de informática. Este proyecto corresponde a la ampliación de la UT3, donde se ha modularizado el código mediante métodos estáticos y se han incorporado diversas estructuras de datos en memoria.

El programa permite a los clientes comprar componentes informáticos, gestionar servicios adicionales, elegir el método de entrega y realizar el pago de sus compras.

Además, permite consultar estadísticas de la sesión, revisar el historial de pedidos recuperando justificantes anteriores por su número y visualizar un informe de actividad por producto y modalidad de entrega.

## 2. Funcionalidades
La aplicación cuenta con las siguientes funcionalidades:

* **Menú principal:** permite registrar una nueva operación (pedido), consultar el resumen de la sesión, acceder al historial y consulta de justificantes, ver el informe de actividad o salir del programa mostrando el resumen final.
* **Datos del cliente y validación:** solicita el nombre del cliente y comprueba que no esté vacío. Todas las entradas numéricas y de texto están validadas para evitar errores o valores fuera de rango.
* **Selección de productos:** permite elegir entre tres componentes informáticos:
  * Procesador: 250,00 €.
  * Tarjeta gráfica: 400,00 €.
  * Memoria RAM (8 GB): 150,00 €.
* **Método de entrega:** permite recoger el pedido en tienda gratuitamente (0,00 €) o recibirlo a domicilio por 5,00 € (en este último caso solicita obligatoriamente la dirección de entrega).
* **Servicios adicionales:** permite añadir o quitar los siguientes servicios mostrando la cantidad y el total provisional tras cada cambio:
  * Instalación: 5,00 €.
  * Garantía: 30,00 €.
  * Revisión: 50,00 €.
* **Control de servicios:** evita que se añada un mismo servicio más de una vez en una compra y permite eliminar servicios ya seleccionados antes de confirmar.
* **Descuento:** aplica un descuento del 10 % sobre el subtotal cuando se contratan los tres servicios adicionales.
* **Gestión del pago:** muestra el desglose previo, solicita confirmación, pide el dinero al cliente comprobando que sea suficiente para pagar la compra y calcula el cambio a devolver.
* **Ticket de compra (Justificante):** genera, muestra y guarda un justificante numerado con los datos del cliente, el producto, la modalidad de entrega (y dirección si procede), los servicios, el descuento, el total, el importe entregado y el cambio.
* **Estadísticas (Resumen de la sesión):** permite consultar el número de pedidos realizados, la recaudación total, el importe medio y el pedido más caro junto con el nombre del cliente.
* **Historial y consulta de justificantes:** muestra el listado cronológico de las operaciones confirmadas y permite buscar y volver a imprimir el justificante original de cualquier pedido introduciendo su número de operación.
* **Informe de actividad:** presenta una tabla cruzada con el recuento de pedidos confirmados combinando cada categoría de producto con cada modalidad de entrega, mostrando los totales por categoría, por modalidad y el total de la sesión.

## 3. Tecnologías utilizadas
* **Lenguaje de programación:** C#.
* **Plataforma:** .NET.
* **Editor de código:** Visual Studio Code.
* **Control de versiones:** Git y GitHub.
* **Seguimiento de actividad:** WakaTime.

## 4. Estructura del proyecto
* `Program.cs`: contiene el código fuente modularizado en métodos estáticos y toda la lógica de la aplicación.
* `ProyectoInPRO.csproj`: archivo de configuración del proyecto.
* `README.md`: documentación del proyecto e instrucciones de ejecución.

## 5. Cómo ejecutar el programa
1. Descargar o clonar el repositorio de GitHub.
2. Abrir la carpeta del proyecto en Visual Studio Code.
3. Abrir una terminal dentro de la carpeta del proyecto.
4. Ejecutar el siguiente comando:
   ```bash
   dotnet run
   ```
5. Seguir las instrucciones que aparecen por consola para registrar pedidos o consultar los informes y estadísticas de la tienda.

## 6. Información adicional
* Los datos de los pedidos, los justificantes y las estadísticas se mantienen en memoria durante la ejecución del programa mediante arrays paralelos, listas (`List<>`), diccionarios (`Dictionary<>`) y una matriz bidimensional (`int[,]`). Al cerrar la aplicación, los datos se reinician y no se guardan permanentemente.


Los datos de los pedidos y las estadísticas se mantienen durante la ejecución del programa. Al cerrar la aplicación, los datos se reinician y no se guardan permanentemente.
