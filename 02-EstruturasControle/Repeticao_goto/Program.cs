Console.WriteLine("## Estrutura de repetição com goto/label ##\n");

int i = 1;

//label
repetir:

Console.WriteLine($"i = {i}");

//incremento do laço
i++;

//condição de parada
if (i <= 10)
    //instrução goto redireciona o código ao inicio do
    //bloco de instruções delimitado pela label
    goto repetir;

Console.WriteLine("Fim do processamento...");

Console.ReadKey();