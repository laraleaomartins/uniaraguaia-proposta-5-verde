using UniAraguaia.Publicacao;

// Gera o site estático. Uso: dotnet run --project src/UniAraguaia.Publicacao -- <pasta-de-saida>
// Sem argumento, gera na pasta "saida" ao lado de onde o comando foi rodado.
var pastaDeSaida = Path.GetFullPath("saida");
if (args.Length > 0)
{
    pastaDeSaida = Path.GetFullPath(args[0]);
}

await new GeradorDoSite(pastaDeSaida).GerarAsync();
Console.WriteLine($"Site gerado em {pastaDeSaida}");
