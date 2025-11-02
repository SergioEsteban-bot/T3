using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MiBiblioteca
{
    public class Sensores
    {
        
        public static double maxTemperatura = 57;
        public static double maxHumo = 12.5;

        
        public static double GenerarTemperatura(Random azar)
        {
            return azar.Next(1, 71);
        }

        
        public static double GenerarHumo(Random azar)
        {
            double humo = 1.6 + azar.NextDouble() * (15.0 - 1.6);
            return Math.Round(humo, 1);
        }

        
        public static bool TodosNormales(double s1, double s2, double s3, double s4)
        {
            return s1 < maxTemperatura && s2 < maxTemperatura && s3 < maxTemperatura && s4 < maxTemperatura;
        }


        public static void MostrarColor(double valor, double maxValor)
        {
            
            if (maxValor == maxTemperatura)
            {
                if (valor >= 57)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write($"[{valor}]  ACTIVADO");
                }
                else if (valor >= 30)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write($"[{valor}]  Riesgoso");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write($"[{valor}]  Normal");
                }
            }
            
            else if (maxValor == maxHumo)
            {
                if (valor >= 12.5)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write($"[{valor}]  ACTIVADO");
                }
                else if (valor >= 7.5)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write($"[{valor}]  Riesgoso");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write($"[{valor}]  Normal");
                }
            }

            Console.ResetColor();
        }

        public static void LlamarBomberos()
        {
            Console.Clear();
            Console.WriteLine("Llamando a los bomberos...");
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine("Llamando...");
                Console.Beep(600, 200);
                Thread.Sleep(300);
            }
            Console.WriteLine("Los bomberos fueron notificados.");
            Console.WriteLine("Presiona ENTER para volver al menú...");
            Console.ReadLine();
        }

        
        public static class UtilidadesSistema
        {
            public static void MostrarMenu()
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("======================");
                Console.WriteLine(" SISTEMA DE MONITOREO ");
                Console.WriteLine("======================\n");
                Console.WriteLine("1. Monitorear");
                Console.WriteLine("2. Reiniciar");
                Console.WriteLine("3. Configuración");
                Console.WriteLine("4. Salir\n");
                Console.ResetColor();
            }

            public static void Reiniciar(
                ref double s1, ref double s2, ref double s3, ref double s4,
                ref double h1, ref double h2, ref double h3, ref double h4)
            {
                s1 = s2 = s3 = s4 = 0;
                h1 = h2 = h3 = h4 = 0;
                Console.Clear();
                Console.WriteLine("Sistema reiniciado correctamente.");
                Console.WriteLine("Presiona ENTER para volver al menú...");
                Console.ReadLine();
            }
        }
    }
}
