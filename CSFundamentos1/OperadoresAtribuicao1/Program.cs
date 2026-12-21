using System.Drawing;

Console.WriteLine("## Operadores de atribuição ##\n");

//usando operadores de atribuição com tipos numéricos
var x = 10;

Console.WriteLine($"Valor inicial de x = {x}");
Console.WriteLine($"x += 5 ==> {x += 5}");
Console.WriteLine($"x -= 5 ==> {x -= 5}");
Console.WriteLine($"x *= 5 ==> {x *= 5}");
Console.WriteLine($"x /= 5 ==> {x /= 5}");
Console.WriteLine($"x %= 5 ==> {x %= 5}\n");

Console.ReadKey();

//usando operador de atribuição com tipo string
string y = "123";
Console.WriteLine($"Valor inicial de y = {y}");

y += "456";

Console.WriteLine($"y += \"456\" ==> {y}");

Console.ReadKey();