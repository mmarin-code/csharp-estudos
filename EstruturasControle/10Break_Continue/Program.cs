Console.WriteLine("## break e continue ##\n");

//Utilização do Break
for (; ; )
{
    Console.WriteLine("Tecle algo (X sai)");
    var opcao = Console.ReadLine();

    Console.WriteLine(opcao.ToUpper());

    if (opcao == "X" || opcao == "x")
    {
        Console.WriteLine("Tchau...");
        break;
    }
}

Console.WriteLine("\nFim do processamento");
Console.ReadKey();
Console.Clear();

//Instrução Continue
Console.WriteLine("## break e continue ##\n");

for (int i = 1; i <= 10; i++)
{
    if (i == 4)
        //Retoma o laço para o começo da execução, logo vai alterar o iterador e verificar a condição
        //Neste caso, pulando o print do nº 4
        continue;

    Console.WriteLine(i);
}

Console.WriteLine("\nFim do processamento");
Console.ReadKey();
Console.Clear();

//Utilizando break e continue juntos em um laço
Console.WriteLine("## break e continue ##\n");

for (int i = 1; i <= 10; i++)
{
    if (i == 5)
        //Quando i for 5, continua o laço do começo
        continue;
    if (i > 8)
        //Quando i for maior que 8 sai do laço
        break;

    Console.WriteLine($"{i}");
}

Console.WriteLine("\nFim do processamento");
Console.ReadKey();