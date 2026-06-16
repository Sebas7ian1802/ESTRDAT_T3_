#nullable disable
using System;

namespace UberSimulator
{
    class Program
    {
        static Carro[] carros = new Carro[100];
        static int totalCarros = 0;
        static Graph grafo = new Graph();

        static void Main(string[] args)
        {
            InicializarDatosPrueba();

            int opcion = 0;
            while (opcion != 9)
            {
                Console.WriteLine("\n=== UBER SIMULATOR ===");
                Console.WriteLine("1 - Agrega Carro");
                Console.WriteLine("2 - Modifica Tipo Carro");
                Console.WriteLine("3 - Agrega Arista");
                Console.WriteLine("4 - Asignar Ubicaciones a Taxis");
                Console.WriteLine("5 - Busca Taxis Cercanos");
                Console.WriteLine("6 - Distancia entre 2 puntos");
                Console.WriteLine("7 - Tomar Taxi");
                Console.WriteLine("9 - Fin");
                Console.Write("Seleccione opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion)) continue;

                switch (opcion)
                {
                    case 1: OpcionAgregaCarro(); break;
                    case 2: OpcionModificaTipo(); break;
                    case 3: OpcionAgregaArista(); break;
                    case 4: OpcionAsignarUbicaciones(); break;
                    case 5: OpcionBuscaTaxisCercanos(); break;
                    case 6: OpcionDistancia(); break;
                    case 7: OpcionTomarTaxi(); break;
                    case 9: Console.WriteLine("Saliendo..."); break;
                    default: Console.WriteLine("Opción no válida."); break;
                }
            }
        }

        static void OpcionAgregaCarro()
        {
            Carro c = new Carro();
            Console.Write("Placa: "); c.Placa = Console.ReadLine();
            Console.Write("Color: "); c.Color = Console.ReadLine();
            Console.Write("Tipo (1=Particular, 2=Taxi): ");
            c.Tipo = Console.ReadLine() == "2" ? TipoCar.Taxi : TipoCar.Particular;

            if (c.Tipo == TipoCar.Taxi)
            {
                Console.Write("Soles x Minuto: ");
                c.SolesXMin = double.Parse(Console.ReadLine());
                c.Vertice = grafo.GetRandomVertex();
            }
            carros[totalCarros++] = c;
            Console.WriteLine("Carro agregado correctamente.");
        }

        static void OpcionModificaTipo()
        {
            Console.Write("Ingrese Placa del carro a modificar: ");
            string placa = Console.ReadLine();
            for (int i = 0; i < totalCarros; i++)
            {
                if (carros[i].Placa == placa)
                {
                    Console.Write("Nuevo Tipo (1=Particular, 2=Taxi): ");
                    carros[i].Tipo = Console.ReadLine() == "2" ? TipoCar.Taxi : TipoCar.Particular;

                    if (carros[i].Tipo == TipoCar.Taxi)
                    {
                        Console.Write("Soles x Minuto: ");
                        carros[i].SolesXMin = double.Parse(Console.ReadLine());
                        carros[i].Vertice = grafo.GetRandomVertex();
                    }
                    else
                    {
                        carros[i].SolesXMin = 0;
                        carros[i].Vertice = -1;
                    }
                    Console.WriteLine("Carro modificado.");
                    return;
                }
            }
            Console.WriteLine("Placa no encontrada.");
        }

        static void OpcionAgregaArista()
        {
            Console.Write("Vértice Origen (int): "); int v1 = int.Parse(Console.ReadLine());
            Console.Write("Vértice Destino (int): "); int v2 = int.Parse(Console.ReadLine());
            Console.Write("Distancia (km): "); double d = double.Parse(Console.ReadLine());
            Console.Write("Tiempo (min): "); double t = double.Parse(Console.ReadLine());

            if (grafo.AddEdge(v1, v2, d, t))
                Console.WriteLine("Arista creada exitosamente.");
            else
                Console.WriteLine("Error: Los vértices ya están conectados.");
        }

        static void OpcionAsignarUbicaciones()
        {
            for (int i = 0; i < totalCarros; i++)
            {
                if (carros[i].Tipo == TipoCar.Taxi)
                {
                    carros[i].Vertice = grafo.GetRandomVertex();
                }
            }
            Console.WriteLine("Ubicaciones asignadas a todos los taxis.");
        }

        static void OpcionBuscaTaxisCercanos()
        {
            Console.Write("Vértice central: ");
            int v = int.Parse(Console.ReadLine());

            ReachableList reachable = new ReachableList();
            grafo.FindReachable(v, 0, 2, 0, reachable); // Hasta nivel 2

            Console.WriteLine("\nTaxis Cercanos (hasta 2 niveles):");
            bool found = false;
            for (int i = 0; i < totalCarros; i++)
            {
                if (carros[i].Tipo == TipoCar.Taxi)
                {
                    double time = reachable.GetTime(carros[i].Vertice);
                    if (time >= 0)
                    {
                        Console.WriteLine($"- Taxi Placa: {carros[i].Placa}, Vértice Actual: {carros[i].Vertice}");
                        found = true;
                    }
                }
            }
            if (!found) Console.WriteLine("Ningún taxi cercano.");
        }

        static void OpcionDistancia()
        {
            Console.Write("Vértice Origen: "); int v1 = int.Parse(Console.ReadLine());
            Console.Write("Vértice Destino: "); int v2 = int.Parse(Console.ReadLine());

            double bestDist = double.MaxValue;
            double bestTime = double.MaxValue;
            bool found = false;

            grafo.FindBestPath(v1, v2, 0, 3, 0, 0, new CustomIntList(), ref bestDist, ref bestTime, ref found);

            if (found)
                Console.WriteLine($"Conectados (<= 3 niveles). Distancia: {bestDist} km, Tiempo: {bestTime} min.");
            else
                Console.WriteLine("No están conectados o superan los 3 niveles de distancia.");
        }

        static void OpcionTomarTaxi()
        {
            Console.Write("Vértice de Origen (donde está usted): "); int vOrig = int.Parse(Console.ReadLine());
            Console.Write("Vértice de Destino (a donde va): "); int vDest = int.Parse(Console.ReadLine());

            // Validar ruta de viaje hasta nivel 3
            double tripDist = double.MaxValue, tripTime = double.MaxValue;
            bool tripFound = false;
            grafo.FindBestPath(vOrig, vDest, 0, 3, 0, 0, new CustomIntList(), ref tripDist, ref tripTime, ref tripFound);

            if (!tripFound)
            {
                Console.WriteLine("Carrera rechazada: El destino está a más de 3 niveles de distancia.");
                return;
            }

            // Buscar taxis cerca del origen (hasta nivel 2)
            ReachableList nearby = new ReachableList();
            grafo.FindReachable(vOrig, 0, 2, 0, nearby);

            Console.WriteLine($"\nRuta Válida. Tiempo estimado de viaje: {tripTime} min.");
            Console.WriteLine("Taxis disponibles:");

            int optionIndex = 1;
            int[] validTaxis = new int[totalCarros]; // Guardamos índices de los carros válidos
            int validCount = 0;

            for (int i = 0; i < totalCarros; i++)
            {
                if (carros[i].Tipo == TipoCar.Taxi)
                {
                    double timeToArrive = nearby.GetTime(carros[i].Vertice);
                    if (timeToArrive >= 0)
                    {
                        double cost = carros[i].SolesXMin * tripTime;
                        Console.WriteLine($"[{optionIndex}] Taxi {carros[i].Placa} | Llegará en: {timeToArrive} min | Costo carrera: S/. {cost:F2}");
                        validTaxis[validCount++] = i;
                        optionIndex++;
                    }
                }
            }

            if (validCount == 0)
            {
                Console.WriteLine("No hay taxis cercanos (hasta 2 niveles) para realizar la carrera.");
                return;
            }

            Console.Write("\nElija el número de taxi: ");
            int sel = int.Parse(Console.ReadLine());
            if (sel >= 1 && sel <= validCount)
            {
                int cIdx = validTaxis[sel - 1];
                double costoFinal = carros[cIdx].SolesXMin * tripTime;
                Console.WriteLine($"\n¡Carrera confirmada! Por favor, Yapear S/. {costoFinal:F2} al Taxi {carros[cIdx].Placa}.");
            }
            else
            {
                Console.WriteLine("Selección inválida.");
            }
        }

        static void InicializarDatosPrueba()
        {
            // 10 Vértices (Id: 1 al 10) y 10 Aristas
            grafo.AddEdge(1, 2, 2.5, 5);
            grafo.AddEdge(2, 3, 1.2, 3);
            grafo.AddEdge(3, 4, 3.0, 7);
            grafo.AddEdge(4, 5, 1.5, 4);
            grafo.AddEdge(5, 6, 2.0, 6);
            grafo.AddEdge(6, 7, 0.8, 2);
            grafo.AddEdge(7, 8, 4.0, 10);
            grafo.AddEdge(8, 9, 1.0, 3);
            grafo.AddEdge(9, 10, 2.2, 5);
            grafo.AddEdge(10, 1, 3.5, 8); // Cierra un ciclo perimetral

            // 4 Taxis
            carros[totalCarros++] = new Carro { Placa = "TX-001", Color = "Blanco", Tipo = TipoCar.Taxi, SolesXMin = 0.8, Vertice = 2 };
            carros[totalCarros++] = new Carro { Placa = "TX-002", Color = "Amarillo", Tipo = TipoCar.Taxi, SolesXMin = 0.6, Vertice = 5 };
            carros[totalCarros++] = new Carro { Placa = "TX-003", Color = "Negro", Tipo = TipoCar.Taxi, SolesXMin = 1.0, Vertice = 8 };
            carros[totalCarros++] = new Carro { Placa = "TX-004", Color = "Gris", Tipo = TipoCar.Taxi, SolesXMin = 0.5, Vertice = 10 };

            // 1 Particular
            carros[totalCarros++] = new Carro { Placa = "PR-999", Color = "Rojo", Tipo = TipoCar.Particular, SolesXMin = 0, Vertice = -1 };
        }
    }
}