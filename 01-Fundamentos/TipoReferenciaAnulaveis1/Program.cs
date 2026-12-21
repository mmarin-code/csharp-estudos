Console.WriteLine("## Tipos de referência Anuláveis ##\n");

//Nullable Refence Type: evita ocorrer um erro em tempo de execução.
string? nome = null;

//Operador '?.': Caso a variavel for null, não ocorre o método,
//caso tenha valor o método é acionado como previsto
Console.WriteLine(nome?.ToUpper());

Console.ReadKey();