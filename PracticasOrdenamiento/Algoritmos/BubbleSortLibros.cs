using System;
using PracticasOrdenamiento.Consola;
using PracticasOrdenamiento.Modelos;

namespace PracticasOrdenamiento.Algoritmos
{
    public class BubbleSortLibros
    {
        private readonly UtilidadesConsola _consola;

        public BubbleSortLibros(UtilidadesConsola consola)
        {
            _consola = consola;
        }

        //Ordena el arreglo de libros por título usando Bubble Sort. En cada pasada, el título más grande "burbujea" hacia el final del arreglo.
        public ResultadoOrdenamiento Ordenar(Libro[] libros)
        {
            int comparaciones = 0;
            int intercambios = 0;
            int n = libros.Length;

            for (int i = 0; i < n - 1; i++)
            {
                bool huboIntercambio = false;

                //Recorre hasta el último elemento no ordenado (los del final ya están fijos)
                for (int j = 0; j < n - 1 - i; j++)
                {
                    comparaciones++;

                    //Si el título actual es mayor que el siguiente, se intercambian de posición
                    if (string.Compare(libros[j].Titulo, libros[j + 1].Titulo, StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        Libro temp = libros[j];
                        libros[j] = libros[j + 1];
                        libros[j + 1] = temp;
                        intercambios++;
                        huboIntercambio = true;
                    }
                }

                Console.WriteLine("");
                _consola.MostrarSubtitulo($"--- Pasada {i + 1} ---");
                MostrarEstado(libros, i);

                //Optimización: si en toda la pasada no hubo ningún intercambio,el arreglo ya está completamente ordenado y no hace falta continuar
                if (!huboIntercambio)
                {
                    Console.WriteLine("");
                    _consola.MostrarDestacado("  ✓ Sin intercambios — arreglo ya ordenado, algoritmo finaliza.", ConsoleColor.Green);
                    _consola.Pausar();
                    break;
                }

                //Pauso para que el usuario observe cómo quedó el arreglo en esta pasada
                _consola.Pausar();
            }

            return new ResultadoOrdenamiento { Comparaciones = comparaciones, Intercambios = intercambios };
        }

        //Imprime el arreglo completo resaltando en verde los elementos ya en su posición final
        private void MostrarEstado(Libro[] libros, int pasadaActual)
        {
            int ordenadosDesde = libros.Length - 1 - pasadaActual;
            for (int k = 0; k < libros.Length; k++)
            {
                if (k >= ordenadosDesde)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"  [{k}] {libros[k].Titulo} ✓");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"  [{k}] {libros[k].Titulo}");
                }
            }
        }
    }
}