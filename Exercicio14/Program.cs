

//14) Minicalculadora com método 
//Crie um método:
//int Somar(int a, int b)
//No programa principal:
//leia dois números
//chame o método
//mostre resultad

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Informe o primeiro número inteiro: ");
            int numero1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Informe o segundo número inteiro: ");
            var numero2 = Convert.ToInt32(Console.ReadLine());
            int resultado = Somar(numero1, numero2);

            Console.WriteLine($"A soma de {numero1} + {numero2} é: {resultado}");
        }
        catch (FormatException)
        {
            Console.WriteLine("A informação digitada não corresponde a um valor válido.");
        }
    }
    static int Somar(int a, int b)
    {
        return a + b;
    }
}


 