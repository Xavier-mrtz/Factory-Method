using System;
using System.Collections.Generic;
using System.Text;
using AbstracMethod.producto;    

namespace AbstracMethod.Factory
{
    public abstract class TiendaFactory
    {
        public abstract ITienda CrearTienda();

        public void ProcesoVenta()
        {
            ITienda tienda = CrearTienda();
            tienda.MostrarCategoria();
        }
    }
}
