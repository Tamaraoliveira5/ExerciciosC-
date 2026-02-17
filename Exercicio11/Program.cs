
//11) Troco
//Peça:
//valor do produto
//valor pago
//Mostre:
//valor do troco


class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Informe o preço do produto: ");
            var preçoProduto = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Informe a quantidade de produtos: ");
            var qtdProduto = Convert.ToDouble(Console.ReadLine());
            var valorTotal = preçoProduto * qtdProduto;
            Console.WriteLine("O valor total da compra é de R$ " + valorTotal);
            Console.WriteLine("Informe o valor pago: ");
            var valorPago = Convert.ToDouble(Console.ReadLine());
            var troco = valorPago - valorTotal;
            Console.WriteLine("O valor do troco é de R$ " + troco);
        }

        catch (FormatException)
        {
            Console.WriteLine("A informação digitada não corresponde a um valor válido.");
        }
    }
}