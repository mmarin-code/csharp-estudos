Console.WriteLine("## Conversão de tipos##\n");

//Conversão Implícita: o próprio compilador converte o tipo das variáveis
int varInt = 100;
double varDouble = varInt;

//Todo tipo de menor extensão em bytes pode ser convertido em um tipo com extensão maior
//Ex.: byte --> short; float --> double, etc.

Console.WriteLine(varDouble);
Console.ReadLine();

//Conversão Explícita: Precisa ser realizada manualmente pelo programador
varDouble = 12.456;      //8 bytes
varInt = (int)varDouble; //4 bytes (perda de precisão); Processo de Casting

Console.WriteLine(varInt);

//Conversão Explícita em expressões numéricas
int num1 = 10;
int num2 = 4;

float resultado = (float) num1 / num2;  // 10/4 = 2.5
Console.WriteLine(resultado);
//O compilador realiza a operação e confere ao resultado no mesmo tipo que os operandos
//por isso a necessidade de cast
Console.ReadLine();

//Conversão de tipos numéricos para string com o método .ToString()

int valorInt = 123;
double valorDouble = 12.45;
decimal valorDecimal = 12.45678m;

string s1 = valorInt.ToString();
string s2 = valorDouble.ToString();
string s3 =  valorDecimal.ToString();

Console.WriteLine(s1);
Console.WriteLine(s2);
Console.WriteLine(s3);

Console.ReadLine();

//Conversão de tipos usando a classe Convert

valorInt = 10;
valorDouble = 5.35;
bool valorBool = true;

Console.WriteLine(Convert.ToString(valorInt));
Console.WriteLine(Convert.ToDouble(valorInt));
Console.WriteLine(Convert.ToString(valorBool));
Console.WriteLine(Convert.ToInt32(valorDouble));

//Caso o valor a ser convertido seja mais amplo que o tipo de destino
//ocorre um erro em tempo de execução chamado "OverflowException"

varInt = 1000000;
Console.WriteLine(Convert.ToByte(varInt));