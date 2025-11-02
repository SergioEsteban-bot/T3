using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MiBiblioteca;
using static MiBiblioteca.Sensores;

namespace Avance_Final_5._0
{
    internal class Program
    {
        static void Main()
        {
            int opcion = 0;
            double sensor1 = 0, sensor2 = 0, sensor3 = 0, sensor4 = 0;
            double humo1 = 0, humo2 = 0, humo3 = 0, humo4 = 0;

            while (opcion != 4)
            {
                Console.Clear();
                UtilidadesSistema.MostrarMenu();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Elige una opción: ");
                Console.ResetColor();
                opcion=int.Parse(Console.ReadLine());   
                

                if (opcion == 1)
                    Monitorear(ref sensor1, ref sensor2, ref sensor3, ref sensor4, ref humo1, ref humo2, ref humo3, ref humo4);
                else if (opcion == 2)
                    UtilidadesSistema.Reiniciar(ref sensor1, ref sensor2, ref sensor3, ref sensor4, ref humo1, ref humo2, ref humo3, ref humo4);
                else if (opcion == 3)
                    Configuracion();
                else if (opcion == 4)
                {
                    Console.Clear();
                    Console.WriteLine("Saliendo del sistema...");
                    Console.WriteLine("Presiona ENTER para terminar.");
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("Opción no válida. Presiona ENTER para intentar de nuevo.");
                    Console.ReadLine();
                }
            }
        }

        static void Monitorear(ref double s1, ref double s2, ref double s3, ref double s4,
                               ref double h1, ref double h2, ref double h3, ref double h4)
        {
            Random azar = new Random();

            do
            {
                Console.Clear();
                Console.WriteLine("=== ESTADO DE LOS SENSORES ===\n");

                s1 = Sensores.GenerarTemperatura(azar);
                s2 = Sensores.GenerarTemperatura(azar);
                s3 = Sensores.GenerarTemperatura(azar);
                s4 = Sensores.GenerarTemperatura(azar);

                h1 = Sensores.GenerarHumo(azar);
                h2 = Sensores.GenerarHumo(azar);
                h3 = Sensores.GenerarHumo(azar);
                h4 = Sensores.GenerarHumo(azar);

                MostrarSensor(1, s1, h1);
                MostrarSensor(2, s2, h2);
                MostrarSensor(3, s3, h3);
                MostrarSensor(4, s4, h4);

                if (Sensores.TodosNormales(s1, s2, s3, s4))
                {
                    Console.WriteLine("\nNingún sensor activado. Actualizando...");
                }

                Thread.Sleep(3000);

            } while (Sensores.TodosNormales(s1, s2, s3, s4));

            if (!Sensores.TodosNormales(s1, s2, s3, s4))
            {
                Console.WriteLine("\nAtención: Se detectó un sensor activado.");
                Console.Beep(1000, 300);
                Console.Beep(1200, 300);
            }

            Console.WriteLine("\nPresiona ENTER para ver la estructura del piso...");
            Console.ReadLine();

            MostrarPlano(s1, s2, s3, s4, h1, h2, h3, h4);

            if (!Sensores.TodosNormales(s1, s2, s3, s4))
                Sensores.LlamarBomberos();
        }

        static void MostrarSensor(int numero, double temperatura, double humo)
        {
            Console.WriteLine($"Sensor {numero}: ");

            Console.Write("  Temperatura: ");
            Sensores.MostrarColor(temperatura, Sensores.maxTemperatura);
            Console.WriteLine();

            Console.Write("  Humo: ");
            Sensores.MostrarColor(humo, Sensores.maxHumo);
            Console.WriteLine("\n");
        }

        static void MostrarPlano(double s1, double s2, double s3, double s4,
                                 double h1, double h2, double h3, double h4)
        {
            Console.Clear();
            Console.WriteLine("=========== PLANO DE EDIFICIO (3 PISOS) ===========\n");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("PISO 3 - MÁQUINAS 2");
            Console.ResetColor();
            Console.WriteLine("+-----------------------------------------------------------------------------------------------------------------------+");
            Console.WriteLine("|                                               MÁQUINAS 2 (S1)                                                         |");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("|                                                                                                                       |");
            Console.Write("                                   Temp: ");
            Sensores.MostrarColor(s1, Sensores.maxTemperatura);
            Console.Write("                                Humo: ");
            Sensores.MostrarColor(h1, Sensores.maxHumo);
            Console.WriteLine("                  ");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("+-----------------------------------------------------------------------------------------------------------------------+\n");



            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("PISO 2 - MÁQUINAS 1");
            Console.ResetColor();
            Console.WriteLine("+-----------------------------------------------------------------------------------------------------------------------+");
            Console.WriteLine("|                                                MÁQUINAS 1 (S2)                                                        |");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("|                                                                                                                       |");
            Console.Write("                                    Temp: ");
            Sensores.MostrarColor(s2, Sensores.maxTemperatura);
            Console.Write("                                Humo: ");
            Sensores.MostrarColor(h2, Sensores.maxHumo );
            Console.WriteLine("                 ");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("+-----------------------------------------------------------------------------------------------------------------------+\n");



            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("PISO 1 - OFICINA Y ALMACÉN");
            Console.ResetColor();
            Console.WriteLine("+-----------------------------------------------------------+-----------------------------------------------------------+");
            Console.WriteLine("|                         OFICINA (S3)                      |                         ALMACÉN (S4)                      |");
            Console.WriteLine("|                                                           |                                                           |");
            Console.WriteLine("|                                                           |                                                           |");
            Console.Write(" Temp: ");
            Sensores.MostrarColor(s3, Sensores.maxTemperatura);
            Console.Write("   Humo: ");
            Sensores.MostrarColor(h3, Sensores.maxHumo);
            Console.Write("                         Temp: ");
            Sensores.MostrarColor(s4, Sensores.maxTemperatura);
            Console.Write("    Humo: ");
            Sensores.MostrarColor(h4, Sensores.maxHumo);
            Console.WriteLine("                ");
            Console.WriteLine("|                                                                                                                       |");
            Console.WriteLine("|                                                           |                                                           |");
            Console.WriteLine("|                                                           |                                                           |");
            Console.WriteLine("|                                                           |                                                           |");
            Console.WriteLine("+--------------------------      ---------------------------+-----------------------------------------------------------+\n");


            if (!(s1 < Sensores.maxTemperatura && s2 < Sensores.maxTemperatura && s3 < Sensores.maxTemperatura && s4 < Sensores.maxTemperatura))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" ALERTA: Se detectó un sensor o sensores activado/s ");
                Console.ResetColor();

                for (int i = 0; i < 3; i++)
                {
                    Console.Beep(1000, 300);
                    Console.Beep(1200, 300);
                    Console.Beep(800, 300);
                }
            }

            Console.WriteLine("\nPresiona ENTER para continuar...");
            Console.ReadLine();
        }

        static void Configuracion()
        {
            Console.Clear();
            Console.WriteLine("=== CONFIGURACIÓN ===\n");
            Console.WriteLine($"Valor máximo actual de TEMPERATURA: {Sensores.maxTemperatura}");
            Console.WriteLine($"Valor máximo actual de HUMO: {Sensores.maxHumo}\n");

            Console.Write("Ingrese nuevo valor máximo de temperatura (ENTER para dejar igual): ");
            string nuevoTemp = Console.ReadLine();

            if (nuevoTemp != "")
                Sensores.maxTemperatura = double.Parse(nuevoTemp);

            Console.Write("Ingrese nuevo valor máximo de humo (ENTER para dejar igual): ");
            string nuevoHumo = Console.ReadLine();

            if (nuevoHumo != "")
                Sensores.maxHumo = double.Parse(nuevoHumo);

            Console.WriteLine("\nConfiguración actualizada.");
            Console.WriteLine("Presiona ENTER para volver al menú...");
            Console.ReadLine();
        }
    }
}
