
//12) Área do retângulo 
//Peça base e altura.
//Mostre:
//área
//perímetro

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Informe a medida da base do retângulo: ");
            var baseRetangulo = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Informe a medida da altura do retângulo: ");
            var alturaRetangulo = Convert.ToDouble(Console.ReadLine());
            var area = baseRetangulo * alturaRetangulo;
            var perimetro = 2 * (baseRetangulo + alturaRetangulo);
            Console.WriteLine("A área do retângulo é: " + area);
            Console.WriteLine("O perímetro do retângulo é: " + perimetro);
            
        }

        catch (FormatException)
        {
            Console.WriteLine("A informação digitada não corresponde a um valor válido.");
        }
    }
}