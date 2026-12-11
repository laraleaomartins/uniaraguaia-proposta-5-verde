using System.Net;
using System.Text.RegularExpressions;

using UniAraguaia.Dominio;
using UniAraguaia.Dominio.Conteudo;
using UniAraguaia.Dominio.Paginas;

using UniAraguaia.Visao.Itens;

namespace UniAraguaia.Visao.ViewModels;

/// <summary>
/// Uma página interna pronta para a tela: o conteúdo oficial da página e as partes comuns do site
/// (cabeçalho, menu, rodapé), as mesmas da página inicial.
/// </summary>
public sealed partial class PaginaInternaViewModel
{
    private const int LimiteDeVizinhas = 8;

    /// <summary>Tamanho máximo do resumo que o Google mostra abaixo do título.</summary>
    private const int TamanhoDoResumo = 155;

    /// <summary>Texto mais curto que isto não serve de resumo (ex.: "SAIBA COMO SE TORNAR UM ALUNO").</summary>
    private const int MinimoDoResumo = 60;

    public PaginaInternaViewModel(PaginaDeConteudo conteudo, IReadOnlyList<PaginaDeConteudo> todas, PartesComunsDoSite partes, IReadOnlyList<ArteDoCurso> artes)
    {
        Conteudo = conteudo;
        Partes = partes;
        Arte = artes.FirstOrDefault(arte => arte.Pagina == conteudo.Endereco);
        TituloDaAba = TituloComArea(conteudo);
        Resumo = ResumoDe(conteudo);
        Vizinhas = todas
            .Where(outra => outra.Area == conteudo.Area && outra.EhCurso == conteudo.EhCurso && outra.Endereco != conteudo.Endereco)
            .Take(LimiteDeVizinhas)
            .Select(outra => new Link(outra.Titulo, outra.EnderecoDaPasta))
            .ToList();
        PaginaDaArea = todas
            .Where(outra => outra.Endereco == conteudo.Endereco.Split('/')[0] && outra.Endereco != conteudo.Endereco)
            .Select(outra => new Link(conteudo.Area, outra.EnderecoDaPasta))
            .FirstOrDefault();
    }

    /// <summary>O conteúdo oficial da página: título, ficha e blocos.</summary>
    public PaginaDeConteudo Conteudo { get; }

    public PartesComunsDoSite Partes { get; }

    /// <summary>A animação do curso para o topo da página, quando o curso tem uma.</summary>
    public ArteDoCurso? Arte { get; }

    /// <summary>Outras páginas da mesma parte do site (ex.: outros cursos presenciais), para seguir navegando.</summary>
    public IReadOnlyList<Link> Vizinhas { get; }

    /// <summary>A página de entrada da área (ex.: Graduação presencial), quando ela existe; a trilha "Início › área" leva até ela.</summary>
    public Link? PaginaDaArea { get; }

    /// <summary>
    /// O nome da página e, quando diferente, a área (ex.: "Administração – Graduação EaD"),
    /// para o curso presencial e o EaD não terem o mesmo título na aba e no Google.
    /// </summary>
    public string TituloDaAba { get; }

    /// <summary>O começo do primeiro texto da página, sem marcação, para o Google mostrar abaixo do título; nulo quando a página não tem texto.</summary>
    public string? Resumo { get; }

    private static string TituloComArea(PaginaDeConteudo conteudo)
    {
        if (string.IsNullOrWhiteSpace(conteudo.Area) || string.Equals(conteudo.Area, conteudo.Titulo, StringComparison.OrdinalIgnoreCase))
        {
            return conteudo.Titulo;
        }

        return $"{conteudo.Titulo} – {conteudo.Area}";
    }

    private static string? ResumoDe(PaginaDeConteudo conteudo)
    {
        var texto = conteudo.Blocos
            .OfType<BlocoDeTexto>()
            .Select(bloco => SemMarcacao(bloco.Html))
            .FirstOrDefault(texto => texto.Length >= MinimoDoResumo);

        if (texto is null || texto.Length <= TamanhoDoResumo)
        {
            return texto;
        }

        return $"{texto[..texto.LastIndexOf(' ', TamanhoDoResumo)]}…";
    }

    private static string SemMarcacao(string html)
    {
        var semEtiquetas = Etiqueta().Replace(html, " ");
        return Espacos().Replace(WebUtility.HtmlDecode(semEtiquetas), " ").Trim();
    }

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex Etiqueta();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Espacos();
}
