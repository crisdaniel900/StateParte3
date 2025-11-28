using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaquinaRefrescosEstados
{
    interface IEstado
    {
        void InsertarMoneda(int moneda, bool esVIP = false);
        void SeleccionarRefresco();
        void Dispensar();
        void MostrarMenu();
    }

}
