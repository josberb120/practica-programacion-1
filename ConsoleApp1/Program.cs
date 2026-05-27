using System;

class Program
{
    static void Main()
    {
        // Pedir los números al usuario
        Console.Write("Digite el primer número: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Digite el segundo número: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        // Operaciones
        double suma = num1 + num2;
        double resta = num1 - num2;
        double multiplicacion = num1 * num2;
        double division = num1 / num2;

        // Raíz cuadrada
        double raiz1 = Math.Sqrt(num1);
        double raiz2 = Math.Sqrt(num2);

        // Mostrar resultados
        Console.WriteLine("\n--- RESULTADOS ---");
        Console.WriteLine("Suma: " + suma);
        Console.WriteLine("Resta: " + resta);
        Console.WriteLine("Multiplicación: " + multiplicacion);
        Console.WriteLine("División: " + division);
        Console.WriteLine("Raíz cuadrada del primer número: " + raiz1);
        Console.WriteLine("Raíz cuadrada del segundo número: " + raiz2);

        Console.ReadKey();
    }

}