using System;

namespace PracticasOrdenamiento.Consola
{
    //Centralicé toda la lógica de presentación en consola. Cualquier cambio de estilo visual se hace únicamente aquí.
    public class UtilidadesConsola
    {
        public void MostrarTitulo(string titulo, ConsoleColor color)
        {
            Console.Clear();
            Console.ForegroundColor = color;
            Console.WriteLine(titulo);
            Console.WriteLine("");
            Console.ResetColor();
        }

        public void MostrarError(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("");
            Console.WriteLine(mensaje);
            Console.ResetColor();
        }

        public void MostrarResultado(string mensaje)
        {
            Console.WriteLine("");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("*** RESULTADO ***");
            Console.WriteLine("");
            Console.ResetColor();
            Console.WriteLine(mensaje);
        }

        public void MostrarOpcionMenu(string mensaje, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(mensaje);
            Console.ResetColor();
        }

        public void MostrarSubtitulo(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine(mensaje);
            Console.ResetColor();
        }

        public void MostrarDestacado(string mensaje, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(mensaje);
            Console.ResetColor();
        }

        //Aquí puese esto para pausar la ejecución y espera que el usuario presione Enter para continuar.
        //Se usa entre iteraciones para que el usuario pueda ver cada paso.
        public void Pausar()
        {
            Console.WriteLine("");
            Console.Write("Presione Enter para continuar");
            Console.ReadLine();
        }
    }
}