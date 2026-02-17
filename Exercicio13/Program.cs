

//13) Média de duas provas 
//Peça duas notas (double).
//Mostre média com 2 casas decimais.
//Dica:
//Use ToString("F2"

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Informe a nota da primeira prova: ");
            var nota1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Informe a nota da segunda prova: ");
            var nota2 = Convert.ToDouble(Console.ReadLine());
            var media = nota1 + nota2 / 2;  
            Console.WriteLine($"A média das notas é: {media:F2}");
          

        }

        catch (FormatException)
        {
            Console.WriteLine("A informação digitada não corresponde a um valor válido.");
        }
    }
}