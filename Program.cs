using static System.Console;
using static System.Math;
namespace ConsoleApp1
{
    internal class Program
    {







        //Ejercicio 3
        /*
         Partiendo del ejercicio 1, agregar un tercer número y modificar las 
        operaciones para que cada una de ellas sea en base a esos 3 en 
        vez de 2 y mostrar el resultado de cada operación.
        */
        //Ejercicio 5
        /*
         Leer la cantidad y precio de un artículo y calcular su importe, 
        mostrar el resultado en pantalla.
        */



        static void Main(string[] args)
        {
            //Ejercicio 1
            /*
             Crear un programa que permita introducir por teclado dos 
            números enteros y mostrar el resultado de la suma, resta, 
            multiplicación y división.
            */
            /*
            int numero1, numero2, suma, resta, multiplicacion, division;
            Console.Write("Ingresa el primer numero: ");
            numero1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Ingresa el segundo numero: ");
            numero2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\n------Resultados---------");
            Console.WriteLine($"\nLa suma es {numero1+numero2}");
            Console.WriteLine($"La resta es {numero1-numero2}");
            Console.WriteLine($"La multiplicacion es {numero1*numero2}");
            Console.WriteLine($"La division es {numero1/numero2}");
            double elevado = Math.Pow(numero1, numero2);
            Console.WriteLine($"Elevado a {elevado}");
            */

















            //Ejercicio 2
            /*
            Crear un programa que permita calcular el sueldo neto de un 
            empleado, partiendo del pago por hora y las horas trabajadas, 
            aplicar un descuento de AFP que es 2.87% y SFS que es el 
            3.04%,sumar los descuentos y luego debe restarlos del sueldo 
            bruto.
            */
            /*
            Console.WriteLine("Calculadora de Salario Neto");
            Console.Write("Horas trabajadas: ");
            double ht, sh, sb, descT, afp, sfs;
            ht = Convert.ToDouble(Console.ReadLine());
            Console.Write("Salario por hora: ");
            sh = Convert.ToDouble(Console.ReadLine());
            sb = ht * sh;
            afp = sb * 0.0287;
            sfs = sb * 0.0304;
            descT = afp + sfs;
            Console.WriteLine($"\nTu sueldo bruto es de {sb}");
            Console.WriteLine($"Descuento de AFP: {afp}");
            Console.WriteLine($"Descuento de AFP: {sfs}");
            Console.WriteLine($"Descuento total: {descT}");
            Console.WriteLine($"Sueldo neto: {sb - descT}");
            */











            //Ejercicio 4
            /*
             Leer 5 números por teclado y calcular el promedio, luego imprimir 
            el resultado. Para obtener el promedio, se realiza sumando las 
            cantidades y luego se divide entre ellas.
            */

            /*
            double num1, num2, num3, num4, num5;
            Console.Write("Escribe el primer numero: ");
            num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Escribe el segundo numero: ");
            num2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Escribe el tercero numero: ");
            num3 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Escribe el cuarto numero: ");
            num4 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Escribe el quinto numero: ");
            num5 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($"el promedio es de: {(num1 + num2 + num3 + num4 + num5) / 5}");
            *//*
            List<double> pene = new List<double>();
            Console.WriteLine("Cantidad de numeros a promediar");
            int cantidad = Convert.ToInt32(Console.ReadLine());
            for (double i = 1; i <= cantidad; i++)
            {
                Console.Write($"Escribe el numero {i}: ");
                double acc = Convert.ToDouble(Console.ReadLine());
                pene.Add(acc);
            }

            Console.WriteLine($"El Promedio es de {pene.Average()}");
            */


            WriteLine("Voy a contar los positivos , ceros y negativos del rango que me des");
            double num1, num2, ceros = 0, positivos = 0, negativos = 0, sumatoria= 0;
            Write("\nPrimero dame un numero NEGATIVO que sera el inical: ");
            num1 = Convert.ToDouble(ReadLine());
            Write("Ahora dame un numero POSITIVO que sera el final: ");
            num2 = Convert.ToDouble(ReadLine());


            if (num2 < 0 && num1 > 0)
            {
                WriteLine($"Lit esta alrevez");
                double aux = num1;
                num1 = num2;
                num2 = aux;
            }
            else if (num1 > 0)
            {
                WriteLine($"\nConvertire el numero inicial {num1} a negativo");
                num1 = num1 * -1;
            }
            else if (num2 < 0)
            {
                WriteLine($"\nConvertire el numero final {num2} a negativo");
                num2 = num2 * -1;
            }

            WriteLine($"\nLos numeros entre {num1} y {num2} son: ");

            for (double i = num1; i <= num2; i++)
            {

                Write($"{i} ");
                if (i == 0)
                {
                    ceros++;
                }
                if (i < 0)
                {
                    negativos++;
                }
                if (i > 0)
                {
                    positivos++;
                }
                sumatoria += i;
            }

            WriteLine();
            WriteLine("\nConteo de numeros: ");
            WriteLine($"Hay {ceros} cero/s");
            WriteLine($"Hay {positivos} Positivo/s");
            WriteLine($"Hay {negativos} Negativo/s");

            WriteLine("\n La Sumatoria total de los numeros es: ");
            WriteLine(sumatoria);

        }
    }
}
        //Ejercicio especial
        // Hacer un bucle que for el cual le pidas 2 datos al usuario, el numero inicial (tiene que ser negativo)
        // y el numero final (tiene que ser positivo) recorrrerlos, contar la cantidad negativa, y positiva y -1
        // y hacer una sumatoria

