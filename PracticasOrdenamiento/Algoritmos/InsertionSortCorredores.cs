using System;
using PracticasOrdenamiento.Consola;
using PracticasOrdenamiento.Modelos;

namespace PracticasOrdenamiento.Algoritmos
{
    public class InsertionSortCorredores
    {
        private readonly UtilidadesConsola _consola;

        public InsertionSortCorredores(UtilidadesConsola consola)
        {
            _consola = consola;
        }

        //Ordena los tiempos de llegada usando Insertion Sort.Simula registrar cada corredor en tiempo real:
        //entonces toma el nuevo tiempo y lo inserta en la posición correcta del tramo ya ordenado.
        public ResultadoOrdenamiento Ordenar(int[] tiempos)
        {
            int comparaciones = 0;
            int desplazamientos = 0;
            int n = tiempos.Length;

            for (int i = 1; i < n; i++)
            {
                //El elemento actual que se va a insertar en el lugar correcto
                int clave = tiempos[i];
                int j = i - 1;

                Console.WriteLine("");
                _consola.MostrarSubtitulo($"--- Inserción {i}: Corredor con {clave}s ---");

                //Desplaza hacia la derecha todos los elementos mayores que la clave
                while (j >= 0 && tiempos[j] > clave)
                {
                    comparaciones++;
                    tiempos[j + 1] = tiempos[j];
                    desplazamientos++;
                    j--;
                }

                //Cuenta la última comparación que rompió el ciclo (cuando encontró su lugar)
                if (j >= 0) comparaciones++;

                //Coloca la clave en su posición definitiva dentro del tramo ordenado
                tiempos[j + 1] = clave;

                _consola.MostrarDestacado($"  Insertado {clave}s en posición [{j + 1}]", ConsoleColor.Yellow);
                MostrarEstado(tiempos, i);

                //Pausa para observar cómo crece el tramo ordenado con cada nuevo corredor
                _consola.Pausar();
            }

            return new ResultadoOrdenamiento { Comparaciones = comparaciones, Intercambios = desplazamientos };
        }

        // Aquí se muestra el arreglo: en verde el tramo ya ordenado, en gris los tiempos aún no procesados
        private void MostrarEstado(int[] tiempos, int ordenadosHasta)
        {
            Console.Write("  ");
            for (int k = 0; k < tiempos.Length; k++)
            {
                if (k <= ordenadosHasta)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write($"[{tiempos[k]}s] ");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write($"[{tiempos[k]}s] ");
                    Console.ResetColor();
                }
            }
            Console.WriteLine("");
        }
    }
}