using UniAraguaia.Dominio.Conteudo;
using UniAraguaia.Dominio.Repositorios;

namespace UniAraguaia.Visao;

/// <summary>Junta tudo o que a página inicial mostra, já pronto para a tela.</summary>
public sealed class PaginaInicialViewModel
{
    /// <summary>Marcador usado em marcos-historicos.json para mostrar o total de cursos atualizado.</summary>
    public const string MarcadorDoTotalDeCursos = "{total-de-cursos}";

    public PaginaInicialViewModel(IConteudoRepositorio conteudo, CatalogoDeCursosViewModel catalogo)
    {
        Catalogo = catalogo;
        Instituicao = conteudo.ObterInstituicao();
        Noticias = conteudo.ListarNoticias();
        Atalhos = conteudo.ListarAtalhos();
        FormasDeIngresso = conteudo.ListarFormasDeIngresso();
        DocumentosParaMatricula = conteudo.ListarDocumentosParaMatricula();
        Editais = conteudo.ListarEditais();
        FotosDosEspacos = conteudo.ListarFotosDosEspacos();
        CartoesDeInformacao = conteudo.ListarCartoesDeInformacao();
        GruposDoMenu = conteudo.ListarGruposDoMenu();
        Portais = conteudo.ListarPortais();
        ColunasDoRodape = conteudo.ListarColunasDoRodape();
        MarcosHistoricos = conteudo.ListarMarcosHistoricos()
            .Select(marco => marco with { Marca = marco.Marca.Replace(MarcadorDoTotalDeCursos, catalogo.TotalDeCursos.ToString()) })
            .ToList();
        CursosParaFolha = catalogo.Cursos.Select(CursoParaFolha.De).ToList();
        CartoesDeModalidade = conteudo.ListarModalidadesEmDestaque()
            .Select(destaque => new CartaoDeModalidade(destaque, catalogo.QuantidadeDe(destaque.Modalidade)))
            .ToList();
    }

    public CatalogoDeCursosViewModel Catalogo { get; }
    public Instituicao Instituicao { get; }
    public IReadOnlyList<Noticia> Noticias { get; }
    public IReadOnlyList<Atalho> Atalhos { get; }
    public IReadOnlyList<FormaDeIngresso> FormasDeIngresso { get; }
    public IReadOnlyList<string> DocumentosParaMatricula { get; }
    public IReadOnlyList<Edital> Editais { get; }
    public IReadOnlyList<MarcoHistorico> MarcosHistoricos { get; }
    public IReadOnlyList<FotoDeEspaco> FotosDosEspacos { get; }
    public IReadOnlyList<CartaoDeInformacao> CartoesDeInformacao { get; }
    public IReadOnlyList<GrupoDeLinks> GruposDoMenu { get; }
    public IReadOnlyList<Portal> Portais { get; }
    public IReadOnlyList<GrupoDeLinks> ColunasDoRodape { get; }
    public IReadOnlyList<CursoParaFolha> CursosParaFolha { get; }
    public IReadOnlyList<CartaoDeModalidade> CartoesDeModalidade { get; }

    /// <summary>Quantas modalidades de graduação existem (presencial, semipresencial e EaD).</summary>
    public int ModalidadesDeGraduacao => Catalogo.Modalidades.Count(item => item.Modalidade.EhGraduacao);
}
