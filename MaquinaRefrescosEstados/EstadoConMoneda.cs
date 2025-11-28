using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaquinaRefrescosEstados
{
    class EstadoConMoneda : IEstado
    {
        private MaquinaRefrescos m;

        public EstadoConMoneda(MaquinaRefrescos maquina) => m = maquina;

        public void InsertarMoneda(int moneda, bool esVIP)
        {
            Console.WriteLine("Ya ingresó una moneda.");
        }

        public void SeleccionarRefresco()
        {
            Console.WriteLine("Producto seleccionado.");
            m.EstadoActual = m.SeleccionHecha;
        }

        public void Dispensar()
        {
            Console.WriteLine("Debe seleccionar un producto primero.");
        }

        public void MostrarMenu()
        {
            Console.WriteLine("Seleccione un refresco.");
            Console.WriteLine($"Stock: {m.Stock}");
        }
    }

}
