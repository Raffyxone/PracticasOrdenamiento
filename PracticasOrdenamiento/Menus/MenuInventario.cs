using System;
using PracticasOrdenamiento.Algoritmos;
using PracticasOrdenamiento.Consola;
using PracticasOrdenamiento.Modelos;

namespace PracticasOrdenamiento.Menus
{
    public class MenuInventario
    {
        private readonly UtilidadesConsola _consola;
        private readonly SelectionSortProductos _algoritmo;

        public MenuInventario(UtilidadesConsola consola)
        {
            _consola = consola;
            _algoritmo = new SelectionSortProductos(consola);
        }

        public void Ejecutar()
        {
            _consola.MostrarTitulo("*** INVENTARIO - SELECTION SORT: ORDENAR POR PRECIO ***", ConsoleColor.Green);

            //Aquí hice la lista de productos con precios en pesos dominicanos según los datos de la práctica
            Producto[] productos =
            {
                new Producto("Arroz (lb)",   250),
                new Producto("Aceite (lt)",  120),
                new Producto("Sal (lb)",      75),
                new Producto("Leche (lt)",   300),
                new Producto("Azúcar (lb)", 100),
                new Producto("Café (oz)",    180),
                new Producto("Harina (lb)",   90),
                new Producto("Mantequilla",  220)
            };

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Lista inicial de productos:");
            Console.ResetColor();
            MostrarProductos(productos);

            Console.WriteLine("");
            _consola.MostrarDestacado("Iniciando Selection Sort...", ConsoleColor.Magenta);

            ResultadoOrdenamiento resultado = _algoritmo.Ordenar(productos);

            _consola.MostrarResultado("Ordenamiento completado.");
            Console.WriteLine($"  Comparaciones realizadas : {resultado.Comparaciones}");
            Console.WriteLine($"  Intercambios realizados  : {resultado.Intercambios}");
            Console.WriteLine("");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Lista final ordenada por precio (ascendente):");
            Console.ResetColor();
            MostrarProductos(productos);

            _consola.Pausar();
        }

        private void MostrarProductos(Producto[] productos)
        {
            foreach (Producto p in productos)
            {
                Console.WriteLine($"  {p.Nombre}: RD${p.Precio}");
            }
        }
    }
}