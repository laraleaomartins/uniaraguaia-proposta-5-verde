using System.Globalization;
using System.Text;

namespace UniAraguaia.Dominio.Cursos;

/// <summary>Um curso oferecido pela UniAraguaia, com o link oficial de inscrição.</summary>
public sealed record Curso
{
    public required string Nome { get; init; }
    public required string Modalidade { get; init; }
    public required string Titulacao { get; init; }
    public required string Duracao { get; init; }
    public required string Local { get; init; }
    public required string Apresentacao { get; init; }
    public required Link Inscricao { get; init; }
    public int? Professores { get; init; }

    /// <summary>Caminho da imagem do emblema do curso, quando o curso tem um.</summary>
    public string? Emblema { get; init; }

    /// <summary>Endereço da página do curso no site (ex.: graduacao-presencial/odontologia), sem a barra do fim.</summary>
    public required string Pagina { get; init; }

    /// <summary>
    /// Linha curta mostrada no cartão do curso: "Bacharelado · 4 anos".
    /// Quando o curso não informa a titulação, usa o nome da modalidade no lugar.
    /// </summary>
    public string Resumo(Modalidade modalidade)
    {
        var primeiraParte = Titulacao;
        if (string.IsNullOrWhiteSpace(primeiraParte))
        {
            primeiraParte = modalidade.Nome;
        }

        if (string.IsNullOrWhiteSpace(Duracao))
        {
            return primeiraParte;
        }

        return $"{primeiraParte} · {Duracao}";
    }

    /// <summary>Nome em minúsculas e sem acentos, para a busca achar "psico" em "Psicologia".</summary>
    public string NomeParaBusca => RemoverAcentos(Nome).ToLowerInvariant();

    /// <summary>Cursos de MBA aparecem com a sigla inteira no monograma.</summary>
    public bool EhMba => Nome.StartsWith("MBA ", StringComparison.Ordinal);

    /// <summary>Duas letras que representam o curso quando ele não tem emblema (ex.: "Ag" de Agroecologia).</summary>
    public string Iniciais
    {
        get
        {
            if (EhMba)
            {
                return "MBA";
            }

            var palavras = Nome
                .Split(' ', '–', '-')
                .Where(palavra => palavra.Length > 2 && char.IsUpper(palavra[0]))
                .ToArray();

            if (palavras.Length > 1)
            {
                return $"{palavras[0][0]}{palavras[1][0]}";
            }

            return Nome[..2];
        }
    }

    private static string RemoverAcentos(string texto)
    {
        var semAcento = texto
            .Normalize(NormalizationForm.FormD)
            .Where(letra => CharUnicodeInfo.GetUnicodeCategory(letra) != UnicodeCategory.NonSpacingMark);

        return string.Concat(semAcento);
    }
}
