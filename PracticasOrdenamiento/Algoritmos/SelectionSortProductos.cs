using System;
using PracticasOrdenamiento.Consola;
using PracticasOrdenamiento.Modelos;

namespace PracticasOrdenamiento.Algoritmos
{
    public class SelectionSortProductos
    {
        private readonly UtilidadesConsola _consola;

        public SelectionSortProductos(UtilidadesConsola consola)
        {
            _consola = consola;
        }

        //Ordena el arreglo de productos por precio usando Selection Sort.
        //En cada iteración, encuentra el precio mínimo del tramo no ordenado y lo coloca en la posición correcta.
        public ResultadoOrdenamiento Ordenar(Producto[] productos)
        {
            int comparaciones = 0;
            int intercambios = 0;
            int n = productos.Length;

            for (int i = 0; i < n - 1; i++)
            {
                //Se asume que el primero del tramo no ordenado es el mínimo
                int indiceMenor = i;

                //Busca si existe algún precio menor en el resto del arreglo
                for (int j = i + 1; j < n; j++)
                {
                    comparaciones++;
                    if (productos[j].Precio < productos[indiceMenor].Precio)
                    {
                        indiceMenor = j;
                    }
                }

                Console.WriteLine("");
                _consola.MostrarSubtitulo($"--- Iteración {i + 1} ---");
                _consola.MostrarDestacado(
                    $"  Índice mínimo seleccionado: [{indiceMenor}] → {productos[indiceMenor].Nombre} (RD${productos[indiceMenor].Precio})",
                    ConsoleColor.Yellow
                );

                //Solo se intercambia si el mínimo encontrado no está ya en la posición correcta
                if (indiceMenor != i)
                {
                    Producto temp = productos[i];
                    productos[i] = productos[indiceMenor];
                    productos[indiceMenor] = temp;
                    intercambios++;
                    _consola.MostrarDestacado($"  Intercambiando [{i}] ↔ [{indiceMenor}]", ConsoleColor.DarkYellow);
                }
                else
                {
                    _consola.MostrarDestacado("  Sin intercambio necesario.", ConsoleColor.DarkGray);
                }

                MostrarEstado(productos, i);

                //Pausa para observar el estado del arreglo tras cada selección
                _consola.Pausar();
            }

            return new ResultadoOrdenamiento { Comparaciones = comparaciones, Intercambios = intercambios };
        }

        //Imprime el arreglo marcando en verde los productos ya ubicados definitivamente
        private void MostrarEstado(Producto[] productos, int ordenadosHasta)
        {
            for (int k = 0; k < productos.Length; k++)
            {
                if (k <= ordenadosHasta)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"  [{k}] {productos[k].Nombre}: RD${productos[k].Precio} ✓");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"  [{k}] {productos[k].Nombre}: RD${productos[k].Precio}");
                }
            }
        }
    }
}