Console.WriteLine("## Operador Uniário e Ternário ##\n");

int positivo = 1;
int resultado1;

//Operador '+' : retorna o valor positivo de um número.
resultado1 = +positivo;
Console.WriteLine(resultado1);

Console.ReadKey();

Console.Write("\nInforme o número: ");
var n = Convert.ToInt32(Console.ReadLine());
//Operador '-' : retorna o valor negativo de um número.
Console.WriteLine($"\nO negativo de {n} é {-n}");

Console.ReadKey();

Console.Write("\nInforme a temperatura: ");
var temp = Convert.ToDouble(Console.ReadLine());
//Operador Ternário : condição ? caso_true : caso_false
var resultado2 = temp > 27 ? "Quente" : "Normal";

Console.WriteLine($"O tempo está {resultado2}");

Console.ReadKey();

Console.Write("\nInforme o valor de x: ");
var x = Convert.ToInt32(Console.ReadLine());

Console.Write("\nInforme o valor de y: ");
var y = Convert.ToInt32(Console.ReadLine());

string resultado = x > y ? "x é maior que y" :
                   x < y ? "x é menor que y" :
                   x == y ? "x é igual a y" : "Sem resultado";

Console.WriteLine(resultado);

Console.ReadKey();