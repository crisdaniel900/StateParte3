using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaquinaRefrescosEstados
{
    class EstadoSeleccionHecha : IEstado
    {
        private MaquinaRefrescos m;

        public EstadoSeleccionHecha(MaquinaRefrescos maquina) => m = maquina;

        public void InsertarMoneda(int moneda, bool esVIP)
        {
            Console.WriteLine("Ya se seleccionó un producto.");
        }

        public void SeleccionarRefresco()
        {
            Console.WriteLine("El producto ya está seleccionado.");
        }

        public void Dispensar()
        {
            Console.WriteLine("Dispensando refresco...");
            m.Stock--;

            if (m.Stock == 0)
                m.EstadoActual = m.SinStock;
            else
                m.EstadoActual = m.SinMoneda;
        }

        public void MostrarMenu()
        {
            Console.WriteLine("Presione DISPENSAR para recibir su producto.");
        }
    }

}
