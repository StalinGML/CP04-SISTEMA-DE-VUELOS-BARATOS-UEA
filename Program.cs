using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Program
{
    // Grafo: ciudad - lista de (destino, precio)
    static Dictionary<string, List<(string destino, int precio)>> grafo =
        new Dictionary<string, List<(string, int)>>();

    static void Main()
    {
        // Leer datos desde archivo
        LeerArchivo("vuelos.txt");

        int opcion;
        do
        {
            Console.WriteLine("\n=== SISTEMA DE VUELOS NACIONALES ===");
            Console.WriteLine("1. Mostrar todos los vuelos");
            Console.WriteLine("2. Consultar vuelos desde una ciudad");
            Console.WriteLine("3. Buscar ruta más barata");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            
            // Validación de entrada para opción del menú         
            string entrada = Console.ReadLine(); 
            if (!int.TryParse(entrada, out opcion))
            {
                Console.WriteLine("Ingrese un número válido.");
                opcion = -1;
                continue;
            }
            switch (opcion)
            {
                case 1:
                    MostrarVuelos();
                    break;
                case 2:
                    ConsultarCiudad();
                    break;
                case 3:
                    RutaMasBarata();
                    break;
                case 0:
                    Console.WriteLine("Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intente nuevamente.");
                    break;
            }

        } while (opcion != 0);
    }

    // Método para leer el archivo y construir el grafo
    static void LeerArchivo(string archivo)
    {
        foreach (var linea in File.ReadAllLines(archivo))
        {
            var partes = linea.Split('-');

            string origen = partes[0].Trim().ToLower();
            string destino = partes[1].Trim().ToLower();
            int precio = int.Parse(partes[2]);

            // Si la ciudad no existe en el diccionario, se crea
            if (!grafo.ContainsKey(origen))
                grafo[origen] = new List<(string, int)>();

            // Se agrega la conexión (vuelo)
            grafo[origen].Add((destino, precio));
            
            if (!grafo.ContainsKey(destino))
                grafo[destino] = new List<(string, int)>();
            grafo[destino].Add((origen, precio));
        }
    }

    // Mostrar todos los vuelos registrados
    static void MostrarVuelos()
    {
        Console.WriteLine("\n----------------------------------");
        Console.WriteLine("    Lista de vuelos Nacionales");
        Console.WriteLine("----------------------------------");

        foreach (var ciudad in grafo)
        {
            foreach (var vuelo in ciudad.Value)
            {
                Console.WriteLine($"{Capitalizar(ciudad.Key)} -> {Capitalizar(vuelo.destino)} : ${vuelo.precio}");
            }
        }
    }

    // Consultar vuelos desde una ciudad específica
    static void ConsultarCiudad()
    {
        Console.Write("\nIngrese ciudad: ");
        string ciudad = Console.ReadLine().Trim().ToLower();
        
        // Validación de entrada
        if (string.IsNullOrWhiteSpace(ciudad))
        {
            Console.WriteLine("Entrada inválida. Por favor, ingrese una ciudad válida.");
            return;
        }
        // validación de existencia de la ciudad en el grafo
        if (!grafo.ContainsKey(ciudad))
        {
            Console.WriteLine("Ciudad no cuenta con vuelos disponibles.");
            return;
        }

            Console.WriteLine("\n--------------------------------");
            Console.WriteLine($"      Vuelos desde {Capitalizar(ciudad)}");
            Console.WriteLine("--------------------------------");

            foreach (var vuelo in grafo[ciudad])
            {
                Console.WriteLine($"{Capitalizar(ciudad)} -> {Capitalizar(vuelo.destino)} : ${vuelo.precio}");
            }
    }

    // Buscar la ruta más barata entre dos ciudades
    static void RutaMasBarata()
    {
        Console.Write("\nOrigen: ");
        string origen = Console.ReadLine().Trim().ToLower();

        Console.Write("Destino: ");
        string destino = Console.ReadLine().Trim().ToLower();
        // Validación de entrada
        if (!grafo.ContainsKey(origen))
        {
            Console.WriteLine($"La ciudad de origen '{Capitalizar(origen)}' no existe.");
            return;
            }
        if (string.IsNullOrWhiteSpace(destino))
        {
            Console.WriteLine("Ingrese una ciudad destino válida.");
            return;
        }
        
        var costos = new Dictionary<string, int>();      // Guarda costos mínimos
        var visitados = new HashSet<string>();           // Nodos visitados
        var anteriores = new Dictionary<string, string>(); // Para reconstruir ruta

        // Inicializar costos en infinito
        foreach (var nodo in grafo.Keys)
            costos[nodo] = int.MaxValue;

        costos[origen] = 0;

        // Algoritmo tipo Dijkstra simplificado
        while (true)
        {
            string nodoActual = null;
            int costoMin = int.MaxValue;

            // Buscar nodo con menor costo no visitado
            foreach (var nodo in costos)
            {
                if (!visitados.Contains(nodo.Key) && nodo.Value < costoMin)
                {
                    costoMin = nodo.Value;
                    nodoActual = nodo.Key;
                }
            }

            if (nodoActual == null) break;

            visitados.Add(nodoActual);

            if (!grafo.ContainsKey(nodoActual)) continue;

            foreach (var vecino in grafo[nodoActual])
            {
                int nuevoCosto = costos[nodoActual] + vecino.precio;

                // Si encontramos un camino más barato, actualizamos
                if (!costos.ContainsKey(vecino.destino) || nuevoCosto < costos[vecino.destino])
                {
                    costos[vecino.destino] = nuevoCosto;
                    anteriores[vecino.destino] = nodoActual;
                }
            }
        }

        // Validar si existe ruta
        if (!costos.ContainsKey(destino) || costos[destino] == int.MaxValue)
        {
            Console.WriteLine($"No hay ruta disponible de {Capitalizar(origen)} hasta {Capitalizar(destino)}.");
            return;
        }

        // Reconstruir la ruta desde destino hasta origen
        List<string> ruta = new List<string>();
        string actual = destino;

        while (actual != null)
        {
            ruta.Insert(0, actual);
            anteriores.TryGetValue(actual, out actual);
        }

        // Mostrar resultado
        Console.WriteLine("\n----------------------------------");
        Console.WriteLine($"    Vuelo de {Capitalizar(origen)} a {Capitalizar(destino)}");
        Console.WriteLine("----------------------------------");
        Console.WriteLine($"Costo más barato: ${costos[(destino)]}");
        Console.WriteLine("Ruta: " + string.Join(" -> ", ruta.Select(c => Capitalizar(c))));
    }
    static string Capitalizar(string texto)
    {
        if (string.IsNullOrEmpty(texto)) return texto;
        return char.ToUpper(texto[0]) + texto.Substring(1).ToLower();
    }
}