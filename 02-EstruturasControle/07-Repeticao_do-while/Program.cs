//Comando Do ... While
Console.WriteLine("## Instrução Do-While ##\n");

int i = 1;

//Executa o bloco do comando pelo menos 1 vez, depois se verifica a condição
do
{
    Console.WriteLine($"i = {i}");
    i++;
} while (i <= 10);

Console.ReadKey();
Console.Clear();

//Do while aninhado - exemplo: exibir coordenadas

Console.WriteLine("## Instrução Do-While ##\n");

int x = 0;

do
{
    int y = 0;
    do
    {
        Console.Write($"({x},{y})");
        y++;
    } while (y < 5);
    x++;
    Console.WriteLine();
} while (x < 5);

Console.WriteLine("Fim do processamento");
Console.ReadKey();