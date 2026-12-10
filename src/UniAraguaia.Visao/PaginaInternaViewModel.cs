using UniAraguaia.Dominio;
using UniAraguaia.Dominio.Conteudo;
using UniAraguaia.Dominio.Paginas;
using UniAraguaia.Dominio.Repositorios;

namespace UniAraguaia.Visao;

/// <summary>
/// Uma página interna pronta para a tela: o conteúdo oficial da página e as partes comuns do site
/// (cabeçalho, menu, rodapé), as mesmas da página inicial.
/// </summary>
public sealed class PaginaInternaViewModel
{
    private const int LimiteDeVizinhas = 8;

    public PaginaInternaViewModel(PaginaDeConteudo pagina, IReadOnlyList<PaginaDeConteudo> todas, IConteudoRepositorio conteudo)
    {
        Pagina = pagina;
        Instituicao = conteudo.ObterInstituicao();
        GruposDoMenu = conteudo.ListarGruposDoMenu();
        Portais = conteudo.ListarPortais();
        ColunasDoRodape = conteudo.ListarColunasDoRodape();
        Vizinhas = todas
            .Where(outra => outra.Area == pagina.Area && outra.EhCurso == pagina.EhCurso && outra.Endereco != pagina.Endereco)
            .Take(LimiteDeVizinhas)
            .Select(outra => new Link(outra.Titulo, $"{outra.Endereco}/"))
            .ToList();
        PaginaDaArea = todas
            .Where(outra => outra.Endereco == pagina.Endereco.Split('/')[0] && outra.Endereco != pagina.Endereco)
            .Select(outra => new Link(pagina.Area, $"{outra.Endereco}/"))
            .FirstOrDefault();
    }

    public PaginaDeConteudo Pagina { get; }
    public Instituicao Instituicao { get; }
    public IReadOnlyList<GrupoDeLinks> GruposDoMenu { get; }
    public IReadOnlyList<Portal> Portais { get; }
    public IReadOnlyList<GrupoDeLinks> ColunasDoRodape { get; }

    /// <summary>Outras páginas da mesma parte do site (ex.: outros cursos presenciais), para seguir navegando.</summary>
    public IReadOnlyList<Link> Vizinhas { get; }

    /// <summary>A página de entrada da área (ex.: Graduação presencial), quando ela existe; a trilha "Início › área" leva até ela.</summary>
    public Link? PaginaDaArea { get; }
}
