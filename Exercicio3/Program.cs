// Exercicio 3 -  Soma de dois números 
// ------ Leia dois números inteiros e mostre a soma dos números em uma frase completa

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Digite o primeiro número inteiro: ");
            int numero1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Digite o segundo número inteiro: ");
            int numero2 = Convert.ToInt32(Console.ReadLine());
            int soma = numero1 + numero2;
            Console.WriteLine("A soma dos números digitados é: " + soma);
        }
        catch (FormatException)
        {
            Console.WriteLine("Por favor, digite um número inteiro válido.");
        }
    }
}