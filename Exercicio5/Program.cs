// Exercicio 5 -   Conversão de metros para centímetros 
// --- Peça um valor em metros e mostre o valor em centímetros

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Digite a medida em metros: ");
            var metros = Convert.ToDouble(Console.ReadLine());
            var converte = metros * 100;    
            Console.WriteLine("A medida informada é de: "+ converte + " centímetros");
        }
        catch (FormatException)
        {
            Console.WriteLine("Por favor, digite um número inteiro válido.");
        }
    }
}