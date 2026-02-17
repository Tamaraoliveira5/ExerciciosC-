
// 1 - Dobro de um número 
//Peça um número inteiro ao usuário e mostre:
//o número digitado
//o dobro desse número

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Digite um número inteiro: ");
            int numero = Convert.ToInt32(Console.ReadLine());
            int dobro = numero * 2;
            Console.WriteLine("O dobro do número digitado é: " + dobro);
        }
        catch (FormatException)
        {
            Console.WriteLine("Por favor, digite um número inteiro válido.");
        }
    }
}
