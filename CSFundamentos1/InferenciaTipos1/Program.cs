Console.WriteLine("## Inferência Tipos (var) ##\n");

//delega ao compilador a escolha do tipo da variável
var idade = 25;
var nome = "Maria";
var salario = 2500.00m;

Console.WriteLine($"{nome} tem {idade} anos e ganha {salario.ToString("c")}");

//var limitações
var salario2 = null;          //variaveis inferidas não podem receber 'null'
var titulo;                   //não pode somente declarar 
var salario3, imposto, total; //não pode fazer multiplas declarações

//não posso mudar o tipo após inicializar
var num = 10;
num += 20;
num = "Teste";

//Pode-se usar var para tipos criados pelo programador
var teste = new Teste();

Console.ReadKey();

class Teste
{
    public void MeuMetodo()
    {
        Console.WriteLine("Meu Método");
    }
}