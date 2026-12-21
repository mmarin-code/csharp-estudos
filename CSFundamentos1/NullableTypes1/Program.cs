/* Nullable Types ou Tipos Anuláveis */
Console.WriteLine("## Nullable Types ##\n");

//Tipos de Valor não podem ser nulos, por isso o compilador entende a seguinte sintaxe como errada:
//<tipoValor> var = null;

/* Para superar esse problema, foram criados os Nullable Types,
 * que permitem atribuir "null" a um tipo de valor */

Nullable<int> i = null;
Nullable<double> d = null;
Nullable<bool> b = null;

Console.WriteLine(i);
Console.WriteLine(d);
Console.WriteLine(b);

Console.ReadLine();
Console.Clear();

//Declaração Simplificada: tipo?

int? i1 = null;
double? d1 = null;
float? b1 = null;
bool? f1 = null;

Console.WriteLine(i1);
Console.WriteLine(d1);
Console.WriteLine(b1);
Console.WriteLine(f1);

Console.ReadLine();
Console.Clear();

//Atribuir um Nullable Type a um tipo por valor usando operador ??

//int? a = null;
//int b = a; 
//Isso gera um erro de compilação, se fosse ao contrário, atribuindo um de valor a um Nullable, daria certo
//Para contornar, se usa o operador "??"

int? a = null;
//Caso a seja nulo, atribui 0, caso não seja, o valor original de "a" é atribuido
int b2 = a ?? 0;
Console.WriteLine(b2);

Console.ReadLine();
Console.Clear();

//Em operações, todos os operandos devem ser Nullabele Type
int? x = 4;
int? y = 5;
int? z = x * y;

Console.WriteLine(z);

Console.ReadLine();
Console.Clear();

/* Propriedades de leitura
 * 
 * HasValue: retorna "true" se tiver valor e "false" se for null
 * Value: exibe o valor atribuído
*/

int? b3 = 100;
if(b3.HasValue)
{
    Console.WriteLine($"b = {b3.Value}");
}
else
{
    Console.WriteLine("b não possui um valor");
}

Console.ReadLine();
/* Principais usos dos Nullable Types
 * 
 * 1. Representar ausência de valor
 * 2. Interações com bancos de dados
 * 3. Lógicas de negócios
 */