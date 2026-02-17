//8) Soma segura 
//Peça dois números.
//Use 
//try/catch para evitar erro de conversão.
//Se der erro:
//Mostrar mensagem amigável e encerrar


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
            Console.WriteLine("Os números informados são: " + numero1 + " e " + numero2);
        }
        catch (FormatException)
        {
            Console.WriteLine("A informação digitada não corresponde a um número inteiro. O sistema será encerrado.");
        }
    }
}

