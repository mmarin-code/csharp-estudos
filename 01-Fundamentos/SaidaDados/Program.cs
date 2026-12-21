Console.WriteLine("Saída de dados: Formatação ");
Console.WriteLine();

int idade = 25;
string nome = "Maria";
Console.WriteLine(nome);
Console.WriteLine(idade);
Console.WriteLine();

//Escreve na mesma linha 'Maria tem 25 anos'
Console.Write(nome);
Console.Write(" tem ");
Console.Write(idade);
Console.Write(" anos ");
Console.WriteLine();

//usar a concatenação: usando o operador "+"
Console.WriteLine("\n-----concatenação-----");
Console.WriteLine(nome + " tem " + idade + " anos");
Console.Write(nome + " tem " + idade + " anos\n");

//usar a interpolação de strings : $ -> a interpolação {}
Console.WriteLine("\n-----interpolação-----");
Console.WriteLine($"{nome} tem {idade} anos");

//usar placeholders: usa {} com numeração com inicio em 0
Console.WriteLine("\n-----placeholders-----");
Console.WriteLine("{0} tem {1} anos", nome, idade);

Console.ReadLine();