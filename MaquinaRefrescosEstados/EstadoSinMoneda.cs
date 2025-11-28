using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaquinaRefrescosEstados
{
    class EstadoSinMoneda : IEstado
    {
        private MaquinaRefrescos m;

        public EstadoSinMoneda(MaquinaRefrescos maquina) => m = maquina;

        public void InsertarMoneda(int moneda, bool esVIP = false)
        {
            if (!m.MonedasAceptadas.Contains(moneda))
            {
                Console.WriteLine("Moneda no aceptada.");
                return;
            }

            int precioReal = esVIP ? m.PrecioProducto / 2 : m.PrecioProducto;

            Console.WriteLine(esVIP
                ? $"Cliente VIP detectado. Precio reducido: {precioReal}"
                : $"Precio del producto: {precioReal}");

            if (moneda < precioReal)
            {
                Console.WriteLine("Moneda insuficiente.");
                return;
            }

            if (moneda > precioReal)
            {
                Console.WriteLine($"Cambio devuelto: {moneda - precioReal}");
            }

            m.MonedaInsertada = precioReal;

            if (esVIP)
            {
                Console.WriteLine("Oferta VIP: refresco extra garantizado.");
                m.EstadoActual = m.OfertasEspeciales;
                return;
            }

            if (m.Stock >= 3)
            {
                Console.WriteLine("Oferta: ¡Producto extra!");
                m.EstadoActual = m.OfertasEspeciales;
            }
            else
            {
                m.EstadoActual = m.ConMoneda;
            }
        }


        public void MostrarMenu()
        {
            Console.WriteLine("\n--- MENÚ DE REFRESCOS ---");
            Console.WriteLine($"Stock disponible: {m.Stock}");
            Console.WriteLine($"Precio: {m.PrecioProducto}");

            if (m.Stock >= 3)
                Console.WriteLine("Oferta disponible: lleva 1 y recibe otro GRATIS");
            else
                Console.WriteLine("Sin oferta (stock insuficiente).");
        }

        public void SeleccionarRefresco() => Console.WriteLine("Inserte moneda primero.");
        public void Dispensar() => Console.WriteLine("Inserte moneda para dispensar.");
    }

}
