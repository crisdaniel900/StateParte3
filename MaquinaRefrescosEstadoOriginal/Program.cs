using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace MaquinaRefrescosEstado
{
    interface IEstado
    {
        void InsertarMoneda(int moneda);
        void SeleccionarRefresco();
        void Dispensar();
        void MostrarMenu();
    }

    class MaquinaRefrescos
    {
        public IEstado SinMoneda { get; set; }
        public IEstado ConMoneda { get; set; }
        public IEstado SeleccionHecha { get; set; }
        public IEstado SinStock { get; set; }
        public IEstado OfertasEspeciales { get; set; }

        public IEstado EstadoActual { get; set; }

        public int Stock { get; set; }
        public int PrecioProducto { get; set; } = 10;
        public int MonedaInsertada { get; set; }

        public MaquinaRefrescos(int stockInicial)
        {
            SinMoneda = new EstadoSinMoneda(this);
            ConMoneda = new EstadoConMoneda(this);
            SeleccionHecha = new EstadoSeleccionHecha(this);
            SinStock = new EstadoSinStock(this);
            OfertasEspeciales = new EstadoOfertasEspeciales(this);

            Stock = stockInicial;

            EstadoActual = Stock > 0 ? SinMoneda : SinStock;
        }

        public void InsertarMoneda(int moneda) => EstadoActual.InsertarMoneda(moneda);
        public void SeleccionarRefresco() => EstadoActual.SeleccionarRefresco();
        public void Dispensar() => EstadoActual.Dispensar();
        public void MostrarMenu() => EstadoActual.MostrarMenu();
    }

 
    class EstadoSinMoneda : IEstado
    {
        private MaquinaRefrescos m;

        public EstadoSinMoneda(MaquinaRefrescos maquina) => m = maquina;

        public void InsertarMoneda(int moneda)
        {
            Console.WriteLine($"Moneda ingresada: {moneda}");

            if (moneda < m.PrecioProducto)
            {
                Console.WriteLine($"La moneda es insuficiente. Precio: {m.PrecioProducto}");
                return;
            }

            if (moneda > m.PrecioProducto)
            {
                int cambio = moneda - m.PrecioProducto;
                Console.WriteLine($"Cambio devuelto: {cambio}");
            }

            m.MonedaInsertada = m.PrecioProducto;

         
            if (m.Stock >= 3)
            {
                Console.WriteLine(" Oferta disponible: ¡Producto extra gratis!");
                m.EstadoActual = m.OfertasEspeciales;
            }
            else
            {
                m.EstadoActual = m.ConMoneda;
            }
        }

        public void MostrarMenu()
        {
            Console.WriteLine("\nRefrescos disponibles:");
            Console.WriteLine($"Stock total: {m.Stock}");
            Console.WriteLine($"Precio: {m.PrecioProducto} pesos");
        }

        public void SeleccionarRefresco() => Console.WriteLine("Inserte moneda primero.");
        public void Dispensar() => Console.WriteLine("Inserte moneda para dispensar.");
    }

  
    class EstadoConMoneda : IEstado
    {
        private MaquinaRefrescos m;

        public EstadoConMoneda(MaquinaRefrescos maquina) => m = maquina;

        public void InsertarMoneda(int moneda)
        {
            Console.WriteLine("Ya ingresó una moneda.");
        }

        public void SeleccionarRefresco()
        {
            Console.WriteLine("Producto seleccionado.");
            
        }

        public void Dispensar()
        {
            Console.WriteLine("Seleccione un producto antes de dispensar.");
        }

        public void MostrarMenu() => Console.WriteLine("Seleccione un refresco disponible.");
    }

   
    class EstadoSeleccionHecha : IEstado
    {
        private MaquinaRefrescos m;

        public EstadoSeleccionHecha(MaquinaRefrescos maquina) => m = maquina;

        public void InsertarMoneda(int moneda)
        {
            Console.WriteLine("Ya seleccionó un producto.");
        }

        public void SeleccionarRefresco()
        {
            Console.WriteLine("Ya seleccionó un producto.");
        }

        public void Dispensar()
        {
            if (m.Stock > 0)
            {
                Console.WriteLine("Dispensando refresco...");
                m.Stock--;

                if (m.Stock == 0)
                {
                    Console.WriteLine("Se agotó el stock.");
                    m.EstadoActual = m.SinStock;
                    return;
                }

                m.EstadoActual = m.SinMoneda;
            }
        }

        public void MostrarMenu() => Console.WriteLine("Dispense el producto.");
    }


    class EstadoOfertasEspeciales : IEstado
    {
        private MaquinaRefrescos m;
        public EstadoOfertasEspeciales(MaquinaRefrescos maquina) => m = maquina;

        public void InsertarMoneda(int moneda)
        {
            Console.WriteLine("Ya ingresó su moneda. Oferta activada.");
        }

        public void SeleccionarRefresco()
        {
            Console.WriteLine("Producto seleccionado. ¡Recibirá 1 extra gratis!");
            
        }

        public void Dispensar()
        {
            if (m.Stock >= 2)
            {
                Console.WriteLine("Dispensando refresco + uno extra por la oferta.");
                m.Stock -= 2;
            }
            else if (m.Stock == 1)
            {
                Console.WriteLine("Solo queda un refresco en stock, no se puede dar extra.");
                Console.WriteLine("Dispensando único refresco disponible...");
                m.Stock -= 1;
            }

            if (m.Stock <= 0)
            {
                Console.WriteLine("Stock agotado tras la venta.");
                m.EstadoActual = m.SinStock;
            }
            else
            {
                m.EstadoActual = m.SinMoneda;
            }
        }

        public void MostrarMenu()
        {
            if (m.Stock >= 2)
            {
                Console.WriteLine("Oferta: lleva 1 y recibe otro GRATIS");
            }
            else
            {
                Console.WriteLine("Oferta no disponible (stock insuficiente).");
            }

            Console.WriteLine($"Stock disponible: {m.Stock}");
        }
    }




    class EstadoSinStock : IEstado
    {
        private MaquinaRefrescos m;

        public EstadoSinStock(MaquinaRefrescos maquina) => m = maquina;

        public void InsertarMoneda(int moneda) =>
            Console.WriteLine("No hay stock, no se acepta moneda.");

        public void SeleccionarRefresco() =>
            Console.WriteLine("No hay productos disponibles.");

        public void Dispensar() =>
            Console.WriteLine("No hay stock.");

        public void MostrarMenu() =>
            Console.WriteLine("Stock agotado.");
    }

  
    class Program
    {
        static void Main(string[] args)
        {
            MaquinaRefrescos maquina = new MaquinaRefrescos(5);

            while (true)
            {
                Console.WriteLine("\n1) Insertar moneda\n2) Seleccionar\n3) Dispensar\n4) Mostrar menú\n5) Salir");
                Console.Write("Opción: ");
                string op = Console.ReadLine();

                if (op == "5") break;

                // ⏱ Crear el cronómetro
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

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

                sw.Stop();

                // Mostrar el tiempo medido
                Console.WriteLine($" Tiempo de ejecución: {sw.ElapsedMilliseconds} ms");
            }
        }
    }
}
