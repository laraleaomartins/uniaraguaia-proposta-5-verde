using System.Text.Json;

namespace UniAraguaia.Conteudo;

/// <summary>Lê os arquivos da pasta Dados e os transforma nos tipos do domínio.</summary>
public sealed class LeitorDeJson
{
    /// <summary>O "tipo" dos blocos de conteúdo pode vir em qualquer posição do objeto no JSON.</summary>
    private static readonly JsonSerializerOptions Opcoes = new(JsonSerializerDefaults.Web) { AllowOutOfOrderMetadataProperties = true };

    private readonly string _pastaDosDados;

    public LeitorDeJson(string pastaDosDados)
    {
        _pastaDosDados = pastaDosDados;
    }

    /// <summary>Pasta Dados que acompanha o programa depois do build.</summary>
    public static LeitorDeJson DaPastaDoPrograma() => new(Path.Combine(AppContext.BaseDirectory, "Dados"));

    public T Ler<T>(string nomeDoArquivo)
    {
        var caminho = Path.Combine(_pastaDosDados, nomeDoArquivo);
        using var arquivo = File.OpenRead(caminho);
        var conteudo = JsonSerializer.Deserialize<T>(arquivo, Opcoes);

        if (conteudo is null)
        {
            throw new InvalidDataException($"O arquivo {nomeDoArquivo} está vazio.");
        }

        return conteudo;
    }

    /// <summary>Lê todos os arquivos .json de uma subpasta de Dados, em ordem alfabética do nome do arquivo.</summary>
    public IReadOnlyList<T> LerPasta<T>(string subpasta)
    {
        return Directory
            .EnumerateFiles(Path.Combine(_pastaDosDados, subpasta), "*.json")
            .Order(StringComparer.Ordinal)
            .Select(caminho => Ler<T>(Path.GetRelativePath(_pastaDosDados, caminho)))
            .ToList();
    }
}
