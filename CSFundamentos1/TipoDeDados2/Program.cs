/* Tipos números de ponto flutuante */

Console.WriteLine("Atribuindo valores a double, float e decimal");
Console.WriteLine();

double n1 = 1.234;
float n2 = 1.234f;

decimal n3;
n3 = 1.234m;
// Tanto para float como para decimal necessita do literal para reconhecimento do tipo

Console.WriteLine(n1);
Console.WriteLine(n2);
Console.WriteLine(n3);

Console.ReadLine();

Console.WriteLine("Comparando a precisão de float, double e decimal");
Console.WriteLine();

float x = 1f / 3f;
// Aqui temos que usar o literal "d" para expressar a divisão de dois nº de ponto flutuante
double y = 1d / 3d;            
decimal z = 1m / 3m;

Console.WriteLine(x);
Console.WriteLine(y);
Console.WriteLine(z);

Console.ReadLine();

// Características Importantes
/*
- São tipos de valor armazenados na stack
- O tipo "double" é usado para cálculos científicos e o "decimal" para cálculos financeiros
- São tipos que podemos inicializar usando literais (f-F, d-D, m-M)
*/