using UniAraguaia.Dominio.Conteudo;
using UniAraguaia.Dominio.Repositorios;

namespace UniAraguaia.Conteudo;

/// <summary>Conteúdo da página inicial guardado nos arquivos JSON de conteudo/dados.</summary>
public sealed class RepositorioDeConteudo : IConteudoRepositorio
{
    private readonly LeitorDeJson _leitor;

    public RepositorioDeConteudo(LeitorDeJson leitor)
    {
        _leitor = leitor;
    }

    public Instituicao ObterInstituicao() => _leitor.Ler<Instituicao>("site/instituicao.json");

    public IReadOnlyList<Slide> ListarNoticias() => _leitor.Ler<List<Slide>>("pagina-inicial/noticias.json");

    public IReadOnlyList<Slide> ListarDestaques() => _leitor.Ler<List<Slide>>("pagina-inicial/destaques.json");

    public IReadOnlyList<ModalidadeEmDestaque> ListarModalidadesEmDestaque() => _leitor.Ler<List<ModalidadeEmDestaque>>("pagina-inicial/modalidades-em-destaque.json");

    public IReadOnlyList<Atalho> ListarAtalhos() => _leitor.Ler<List<Atalho>>("site/atalhos.json");

    public IReadOnlyList<FormaDeIngresso> ListarFormasDeIngresso() => _leitor.Ler<List<FormaDeIngresso>>("pagina-inicial/formas-de-ingresso.json");

    public IReadOnlyList<string> ListarDocumentosParaMatricula() => _leitor.Ler<List<string>>("pagina-inicial/documentos-para-matricula.json");

    public IReadOnlyList<Edital> ListarEditais() => _leitor.Ler<List<Edital>>("pagina-inicial/editais.json");

    public IReadOnlyList<MarcoHistorico> ListarMarcosHistoricos() => _leitor.Ler<List<MarcoHistorico>>("pagina-inicial/marcos-historicos.json");

    public IReadOnlyList<FotoDeEspaco> ListarFotosDosEspacos() => _leitor.Ler<List<FotoDeEspaco>>("pagina-inicial/fotos-dos-espacos.json");

    public IReadOnlyList<CartaoDeInformacao> ListarCartoesDeInformacao() => _leitor.Ler<List<CartaoDeInformacao>>("pagina-inicial/cartoes-de-informacao.json");

    public IReadOnlyList<GrupoDeLinks> ListarGruposDoMenu() => _leitor.Ler<List<GrupoDeLinks>>("site/menu.json");

    public IReadOnlyList<Portal> ListarPortais() => _leitor.Ler<List<Portal>>("site/portais.json");

    public IReadOnlyList<GrupoDeLinks> ListarColunasDoRodape() => _leitor.Ler<List<GrupoDeLinks>>("site/rodape.json");

    public IReadOnlyList<ArteDoCurso> ListarArtesDosCursos() => _leitor.Ler<List<ArteDoCurso>>("cursos/artes-dos-cursos.json");
}
