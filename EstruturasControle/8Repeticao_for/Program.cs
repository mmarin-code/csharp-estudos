Console.WriteLine("## Instrução for ##\n");

int resultado, numero;

Console.WriteLine("Informe o número inteiro: ");
numero = int.Parse(Console.ReadLine());

for(var i = 1; i <= 10; i++)
{
    resultado = numero * i;
    Console.WriteLine($"{numero} X {i} = {resultado}");
}

Console.WriteLine("\nFim do processamento");
Console.ReadKey();