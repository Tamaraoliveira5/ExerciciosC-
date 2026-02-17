// Exercicio 4  -  Soma de dois números 
// ------ Leia dois números inteiros e mostre:
        //soma
        //subtração
        //multiplicação
        //divisão inteira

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
            int subtração = numero1 - numero2;
            int multiplicação = numero1 * numero2;
            int divisão = numero1 / numero2;

            Console.WriteLine("A soma dos números digitados é: " + soma);
            Console.WriteLine("A subtração dos números digitados é: " + subtração);
            Console.WriteLine("A multiplicação dos números digitados é: " + multiplicação);
            Console.WriteLine("A divisão inteira dos números digitados é: " + divisão);

        }
        catch (FormatException)
        {
            Console.WriteLine("Por favor, digite um número inteiro válido.");
        }
    }
}