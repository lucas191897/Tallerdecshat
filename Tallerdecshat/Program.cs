using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tallerdecshat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Escribir mensaje 
            Console.WriteLine("Bienvenido a C#");

            //-- Definir Variables -- 
            int a, b, producto;

            //--Entrada de DAtos --
              Console.WriteLine("Ingrese Primer Numero");
            //Guardar valor de Consola 
            a= int.Parse(Console.ReadLine());
            //a = int.TryParse(Consola.ReadLine()); //Boolean True o False

            Console.WriteLine("Ingrese Segundo Numero:");
            //Guardar valor de Consola 
            b = Convert.ToInt32(Console.ReadLine());
            //b = int.TryParse(Consola.ReadLine()); //Boolean True o False

            //--Proceso --
            producto = a * b;

            //Salida Datos --
            Console.WriteLine("El producto es: " +producto);
            Console.WriteLine($"El producto de {a} * { b} = { producto}");
            //Detener pantalla para mostrar el resultado 
            Console.ReadKey();
        }
    }
}
