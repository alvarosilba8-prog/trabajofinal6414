using System;

namespace ReservaCafeteria
{
    internal class Program
    {
        // MATRICES 2D (turno x 20 reservas)
        static string[,] nombres = new string[2, 20];
        static string[,] combos = new string[2, 20];
        static double[,] precios = new double[2, 20];

        // MENÚ DE COMBOS
        static string[] menuCombos = { "Combo 1: Café + Pan", "Combo 2: Jugo + Sándwich", "Combo 3: Té + Galletas" };
        static double[] preciosMenu = { 5.00, 7.50, 4.00 };

        static void Main(string[] args)
        {
            int opcion;

            do
            {
                Console.WriteLine("\n--- SISTEMA DE RESERVAS CAFETERÍA ---");
                Console.WriteLine("1. Mostrar menú de combos");
                Console.WriteLine("2. Registrar reserva (validar cupo por turno)");
                Console.WriteLine("3. Cancelar reserva");
                Console.WriteLine("4. Listar reservas por turno");
                Console.WriteLine("5. Calcular ingresos por turno y totales");
                Console.WriteLine("6. Buscar reserva por nombre del estudiante");
                Console.WriteLine("7. Salir");

                Console.Write("Seleccione opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1: MostrarMenu(); break;
                    case 2: Registrar(); break;
                    case 3: Cancelar(); break;
                    case 4: Listar(); break;
                    case 5: ReporteIngresos(); break;
                    case 6: Buscar(); break;
                }

            } while (opcion != 7);
        }

        // Mostrar combos
        static void MostrarMenu()
        {
            Console.WriteLine("\n--- MENÚ DE COMBOS ---");
            for (int i = 0; i < menuCombos.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {menuCombos[i]} - S/{preciosMenu[i]}");
            }
        }

        // Registrar reserva
        static void Registrar()
        {
            MostrarMenu();
            Console.Write("\nTurno (0 = mañana, 1 = tarde): ");
            int turno = int.Parse(Console.ReadLine());

            int pos = BuscarCupo(turno);
            if (pos == -1)
            {
                Console.WriteLine("No hay cupos disponibles en este turno.");
                return;
            }

            Console.Write("Nombre del estudiante: ");
            string nom = Console.ReadLine();

            Console.Write("Seleccione combo (1-3): ");
            int c = int.Parse(Console.ReadLine()) - 1;

            nombres[turno, pos] = nom;
            combos[turno, pos] = menuCombos[c];
            precios[turno, pos] = preciosMenu[c];

            Console.WriteLine("Reserva registrada con éxito.");
        }

        // Buscar un cupo libre
        static int BuscarCupo(int turno)
        {
            for (int i = 0; i < 20; i++)
            {
                if (string.IsNullOrEmpty(nombres[turno, i]))
                    return i;
            }
            return -1;
        }

        // Cancelar reserva
        static void Cancelar()
        {
            Console.Write("Turno (0 = mañana, 1 = tarde): ");
            int turno = int.Parse(Console.ReadLine());

            Console.Write("Nombre a cancelar: ");
            string nom = Console.ReadLine();

            for (int i = 0; i < 20; i++)
            {
                if (nombres[turno, i] == nom)
                {
                    // Vaciar los datos
                    nombres[turno, i] = null;
                    combos[turno, i] = null;
                    precios[turno, i] = 0;

                    Console.WriteLine("Reserva cancelada.");
                    return;
                }
            }

            Console.WriteLine("No se encontró la reserva.");
        }

        // Listar por turno
        static void Listar()
        {
            Console.Write("Turno (0 = mañana, 1 = tarde): ");
            int turno = int.Parse(Console.ReadLine());

            Console.WriteLine("\n--- LISTA DE RESERVAS ---");

            for (int i = 0; i < 20; i++)
            {
                if (!string.IsNullOrEmpty(nombres[turno, i]))
                {
                    Console.WriteLine($"{i + 1}. {nombres[turno, i]} - {combos[turno, i]} - S/{precios[turno, i]}");
                }
            }
        }

        // Reporte de ingresos
        static void ReporteIngresos()
        {
            double mañana = 0;
            double tarde = 0;

            for (int i = 0; i < 20; i++)
            {
                mañana += precios[0, i];
                tarde += precios[1, i];
            }

            Console.WriteLine($"\nIngresos mañana: S/{mañana}");
            Console.WriteLine($"Ingresos tarde: S/{tarde}");
            Console.WriteLine($"Total: S/{mañana + tarde}");
        }

        // Buscar reserva por nombre
        static void Buscar()
        {
            Console.Write("Nombre a buscar: ");
            string nom = Console.ReadLine();

            for (int t = 0; t < 2; t++)
            {
                for (int i = 0; i < 20; i++)
                {
                    if (nombres[t, i] == nom)
                    {
                        Console.WriteLine($"Encontrado en turno {(t == 0 ? "mañana" : "tarde")}: {combos[t, i]} - S/{precios[t, i]}");
                        return;
                    }
                }
            }

            Console.WriteLine("No se encontró la reserva.");
        }
    }
}
