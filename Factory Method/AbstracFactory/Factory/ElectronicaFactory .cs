using AbstracMethod.producto;
using SistemaTiendasFactoryMethod.Productos;
using System;

namespace AbstracMethod.Factory
{
    public class ElectronicaFactory : TiendaFactory
    {
        public override ITienda CrearTienda()
        {
            return new TiendaElectronica();
        }
    }
}

