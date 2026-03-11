using System;
using PracticasOrdenamiento.Consola;
using PracticasOrdenamiento.Menus;

namespace PracticasOrdenamiento
{
    class Program
    {
        static void Main()
        {
            UtilidadesConsola consola = new UtilidadesConsola();

            //Cada menú encapsula sus propios datos y su algoritmo correspondiente
            MenuBiblioteca menuBiblioteca = new MenuBiblioteca(consola);
            MenuInventario menuInventario = new MenuInventario(consola);
            MenuCarrera menuCarrera = new MenuCarrera(consola);

            bool continuar = true;
            while (continuar)
            {
                consola.MostrarTitulo("*** MENÚ PRINCIPAL: PRÁCTICAS DE ORDENAMIENTO ***", ConsoleColor.Cyan);
                consola.MostrarOpcionMenu("1. Biblioteca   - Bubble Sort    (Ordenar libros por título)", ConsoleColor.Yellow);
                consola.MostrarOpcionMenu("2. Inventario   - Selection Sort (Ordenar productos por precio)", ConsoleColor.Yellow);
                consola.MostrarOpcionMenu("3. Carrera      - Insertion Sort (Ordenar tiempos de llegada)", ConsoleColor.Yellow);
                consola.MostrarOpcionMenu("4. Salir", ConsoleColor.Yellow);
                Console.WriteLine("");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine()!;

                if (opcion == "1") menuBiblioteca.Ejecutar();
                else if (opcion == "2") menuInventario.Ejecutar();
                else if (opcion == "3") menuCarrera.Ejecutar();
                else if (opcion == "4") continuar = false;
                else
                {
                    consola.MostrarError("Error. Opción no válida. Seleccione entre los números 1 y 4.");
                    consola.Pausar();
                }
            }
        }
    }
}