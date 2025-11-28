using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaquinaRefrescosEstados
{
    class EstadoSinStock : IEstado
    {
        private MaquinaRefrescos m;

        public EstadoSinStock(MaquinaRefrescos maquina) => m = maquina;

        public void InsertarMoneda(int moneda, bool esVIP = false) =>
            Console.WriteLine("No hay stock, no se acepta moneda.");

        public void SeleccionarRefresco() =>
            Console.WriteLine("No hay productos disponibles.");

        public void Dispensar() =>
            Console.WriteLine("No hay stock.");

        public void MostrarMenu() =>
            Console.WriteLine("Stock agotado.");
    }

}
