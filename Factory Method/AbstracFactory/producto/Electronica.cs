using AbstracMethod;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaTiendasFactoryMethod.Productos
{
    public class TiendaElectronica : ITienda
    {
        public void MostrarCategoria()
        {
            Console.WriteLine("Bienvenido a la tienda de Electrónica. Aquí vendemos celulares, laptops y televisores.");
        }
    }
}
