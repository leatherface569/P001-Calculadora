using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P001_Calculadora
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            Acciones acciones = new Acciones();
            while (true) 
            {
                switch (Menu())
                {
                    case 1:
                        Console.WriteLine("Ingrese dos numeros a sumar");
                        int a = int.Parse(Console.ReadLine());
                        int b = int.Parse(Console.ReadLine());
                        Console.WriteLine("El resultado es:" +acciones.Sumar(a, b));
                        break;

                    case 2:
                        Console.WriteLine("Ingrese dos numeros a restar");
                        int a2 = int.Parse(Console.ReadLine());
                        int b2 = int.Parse(Console.ReadLine());
                        Console.WriteLine("El resultado es:" +acciones.Restar(a2, b2));
                        break;

                    case 3:
                        Console.WriteLine("Ingrese dos numeros a Multiplicar");
                        int a3 = int.Parse(Console.ReadLine());
                        int b3 = int.Parse(Console.ReadLine());
                        Console.WriteLine("El resultado es:" + acciones.Multiplicar(a3, b3));
                        break;

                    case 4:
                        Console.WriteLine("Ingrese dos numeros a Dividir");
                        int a4 = int.Parse(Console.ReadLine());
                        int b4 = int.Parse(Console.ReadLine());
                        Console.WriteLine("El resultado es:" + acciones.Dividir(a4, b4));
                        break;

                    case 5:
                        Console.WriteLine("Hasta luego :D");
                        return;
                }
            } 
        }

        static int Menu()
        {
            int opcion;
            Console.WriteLine("1)Sumar");
            Console.WriteLine("2)Restar");
            Console.WriteLine("3)Multiplicar");
            Console.WriteLine("4)Dividir");
            Console.WriteLine("5)Salir");
            opcion = int.Parse(Console.ReadLine());
            return opcion;
        }
    }
}
