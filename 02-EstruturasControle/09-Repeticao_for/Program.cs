Console.WriteLine("## loop for ##\n");

//for com 2 contadores
for (int i = 0, j = 0; i + j <= 20; i++, j++)
    Console.WriteLine($"i = {i} e j = {j}");

Console.WriteLine("\nFim do processamento");

Console.ReadKey();
Console.Clear();

//for como se fosse while - sem inicializador e sem iterador 
Console.WriteLine("## loop for ##\n");

int a = 1;
for (; a <= 10;)
{
    Console.WriteLine($"i = {a}");
    a++;
}

Console.WriteLine("\nFim do processamento");

Console.ReadKey();
Console.Clear();

//loops for aninhados
Console.WriteLine("## loop for ##\n");

for (int x = 0; x < 5; x++)
{
    for (int y = 0; y < 5; y++)
        Console.Write($"({x},{y}) ");
    Console.WriteLine();
}

Console.WriteLine("\nFim do processamento");
Console.ReadKey();
Console.Clear();

//loop infinito com for
Console.WriteLine("## loop for ##\n");

a = 1;
for (; ; )
{
    Console.WriteLine($"i = {a}");
    a++;
}
//Encerrar o programa: ctrl + c