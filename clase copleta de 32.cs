using System;
using System.Collections.Generic;
using System.Linq;

namespace ProyectoLogicaPro
{
    class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("--- BIENVENIDO A TU SUPER APP DE LOGICA ---");
                Console.WriteLine("Selecciona una opción del 1 al 32 (0 para salir):");

                // Menú resumido por espacio
                for (int i = 1; i <= 32; i++)
                {
                    Console.Write($"{i}. Opción {i}\t");
                    if (i % 4 == 0) Console.WriteLine();
                }

                Console.Write("\nTu elección: ");
                if (!int.TryParse(Console.ReadLine(), out opcion)) continue;

                switch (opcion)
                {
                    case 1: CalcularHorasExtras(); break;
                    case 2: CalcularImpuestoSueldo(); break;
                    case 3: CalcularTiempoTranscurrido(); break;
                    case 4: AlgoritmosGenerales(); break;
                    case 5: ModificarSumaResta(); break;
                    case 6: AjustarTarifa(); break;
                    case 7: PromedioEstudiante(); break;
                    case 8: SumarDigitos(); break;
                    case 9: MultiplicarNumeros(); break;
                    case 10: Analizar50Numeros(); break;
                    case 11: CalcularFactorial(); break;
                    case 12: CalcularMedia(); break;
                    case 13: VarianzaYSumaProducto(); break;
                    case 14: PrimeraVocalLeida(); break;
                    case 15: DeterminarFracciones(); break;
                    case 16: EcuacionesImaginarias(); break;
                    case 17: OperacionesBasicasDoble(); break;
                    case 18: RaizCuadrada(); break;
                    case 19: AnguloTriangulo(); break;
                    case 20: CalcularHipotenusa(); break;
                    case 21: CalcularLongitud(); break;
                    case 22: CalcularPagosDivididoCuatro(); break;
                    case 23: SumaEnteros(); break;
                    case 24: SistemaDeClavesInvitado(); break;
                    // De la 25 a la 32 son calculadoras
                    case 25:
                    case 26:
                    case 27:
                    case 28:
                    case 29:
                    case 30:
                    case 31:
                    case 32:
                        CalculadoraGenerica(opcion);
                        break;
                    case 0: Console.WriteLine("¡Hasta pronto!"); break;
                    default: Console.WriteLine("Opción no válida."); break;
                }
                if (opcion != 0) { Console.WriteLine("\nPresiona cualquier tecla para volver al menú..."); Console.ReadKey(); }
            } while (opcion != 0);
        }

        // --- MÉTODOS DE PROCESOS ---

        static void CalcularHorasExtras()
        {
            Console.Write("Horas trabajadas: ");
            double h = double.Parse(Console.ReadLine());
            if (h > 8) Console.WriteLine($"Pago extra (15%): {(h - 8) * 0.15}");
            else Console.WriteLine("Sin horas extras.");
        }

        static void CalcularImpuestoSueldo()
        {
            Console.Write("Sueldo: ");
            double s = double.Parse(Console.ReadLine());
            double imp = (s > 100) ? s * 0.10 : s * 0.02;
            Console.WriteLine($"Impuesto: {imp}");
        }

        static void PromedioEstudiante()
        {
            double suma = 0;
            for (int i = 1; i <= 4; i++)
            {
                Console.Write($"Nota {i}: ");
                suma += double.Parse(Console.ReadLine());
            }
            Console.WriteLine($"Nota final: {suma / 4}");
        }

        static void Analizar50Numeros()
        {
            int pos = 0, neg = 0, par = 0, imp = 0;
            for (int i = 0; i < 50; i++)
            {
                Console.Write($"Num {i + 1}: ");
                int n = int.Parse(Console.ReadLine());
                if (n > 0) pos++; else if (n < 0) neg++;
                if (n % 2 == 0) par++; else imp++;