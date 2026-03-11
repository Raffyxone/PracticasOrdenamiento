using System;
using PracticasOrdenamiento.Algoritmos;
using PracticasOrdenamiento.Consola;
using PracticasOrdenamiento.Modelos;

namespace PracticasOrdenamiento.Menus
{
    public class MenuBiblioteca
    {
        private readonly UtilidadesConsola _consola;
        private readonly BubbleSortLibros _algoritmo;

        public MenuBiblioteca(UtilidadesConsola consola)
        {
            _consola = consola;
            _algoritmo = new BubbleSortLibros(consola);
        }

        public void Ejecutar()
        {
            _consola.MostrarTitulo("*** BIBLIOTECA - BUBBLE SORT: ORDENAR LIBROS POR TÍTULO ***", ConsoleColor.Green);

            //Hice el catálogo de libros con datos de prueba para demostrar el algoritmo
            Libro[] libros =
            {
                new Libro(1, "El Principito",                    "Antoine de Saint-Exupéry"),
                new Libro(2, "Don Quijote",                      "Miguel de Cervantes"),
                new Libro(3, "Cien Años de Soledad",             "Gabriel García Márquez"),
                new Libro(4, "La Odisea",                        "Homero"),
                new Libro(5, "Alicia en el País de las Maravillas", "Lewis Carroll"),
                new Libro(6, "Matar a un Ruiseñor",              "Harper Lee"),
                new Libro(7, "Brave New World",                  "Aldous Huxley")
            };

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Lista inicial de libros:");
            Console.ResetColor();
            MostrarLibros(libros);

            Console.WriteLine("");
            _consola.MostrarDestacado("Iniciando Bubble Sort...", ConsoleColor.Magenta);

            ResultadoOrdenamiento resultado = _algoritmo.Ordenar(libros);

            _consola.MostrarResultado("Ordenamiento completado.");
            Console.WriteLine($"  Comparaciones realizadas : {resultado.Comparaciones}");
            Console.WriteLine($"  Intercambios realizados  : {resultado.Intercambios}");
            Console.WriteLine("");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Lista final ordenada alfabéticamente:");
            Console.ResetColor();
            MostrarLibros(libros);

            _consola.Pausar();
        }

        private void MostrarLibros(Libro[] libros)
        {
            foreach (Libro libro in libros)
            {
                Console.WriteLine($"  [{libro.Id}] {libro.Titulo} - {libro.Autor}");
            }
        }
    }
}