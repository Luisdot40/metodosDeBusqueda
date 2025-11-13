using System;
using System.Text;

namespace Busquedas
{
    /// Practica Métodos de Búsqueda Aplicados a Problemas Reales
    /// - Busqueda secuencial
    /// - Busqueda binaria
    /// - Busqueda externa 
    class Program
    {
        static void Main(string[] args)
        {
            // Configuramos la consola para poder mostrar acentos correctamente.
            Console.OutputEncoding = Encoding.UTF8;

            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("   METODOS DE BUSQUEDA");
                Console.WriteLine("1. Busqueda Secuencial - Asistencia");
                Console.WriteLine("2. Busqueda Secuencial - Productos agotados");
                Console.WriteLine("3. Busqueda Binaria - Notas");
                Console.WriteLine("4. Busqueda Binaria - Códigos de descuento");
                Console.WriteLine("5. Busqueda Externa simulada - Clientes");
                Console.WriteLine("0. Salir");
                Console.WriteLine("======================================");
                Console.Write("Elige una opcion: ");

                // convertimos lo que el usuario escribio a entero.
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = -1; // Si falla, ponemos un valor invalido.
                }

                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        EjecutarAsistencia();
                        break;
                    case 2:
                        EjecutarAgotados();
                        break;
                    case 3:
                        EjecutarNotas();
                        break;
                    case 4:
                        EjecutarCodigosDescuento();
                        break;
                    case 5:
                        EjecutarBusquedaExterna();
                        break;
                    case 0:
                        Console.WriteLine("Saliendo del programa...");
                        Pausa();
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intenta de nuevo.");
                        Pausa();
                        break;
                }

            } while (opcion != 0);
        }
       
        /// Pausa la ejecucion hasta que el usuario presione una tecla.      
        static void Pausa()
        {
            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // PARTE I – BUSQUEDA SECUENCIAL
        /// Ejercicio 1: Verificar asistencia en lista.
        /// Dado un arreglo de nombres, se busca un nombre con busqueda secuencial.
        static void EjecutarAsistencia()
        {
            Console.Clear();
            Console.WriteLine("=== Parte I - Ejercicio 1: Verificar asistencia ===\n");

            // Arreglo con nombres de estudiantes inscritos.
            string[] nombres = { "Ana", "Luis", "María", "Carlos", "Pedro", "Lucía" };

            Console.WriteLine("Lista de estudiantes inscritos:");
            foreach (string n in nombres)
            {
                Console.WriteLine("- " + n);
            }

            Console.Write("\nIntroduce el nombre del estudiante a buscar: ");
            string nombreBuscado = Console.ReadLine() ?? string.Empty;

            // Llamamos a la función de búsqueda secuencial.
            int posicion = BusquedaSecuencial(nombres, nombreBuscado);

            if (posicion >= 0)
            {
                Console.WriteLine($"\nEl estudiante {nombreBuscado} SÍ está en la lista. (Índice: {posicion})");
            }
            else
            {
                Console.WriteLine($"\nEl estudiante {nombreBuscado} NO está en la lista.");
            }

            Pausa();
        }

        /// Ejercicio 2: Revisar si un producto está agotado.
        /// Se busca un producto en una lista de productos agotados usando búsqueda secuencial.
        static void EjecutarAgotados()
        {
            Console.Clear();
            Console.WriteLine("=== Parte I - Ejercicio 2: Productos agotados ===\n");

            // Lista de productos que actualmente están agotados.
            string[] productosAgotados =
            {
                "Arroz 5lb",
                "Aceite 16oz",
                "Leche en polvo",
                "Azucar 1lb",
                "Mistolin 1L"
            };

            Console.WriteLine("Lista de productos agotados:");
            for (int i = 0; i < productosAgotados.Length; i++)
            {
                Console.WriteLine($"{i}. {productosAgotados[i]}");
            }

            Console.Write("\nIntroduce el nombre del producto a buscar: ");
            string productoBuscado = Console.ReadLine() ?? string.Empty;

            int posicion = BusquedaSecuencial(productosAgotados, productoBuscado);

            if (posicion >= 0)
            {
                Console.WriteLine($"\nEl producto \"{productoBuscado}\" está AGOTADO. (Posición: {posicion})");
            }
            else
            {
                Console.WriteLine($"\nEl producto \"{productoBuscado}\" NO está en la lista de agotados (podría estar disponible).");
            }

            Pausa();
        }

        /// Búsqueda secuencial genérica para arreglos de cadenas.
        /// Recorre el arreglo desde el inicio hasta el final comparando elemento por elemento.
        /// Devuelve el índice encontrado o -1 si no está.

        static int BusquedaSecuencial(string[] arreglo, string buscado)
        {
            // Recorremos todo el arreglo desde la posición 0 hasta Length-1.
            for (int i = 0; i < arreglo.Length; i++)
            {
                // Comparamos ignorando mayúsculas/minúsculas.
                if (arreglo[i].Equals(buscado, StringComparison.OrdinalIgnoreCase))
                {
                    return i; // Si lo encontramos, devolvemos el índice.
                }
            }

            // Si terminamos el ciclo y no se encontró, devolvemos -1.
            return -1;
        }

        // PARTE II – BÚSQUEDA BINARIA
        /// Ejercicio 1: Buscar calificación específica en un arreglo ORDENADO.

        static void EjecutarNotas()
        {
            Console.Clear();
            Console.WriteLine("=== Parte II - Ejercicio 1: Buscar calificación ===\n");

            // Arreglo de notas finales ordenadas de menor a mayor.
            int[] notas = { 60, 65, 70, 75, 80, 85, 90, 95, 100 };

            Console.WriteLine("Notas finales ordenadas:");
            foreach (int n in notas)
            {
                Console.Write(n + " ");
            }

            Console.Write("\n\nIntroduce la nota a buscar: ");

            // Intentamos convertir la entrada a entero.
            if (!int.TryParse(Console.ReadLine(), out int notaBuscada))
            {
                Console.WriteLine("Entrada invalida. Debes introducir un numero entero.");
                Pausa();
                return;
            }

            // Usamos búsqueda binaria (porque el arreglo está ordenado).
            int posicion = BusquedaBinaria(notas, notaBuscada);

            if (posicion >= 0)
            {
                Console.WriteLine($"\nLa nota {notaBuscada} Sí se encontro en el arreglo (indice {posicion}).");
            }
            else
            {
                Console.WriteLine($"\nLa nota {notaBuscada} No se encontro en el arreglo.");
            }

            Pausa();
        }

        /// Ejercicio 2: Validación de código de descuento en un arreglo ORDENADO.

        static void EjecutarCodigosDescuento()
        {
            Console.Clear();
            Console.WriteLine("=== Parte II - Ejercicio 2: Validar código de descuento ===\n");

            // Arreglo de códigos de descuento numéricos ordenados.
            int[] codigosDescuento = { 1001, 1005, 1010, 1020, 1030, 1050, 1080 };

            Console.WriteLine("Listado de codigos de descuento validos:");
            foreach (int c in codigosDescuento)
            {
                Console.Write(c + " ");
            }

            Console.Write("\n\nIntroduce el codigo de descuento que deseas validar: ");

            if (!int.TryParse(Console.ReadLine(), out int codigoBuscado))
            {
                Console.WriteLine("Entrada invalida. Debes introducir un número entero.");
                Pausa();
                return;
            }

            int posicion = BusquedaBinaria(codigosDescuento, codigoBuscado);

            if (posicion >= 0)
            {
                Console.WriteLine($"\nEl codigo {codigoBuscado} es valido. Se encuentra en la posicion {posicion}.");
            }
            else
            {
                Console.WriteLine($"\nEl código {codigoBuscado} no es valido.");
            }

            Pausa();
        }

        /// Implementación de búsqueda binaria para un arreglo de enteros.
        /// Requiere que el arreglo esté ordenado.

        static int BusquedaBinaria(int[] arreglo, int buscado)
        {
            int izquierda = 0;                 // Indice inicial del rango. 
            int derecha = arreglo.Length - 1;  // Indice final del rango.

            // Mientras el rango sea válido la izquierda no sobrepasa a derecha
            while (izquierda <= derecha)
            {
                // Calculamos la posición media del rango actual.
                int medio = (izquierda + derecha) / 2;

                if (arreglo[medio] == buscado)
                {
                    // Encontramos el elemento en la posicion media.
                    return medio;
                }
                else if (buscado < arreglo[medio])
                {
                    // El valor buscado es menor que el valor en medio.
                    // Descartamos la mitad derecha y nos movemos.
                    derecha = medio - 1;
                }
                else
                {
                    // El valor buscado es mayor que el valor en medio.
                    // Descartamos la mitad izquierda y nos movemos izquierda.
                    izquierda = medio + 1;
                }
            }

            // Si salimos del ciclo significa que el elemento no está en el arreglo.
            return -1;
        }

        // PARTE III – BUSQUEDA EXTERNA 

        /// Ejercicio 1: Verificar existencia de un cliente en registro masivo.
        /// Simulamos un archivo grande de clientes usando un arreglo de más de 1000 cedulas.
        /// Como estan ordenadas aplicamos busqueda binaria.
        static void EjecutarBusquedaExterna()
        {
            Console.Clear();
            Console.WriteLine("=== Parte III: Búsqueda externa simulada (clientes) ===\n");

            const int cantidadClientes = 1000;

            // Arreglo de cedulas.
            long[] cedulas = new long[cantidadClientes];

            // Simulamos un registro masivo en disco llenando el arreglo con cédulas ficticias consecutivas.
            long cedulaInicial = 10000000000; 
            for (int i = 0; i < cantidadClientes; i++)
            {
                cedulas[i] = cedulaInicial + i;
            }

            Console.WriteLine($"Se genero un registro simulado de {cantidadClientes} clientes.");
            Console.WriteLine($"El rango de cedulas valido es desde {cedulas[0]} hasta {cedulas[cantidadClientes - 1]}.");

            Console.Write("\nIntroduce la cedula del cliente que deseas buscar: ");

            if (!long.TryParse(Console.ReadLine(), out long cedulaBuscada))
            {
                Console.WriteLine("Entrada invalida. Debes introducir un numero.");
                Pausa();
                return;
            }

            // Como el arreglo esta ordenado, aqui usamos busqueda binaria en versión para long
            int posicion = BusquedaBinariaLong(cedulas, cedulaBuscada);

            if (posicion >= 0)
            {
                Console.WriteLine($"\nCliente encontrado en la posicion {posicion} del registro simulado.");
            }
            else
            {
                Console.WriteLine("\nCliente NO encontrado en el registro simulado.");
            }

            Pausa();
        }

        
        /// Busqueda binaria para arreglos de tipo long 
       
        static int BusquedaBinariaLong(long[] arreglo, long buscado)
        {
            int izquierda = 0;
            int derecha = arreglo.Length - 1;

            while (izquierda <= derecha)
            {
                int medio = (izquierda + derecha) / 2;

                if (arreglo[medio] == buscado)
                {
                    return medio;
                }
                else if (buscado < arreglo[medio])
                {
                    derecha = medio - 1;
                }
                else
                {
                    izquierda = medio + 1;
                }
            }

            return -1;
        }
    }
}
