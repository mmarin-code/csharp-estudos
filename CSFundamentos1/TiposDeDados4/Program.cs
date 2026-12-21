/* Tipos de referência*/
Console.WriteLine("Definindo variáveis do tipo string, object e dynamic");
Console.WriteLine();

string nome = "Curso C#";
System.String titulo = "Curso C# Essencial";

Console.WriteLine(nome);
Console.WriteLine(titulo);

string valor = "Isto é uma string";
valor = "Isto é uma string alterada";
valor = "teste";

object nota = 10;
object valor1 = 8.55m;
object nome1 = "Maria";
dynamic ativa = true;
dynamic letra = 'A';

Console.WriteLine(nota);
Console.WriteLine(valor1);
Console.WriteLine(nome1);
Console.WriteLine(ativa);
Console.WriteLine(letra);

Console.ReadLine();

// Caracteristicas Importantes
/*
 - São tipos de referência (não são armazenados na stack e sim na heap, fazem referênci a uma área armazenada de memória)
 - O valor padrão é "null"
 - String são imutáveis, i.e ao atribuir uma nova string, outro espaço de memória é criado para armazenar a nova frase, "gastando" mais memória
 - Tipo "object" é o tipo base para todos os outros tipo, serve como um "curinga"
 - Tipo "dynamic" tem comportamento semelhante ao object, usado para linguagens dinâmicas
 */