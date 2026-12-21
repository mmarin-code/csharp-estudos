/* Tipos não numéricos: bool e char */

Console.WriteLine("Atribuindo valores para bool e char");

bool ativo = true;
// Definição modelo .NET
bool inativo = false;

Console.WriteLine(ativo);
Console.WriteLine(inativo);

Console.WriteLine(10 == 15);
Console.WriteLine(10 == 10);

int x = 10;
int y = 15;
Console.WriteLine(x > y);

char letra1 = 'A';
// Representação de caracter UNICODE 
char letra2 = '\u0041';

Console.WriteLine(letra1);
Console.WriteLine(letra2);

Console.ReadLine();

// Caracteristicas Importantes
/*
- O tipo "bool" pode ser obtido como resultado de operções de comparção e igualdade
- Valor padrão bool : "false"
- Valor padrão char : '\0'
*/