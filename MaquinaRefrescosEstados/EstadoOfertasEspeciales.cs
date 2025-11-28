using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaquinaRefrescosEstados
{
    class EstadoOfertasEspeciales : IEstado
    {
        private MaquinaRefrescos m;
        public EstadoOfertasEspeciales(MaquinaRefrescos maquina) => m = maquina;

        public void InsertarMoneda(int moneda, bool esVIP)
        {
            Console.WriteLine("Ya ingresó la moneda. Oferta activa.");
        }

        public void SeleccionarRefresco()
        {
            Console.WriteLine("Producto seleccionado + oferta extra.");
            m.EstadoActual = m.SeleccionHecha;
        }

        public void Dispensar()
        {
            int productosAEntregar = m.ClienteVIP ? 2 : (m.Stock >= 2 ? 2 : 1);

            Console.WriteLine($"Dispensando {productosAEntregar} refrescos...");

            m.Stock -= productosAEntregar;

            if (m.Stock <= 0)
            {
                Console.WriteLine("Stock agotado.");
                m.EstadoActual = m.SinStock;
            }
            else
            {
                m.EstadoActual = m.SinMoneda;
                m.MonedaInsertada = 0;
            }
        }

        public void MostrarMenu()
        {
            Console.WriteLine("Oferta Activa: 2x1 en refrescos.");
            Console.WriteLine($"Stock disponible: {m.Stock}");
        }
    }

}
