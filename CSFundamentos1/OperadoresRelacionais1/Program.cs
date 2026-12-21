Console.WriteLine("## Operadores Relacionais ##\n");

//Operações relacionais com tipos númericos
int x = 10;
int y = 20;

Console.WriteLine($"Valor de x: {x}");
Console.WriteLine($"Valor de y: {y}");

Console.WriteLine(x == y);
Console.WriteLine(x > y);
Console.WriteLine(x < y);
Console.WriteLine(x >= y);
Console.WriteLine(x <= y);
Console.WriteLine(x != y);

Console.ReadKey();
Console.Clear();

//Operações relacionais com strings
string a = "Curso";
string b = "curso";

Console.WriteLine($"Valor de a: {a}");
Console.WriteLine($"Valor de b: {b}");

Console.WriteLine(a == b);
Console.WriteLine(a.Equals(b));  //método Equals dentro da classe do tipo string

Console.ReadKey();