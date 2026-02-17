// Exercicio 2 -  Antecessor e sucessor
//----- Peça um número inteiro ao usuário e mostre:
//----- antecessor
//----- sucessor

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Digite um número inteiro: ");
            int numero = Convert.ToInt32(Console.ReadLine());
            int antecessor = numero - 1;
            int sucessor = numero + 1;
            Console.WriteLine("O número antecessor ao digitado é " + antecessor + " e o número sucessor ao digitado é " + sucessor);
        }
        catch (FormatException)
        {
            Console.WriteLine("Por favor, digite um número inteiro válido.");
        }
    }
}
