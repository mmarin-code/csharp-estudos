Console.WriteLine("## Estrutura switch-case ");

//Sintaxe e aplicação do switch-case
Console.WriteLine("Valor da Compra R$ 600,00\n");
Console.Write("Informe o nº de parcelas (1 a 3): ");
var numeroParcelas = Convert.ToInt32(Console.ReadLine());

switch(numeroParcelas)
{
    case 1:
        Console.WriteLine($"\nPrestação R$ {600/numeroParcelas}");
        break;
    case 2:
        Console.WriteLine($"\nPrestação R$ {600/numeroParcelas}");
        break;
    case 3:
        Console.WriteLine($"\nPrestação R$ {600/numeroParcelas}");
        break;
}

Console.WriteLine("\nFim do processamento...");

Console.ReadKey();
Console.Clear();

//Verificando se um número é par ou ímpar com switch-case

Console.Write("Informe o número inteiro: ");
var numero =  Convert.ToInt32(Console.ReadLine());

switch(numero % 2)
{
    case 0:
        Console.WriteLine("\n" + numero + " é PAR");
        break;
    case 1:
        Console.WriteLine("\n" + numero + " é IMPAR");
        break; 
}
Console.WriteLine("\nFim de processamento...");

Console.ReadKey();
Console.Clear();

//Utilizando mais de um caso para a mesma instrução

Console.Write("Informe o nome do mês: ");
var mes = Console.ReadLine().ToLower();

switch(mes)
{
    case "fevereiro":
        Console.WriteLine("Este mês tem 28 ou 29 dias");
        break;
    case "abril":
    case "junho":
    case "setembro":
    case "novembro":
        Console.WriteLine("Este mês tem 30 dias");
        break;
    default:
        Console.WriteLine("Este mês tem 31 dias");
        break;
}

Console.WriteLine("\nFim do processamento");

Console.ReadKey();
Console.Clear();

//Intrução switch - aninhadas
int cargo = 0, funcao = 0;

Console.WriteLine("Você é Gerente(1) ou Programador(2) ?");
cargo = Convert.ToInt32(Console.ReadLine());

if (cargo == 2)
{
    Console.WriteLine("Você é Junior(1) ou Senior(2) ?");
    funcao = Convert.ToInt32(Console.ReadLine());
}

switch (cargo)
{
    case 1:
        Console.WriteLine("\nBem vindo Gerente!");
        break;
    case 2:
        Console.WriteLine("\nBem vindo Programador");
        switch(funcao)
        {
            case 1:
                Console.WriteLine("\nVocê é Junior");
                break;
            case 2:
                Console.WriteLine("\nVocê é Senior");
                break;
            default:
                Console.WriteLine("\nFunção desconhecida");
                break;
        }
        break;
    default: 
        Console.WriteLine("\nNão consigo te identificar");
        break;
}

Console.WriteLine("\nFim do processamento");
Console.ReadKey();