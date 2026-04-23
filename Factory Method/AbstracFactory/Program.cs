using System;
using System.Collections.Generic;
using System.Text;
using AbstracMethod;
using AbstracMethod.Factory;

class Program
{
    static void Main(string[] args)
    {
        TiendaFactory tienda;

        // Cliente llega buscando productos electrónicos
        tienda = new ElectronicaFactory();
        tienda.ProcesoVenta();
        Console.WriteLine("Se define el tipo como " + tienda.GetType());

        Console.WriteLine();

        // Otro cliente quiere comprar ropa
        tienda = new RopaFactory();
        tienda.ProcesoVenta();
        Console.WriteLine("Se define el tipo como " + tienda.GetType());

        Console.WriteLine();

        // Finalmente, un cliente busca comida fresca
        tienda = new ComidaFactory();
        tienda.ProcesoVenta();
        Console.WriteLine("Se define el tipo como " + tienda.GetType());

        Console.WriteLine("\nPresione cualquier tecla para salir...");
        Console.ReadKey();
    }
}