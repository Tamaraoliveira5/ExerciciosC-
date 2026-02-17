//10) Salário mensal 

//Peça:
//valor por hora
//horas trabalhadas no mês
//Calcule e mostre salário final.


class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Informe o valor por hora trabalhada: ");
            var valorHora = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Informe a quantidade de horas trabalhadas no mês: ");
            var horaTrabalhada = Convert.ToDouble(Console.ReadLine());
            var salario = valorHora * horaTrabalhada;
            Console.WriteLine("O valor do salário mensal é de R$ " + salario);
        }
        
        catch (FormatException)
        {
            Console.WriteLine("A informação digitada não corresponde a um valor válido.");
        }
    }
}