Console.WriteLine("## Instrução While ##\n");

var i = 1;
//Condição de parada do laço
while (i <= 10)
{
    Console.WriteLine($"i = {i}");
    //Incremento do contador
    i++;
}

Console.WriteLine("\nFim do processamento");

Console.ReadKey();
Console.Clear();

//Exemplo - Imprimir a tabuada de um número maior que zero
Console.WriteLine("## Instrução While ##\n");

i = 1;
var numero = 0;

Console.WriteLine("Digite um número maior que 0 e veja a sua tabuada");
numero = Convert.ToInt32(Console.ReadLine());

if (numero > 0)
{
    Console.WriteLine($"Tabuada do {numero}: ");
    while (i <= 10)
    {
        Console.WriteLine($"{numero} x {i} = {numero * i}");
        i++;
    }
}
else
    Console.WriteLine("Nº negativo ou igual a zero.");

Console.WriteLine("\nFim do processamento");

Console.ReadKey();
Console.Clear();

//Utilização do comando break - exemplo: 

Console.WriteLine("## Instrução While ##\n");

while (true)
{
    Console.WriteLine("Informe um numero inteiro: (Para sair tecle 999)");

    numero = Convert.ToInt32(Console.ReadLine());

    if (numero == 999)
        break;

    if (numero % 2 == 0)
        Console.WriteLine($"\n{numero} é PAR");
    else
        Console.WriteLine($"\n{numero} é IMPAR");
}

Console.WriteLine("\nFim do processamento");

Console.ReadKey();
Console.Clear();

//Intruções whiles aninhadas - exemplo:

Console.WriteLine("## Instrução While ##\n");

int x = 0;

while (x < 5)
{
    int y = 0;
    while (y < 5)
    {
        Console.Write($"({x},{y}) ");
        y++;
    }
    x++;
    Console.WriteLine();
}

Console.WriteLine("\nFim do processamento");

Console.ReadKey();