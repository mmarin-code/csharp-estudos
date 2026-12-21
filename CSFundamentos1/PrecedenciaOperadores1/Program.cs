Console.WriteLine("## Precedência Operadores ##\n");
//() e [] alteram a precedência da operação

//Ordem de precedência operadores aritiméticos: *,/,%,+,-
int x = 10 - 2 * 3;  //4
int y = (10 - 2) * 3;//24

Console.WriteLine($"10 - 2 * 3 = {x}");
Console.WriteLine($"(10 - 2) * 3 = {y}");

Console.ReadKey();
Console.Clear();

//Ordem de precedência operadores lógicos: !, &&, ||
bool a = !(9 != 8) && 5 >= 7 || 8 >= 6;  //True
bool b = !(9 != 8) && (5 >= 7 || 8 >= 6);//False

Console.WriteLine($"!(9 != 8) && 5 >= 7 || 8 >= 6 : {a}");
Console.WriteLine($"!(9 != 8) && (5 >= 7 || 8 >= 6) :{b}");

Console.ReadKey();
Console.Clear();

//Ordem de precedência operadores de decremento
int q = 5, j = 6, k = 4;
int r = --q * j - ++k; //((--q) * j) - (++k); resultado: 19

Console.WriteLine("q = 5, j = 6, k = 4");
Console.WriteLine($"r = --q * j - ++k --> r = {r}");