using System;
using System.Collections.Generic;
using System.Text;

namespace AbstracMethod.producto
{
    public class TiendaComida : ITienda
    {
        public void MostrarCategoria()
        {
            Console.WriteLine("Bienvenido a la tienda de Comida. Tenemos frutas, verduras y productos frescos.");
        }
    }
}
