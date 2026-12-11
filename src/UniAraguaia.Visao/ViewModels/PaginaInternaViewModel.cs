using UniAraguaia.Dominio;
using UniAraguaia.Dominio.Conteudo;
using UniAraguaia.Dominio.Paginas;

using UniAraguaia.Visao.Itens;

namespace UniAraguaia.Visao.ViewModels;

/// <summary>
/// Uma página interna pronta para a tela: o conteúdo oficial da página e as partes comuns do site
/// (cabeçalho, menu, rodapé), as mesmas da página inicial.
/// </summary>
public sealed class PaginaInternaViewModel
{
    private const int LimiteDeVizinhas = 8;

    public PaginaInternaViewModel(PaginaDeConteudo conteudo, IReadOnlyList<PaginaDeConteudo> todas, PartesComunsDoSite partes, IReadOnlyList<ArteDoCurso> artes)
    {
        Conteudo = conteudo;
        Partes = partes;
        Arte = artes.FirstOrDefault(arte => arte.Pagina == conteudo.Endereco);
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
}
