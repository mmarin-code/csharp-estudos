Console.WriteLine("## Entrada de dados ##\n");

//Console.ReadLine() é utilizado como padrão para entrada de dados
Console.WriteLine("\nInforme o seu nome: ");
string nome = Console.ReadLine();

//Como o Console.ReadLine() só confere strings,
//para obter outros tipos de dados deve se fazer uma Conversão Explícita
Console.WriteLine("\nInforme a sua idade: ");
int idade = Convert.ToInt32(Console.ReadLine());

Console.WriteLine($"\nO seu nome é {nome}");
Console.WriteLine($"\ne voce tem {idade} anos");

//Usado como padrão para "congelar a tela"
Console.ReadKey();

//Lê somente um caracterer e concede o seu código ASCII
Console.WriteLine("Digite um caracter e descubra seu código ASCII: ");
int charc = Console.Read();

Console.WriteLine($"O código ASCII é: {charc}");

Console.ReadKey();