Console.WriteLine("## Instrução if ##\n");

Console.WriteLine("Cliente Especial (true/false)");
var resposta = Convert.ToBoolean(Console.ReadLine());

//Sintaxe IF 
if(resposta)
    //Caso seja somente uma instrução não é necessário as {}
    Console.WriteLine("Desconto de 10%");

Console.WriteLine("Fim do processamento");

Console.ReadKey();
Console.Clear();

//Fazendo comparação somente com if

Console.Write("Insira o valor de x: ");
int x = Convert.ToInt32(Console.ReadLine());
Console.Write("Insira o valor de y: ");
int y = Convert.ToInt32(Console.ReadLine());

if(x > y)
    Console.WriteLine("\nx é maior que y");

if (x < y)
    Console.WriteLine("\nx é menor que y");

if (x == y)
    Console.WriteLine("\nx é igual a y");

Console.ReadKey();