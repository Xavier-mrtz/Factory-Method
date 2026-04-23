using AbstracMethod.producto;
using System;
using System.Collections.Generic;
using System.Text;

namespace AbstracMethod.Factory
{
    public class ComidaFactory : TiendaFactory
    {
        public override ITienda CrearTienda()
        {
            return new TiendaComida();
        }
    }
}
