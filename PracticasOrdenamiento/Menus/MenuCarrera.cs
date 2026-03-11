using System;
using PracticasOrdenamiento.Algoritmos;
using PracticasOrdenamiento.Consola;
using PracticasOrdenamiento.Modelos;

namespace PracticasOrdenamiento.Menus
{
    public class MenuCarrera
    {
        private readonly UtilidadesConsola _consola;
        private readonly InsertionSortCorredores _algoritmo;

        public MenuCarrera(UtilidadesConsola consola)
        {
            _consola = consola;
            _algoritmo = new InsertionSortCorredores(consola);
        }

        public void Ejecutar()
        {
            _consola.MostrarTitulo("*** CARRERA - INSERTION SORT: ORDENAR TIEMPOS DE LLEGADA ***", ConsoleColor.Green);

            //Asigné los tiempos en segundos tal como llegaron los corredores, según los datos de la práctica
            int[] tiempos = { 58, 54, 60, 52, 57, 56, 59 };

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Tiempos de llegada registrados: ");
            Console.ResetColor();
            MostrarTiempos(tiempos);

            Console.WriteLine("");
            _consola.MostrarDestacado("Iniciando Insertion Sort...", ConsoleColor.Magenta);

            ResultadoOrdenamiento resultado = _algoritmo.Ordenar(tiempos);

            _consola.MostrarResultado("Ordenamiento completado.");
            Console.WriteLine($"  Comparaciones realizadas    : {resultado.Comparaciones}");
            Console.WriteLine($"  Desplazamientos realizados  : {resultado.Intercambios}");
            Console.WriteLine("");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Lista final ordenada: ");
            Console.ResetColor();
            MostrarTiempos(tiempos);

            _consola.Pausar();
        }

        private void MostrarTiempos(int[] tiempos)
        {
            for (int i = 0; i < tiempos.Length; i++)
            {
                Console.Write($"{tiempos[i]}s  ");
            }
            Console.WriteLine("");
        }
    }
}