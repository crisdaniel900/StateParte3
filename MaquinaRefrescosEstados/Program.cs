using System;
using System.Diagnostics; 
namespace MaquinaRefrescosEstado
{
    class Program
    {
        static void Main(string[] args)
        {
            MaquinaRefrescos maquina = new MaquinaRefrescos(5);

            while (true)
            {
                Console.WriteLine("\n1) Insertar moneda");
                Console.WriteLine("2) Seleccionar");
                Console.WriteLine("3) Dispensar");
                Console.WriteLine("4) Mostrar menú");
                Console.WriteLine("5) Activar Cliente VIP");
                Console.WriteLine("6) Salir");
                Console.Write("Opción: ");

                string op = Console.ReadLine();

                if (op == "6") break;

              
                Stopwatch sw = new Stopwatch();
                sw.Start();

                switch (op)
                {
                    case "1":
                        Console.Write("Ingrese moneda: ");
                        int moneda = int.Parse(Console.ReadLine());
                        maquina.InsertarMoneda(moneda);
                        break;

                    case "2":
                        maquina.SeleccionarRefresco();
                        break;

                    case "3":
                        maquina.Dispensar();
                        break;

                    case "4":
                        maquina.MostrarMenu();
                        break;

                    case "5":
                        maquina.ClienteVIP = !maquina.ClienteVIP;
                        Console.WriteLine(maquina.ClienteVIP
                            ? "Cliente VIP ACTIVADO."
                            : "Cliente VIP DESACTIVADO.");
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

                
                sw.Stop();

                Console.WriteLine($"\n Tiempo de ejecución: {sw.ElapsedMilliseconds} ms");
            }
        }
    }
}
