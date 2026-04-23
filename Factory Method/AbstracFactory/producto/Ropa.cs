using System;
using System.Collections.Generic;
using System.Text;

namespace AbstracMethod.producto
{
    public class TiendaRopa : ITienda
    {
        public void MostrarCategoria()
        {
            Console.WriteLine("Bienvenido a la tienda de Ropa. Aquí encontrarás camisas, pantalones y zapatos.");
        }
    }
}

