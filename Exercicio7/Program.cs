// Exercicio 7 -   7) Leitura segura de número 
//Peça um número inteiro.
//Use 
//try/catch .
//Se o usuário digitar texto:
//Mostrar: "Entrada inválida. Digite apenas números.


using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Digite um número inteiro: ");
            int numero = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("O número informado é: " + numero + " e está válido");
        }
        catch (FormatException)
        {
            Console.WriteLine("Entrada inválida. Digite apenas números inteiros.");
        }
    }
}