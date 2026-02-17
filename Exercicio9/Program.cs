

//9) Divisão segura 
//Peça dois números e faça a divisão.
//Tratar:
//erro de conversão
//divisão por zero
//Mostrar mensagens apropriadas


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
            var divisão = numero1 / numero2;
            Console.WriteLine("O resultado da divisão dos números informados é: " + divisão);
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Não é possível dividir por zero.");
        }
        catch (FormatException)
        {
            Console.WriteLine("A informação digitada não corresponde a um número inteiro.");
        }
    }
}

