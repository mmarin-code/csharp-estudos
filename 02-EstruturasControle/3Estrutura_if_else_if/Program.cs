Console.WriteLine("## Instrução if-else-if ##\n");

Console.Write("Informe a nota do aluno: ");
var nota = Convert.ToDouble(Console.ReadLine());

//Estrutura e sintaxe if-else-if
if(nota < 5)
{
    Console.WriteLine("\nALUNO REPROVADO");
}
else if(nota >= 5 && nota < 6)
{
    Console.WriteLine("\nALUNO EM RECUPERAÇÃO");
}
else if(nota >= 6 && nota <= 9)
{
    Console.WriteLine("\nAlUNO APROVADO");
}
else
{
    Console.WriteLine("\nALUNO APROVADO COM DISTINÇÃO");
}

Console.WriteLine("\nFim do Processamento...");

Console.ReadKey();