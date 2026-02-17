//DESAFIO
//15) Simulador de compra 
//Peça:
//nome do produto
//preço unitário
//quantidade
//Calcule:
//valor total
//Mostre:
//Resumo da compra:
//Produto: X
//Quantidade: X
//Total: R$ X
//Use:
//variáveis
//conversões
//concatenação
//try/catch para preço e quantidade
//Sem laços

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Informe o nome do produto: ");
            var nomeProduto = Console.ReadLine();
            Console.WriteLine("Informe o preço unitário: ");
            var preçoUnitario = Convert.ToDouble(Console.ReadLine()); 
            Console.WriteLine("Informe a quantidade do produto:");
            int quantidade = Convert.ToInt32(Console.ReadLine());
            double valorTotal = preçoUnitario * quantidade;
            Console.WriteLine("Resumo da compra:");
            Console.WriteLine("Produto: " + nomeProduto);
            Console.WriteLine("Quantidade: " + quantidade);
            Console.WriteLine("Valor total: R$ " + valorTotal.ToString("F2"));
                       
        }
        catch (FormatException)
        {
            Console.WriteLine("A informação digitada não corresponde a um valor válido.");
        }
    }
  
}