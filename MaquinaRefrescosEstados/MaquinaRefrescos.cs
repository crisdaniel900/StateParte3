using MaquinaRefrescosEstados;
using System.Collections.Generic;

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
        public bool ClienteVIP { get; set; } = false;

        public List<int> MonedasAceptadas = new List<int> { 5, 10, 20 };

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

        public void InsertarMoneda(int moneda) => EstadoActual.InsertarMoneda(moneda, ClienteVIP);
        public void SeleccionarRefresco() => EstadoActual.SeleccionarRefresco();
        public void Dispensar() => EstadoActual.Dispensar();
        public void MostrarMenu() => EstadoActual.MostrarMenu();
    
}