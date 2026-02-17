// Exercicio 6 -   Conversão de temperatura     
// --- Peça uma temperatura em Celsius e converta para Fahrenheit.


using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Digite a temperatura em Celsius: ");
            var celsius = Convert.ToDouble(Console.ReadLine());
            var fahrenheit = (celsius * 9 / 5) + 32;
            Console.WriteLine("A temperatura convertida em Fahrenheit é de: " + fahrenheit + "°F");
        }
        catch (FormatException)
        {
            Console.WriteLine("Por favor, digite um número inteiro válido.");
        }
    }
}