using System.Text.Json;

namespace UniAraguaia.Conteudo;

/// <summary>Lê os arquivos de conteudo/dados (copiados para a pasta Dados do programa) e os transforma nos tipos do domínio.</summary>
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

    /// <summary>Lê todos os arquivos .json de uma subpasta de Dados, inclusive das pastas dentro dela, em ordem alfabética do caminho.</summary>
    public IReadOnlyList<T> LerPasta<T>(string subpasta)
    {
        return Directory
            .EnumerateFiles(Path.Combine(_pastaDosDados, subpasta), "*.json", SearchOption.AllDirectories)
            .Select(caminho => Path.GetRelativePath(_pastaDosDados, caminho))
            .OrderBy(OrdemDoEndereco, StringComparer.Ordinal)
            .Select(Ler<T>)
            .ToList();
    }

    /// <summary>Troca a barra das subpastas por "--" para manter a ordem de antes, quando as páginas ficavam todas na mesma pasta.</summary>
    private static string OrdemDoEndereco(string caminhoRelativo)
    {
        return caminhoRelativo
            .Replace(Path.DirectorySeparatorChar, '/')
            .Replace("/", "--");
    }
}
