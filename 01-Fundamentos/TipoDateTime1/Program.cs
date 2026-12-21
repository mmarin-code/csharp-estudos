/* Tratamento de data e hora : DateTime */
Console.WriteLine("## Struct DateTime ##\n");

DateTime dataAtual = DateTime.Now;
Console.WriteLine(dataAtual);

//criar uma data específica usa o formato: aaaa,mm,dd
DateTime dataHoje = new DateTime(2026, 08, 24);
Console.WriteLine(dataHoje);

//definir as horas: hh,mm,ss
DateTime dataHoraHoje = new DateTime(2026, 08, 24, 10, 29, 00);
Console.WriteLine(dataHoraHoje);

Console.ReadKey();
Console.Clear();

DateTime hoje =  DateTime.Now;
Console.WriteLine($"hoje: {hoje}\n");

Console.WriteLine("extrair informações da data atual");
Console.WriteLine(hoje.Year);
Console.WriteLine(hoje.Month);
Console.WriteLine(hoje.Day);
Console.WriteLine(hoje.Hour);
Console.WriteLine(hoje.Minute);
Console.WriteLine(hoje.Second);
Console.WriteLine(hoje.Millisecond);

Console.ReadKey();
Console.Clear();

Console.WriteLine("adicionando valores");
Console.WriteLine(hoje.AddDays(30));
Console.WriteLine(hoje.AddMonths(1));
Console.WriteLine(hoje.AddHours(2));
Console.WriteLine(hoje.AddYears(5));

Console.ReadKey();
Console.Clear();

Console.WriteLine("obter o dia da semana e do ano");
Console.WriteLine(hoje.DayOfWeek);
Console.WriteLine(hoje.DayOfYear);

Console.ReadKey();
Console.Clear();

Console.WriteLine("data no formato longo e curto");
Console.WriteLine(hoje.ToLongDateString());
Console.WriteLine(hoje.ToShortDateString());

Console.WriteLine(hoje.ToLongTimeString());
Console.WriteLine(hoje.ToShortTimeString());

Console.ReadKey();

//Caracteristicas Importantes 
/*
 Valor padrão: 01/01/0001 00:00:00
 A representação está de acordo com a localização do Sistema Operacional
 */