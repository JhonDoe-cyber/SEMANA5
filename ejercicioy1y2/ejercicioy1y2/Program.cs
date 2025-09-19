using System;

namespace ejercicioy1y2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            ejer2();
            Console.ReadKey();
        }

        
        static void ejer1()
        {
            Console.Write("Ingrese el precio del producto: ");
            double precio = Convert.ToDouble(Console.ReadLine());

            Console.Write("*****Ingrese el código de descuento*****\n1=Estudiante, \n2=Empleado, \n3=Cliente frecuente\n: ");
            int codigo = Convert.ToInt32(Console.ReadLine());

            double descuento = 0;

            if (codigo == 1)
                descuento = 0.10;
            else if (codigo == 2)
                descuento = 0.15;
            else if (codigo == 3)
                descuento = 0.20;
            else
                Console.WriteLine("Código inválido, no se aplica descuento.");

            double precioFinal = precio - (precio * descuento);

            if (precio > 500)
                precioFinal = precioFinal - (precio * 0.05);

            Console.WriteLine("El precio final es: " + Math.Round(precioFinal, 2));
        }

        
        static void ejer2()
        {
            Console.Write("Ingrese una nota (0-20): ");
            int nota = Convert.ToInt32(Console.ReadLine());

            if (nota < 0)
                Console.WriteLine("Advertencia: no puede ingresar notas negativas.");
            else if (nota > 20)
                Console.WriteLine("Advertencia: la nota máxima es 20.");
            else
            {
                if (nota <= 10)
                    Console.WriteLine("Desaprobado");
                else if (nota <= 13)
                    Console.WriteLine("Regular");
                else if (nota <= 17)
                    Console.WriteLine("Bueno");
                else
                    Console.WriteLine("Excelente");

                if (nota >= 14 && nota % 2 == 0)
                    Console.WriteLine("Buen desempeño con nota par");

                if (nota < 11 || nota % 2 != 0)
                    Console.WriteLine("Necesita reforzar");

                double raiz = Math.Sqrt(nota);
                double cubo = Math.Pow(nota, 3);

                Console.WriteLine("Raíz cuadrada: " + Math.Round(raiz, 1));
                Console.WriteLine("Potencia al cubo: " + cubo);

            }
        }
    }
}
