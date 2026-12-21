Console.WriteLine("## Constantes ##\n");

//declaração de constantes com "const"
const int ANO = 12;

const int MES = 30, SEMANA = 7, QUINZENA = 15;

const int MESES_ANO = 12;
const int DIAS_ANO = 365;

//operação com constantes
const float DIAS_POR_MES = (float)DIAS_ANO / (float)MESES_ANO;

Console.WriteLine(DIAS_POR_MES);

Console.ReadKey();
Console.Clear();

//calculo da área e circunferência do círculo
double raio, circunferencia, area;
const double PI = 3.14;

Console.WriteLine("Informe o raio do círculo: ");
raio = Convert.ToDouble(Console.ReadLine());

circunferencia = 2 * PI * raio;
//cáculo da área usando a classe Math
area = Math.PI * Math.Pow(raio, 2);

Console.WriteLine($"Circunferência = {circunferencia:F2}");
Console.WriteLine($"Área = {area:F2}");

Console.ReadKey();