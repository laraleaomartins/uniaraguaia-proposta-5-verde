using UniAraguaia.Dominio.Conteudo;
using UniAraguaia.Dominio.Repositorios;

namespace UniAraguaia.Conteudo;

/// <summary>Conteúdo da página inicial guardado nos arquivos JSON da pasta Dados.</summary>
public sealed class RepositorioDeConteudo : IConteudoRepositorio
{
    private readonly LeitorDeJson _leitor;

    public RepositorioDeConteudo(LeitorDeJson leitor)
    {
        _leitor = leitor;
    }

    public Instituicao ObterInstituicao() => _leitor.Ler<Instituicao>("instituicao.json");

    public IReadOnlyList<Slide> ListarNoticias() => _leitor.Ler<List<Slide>>("noticias.json");

    public IReadOnlyList<Slide> ListarDestaques() => _leitor.Ler<List<Slide>>("destaques.json");

    public IReadOnlyList<ModalidadeEmDestaque> ListarModalidadesEmDestaque() => _leitor.Ler<List<ModalidadeEmDestaque>>("modalidades-em-destaque.json");

    public IReadOnlyList<Atalho> ListarAtalhos() => _leitor.Ler<List<Atalho>>("atalhos.json");

    public IReadOnlyList<FormaDeIngresso> ListarFormasDeIngresso() => _leitor.Ler<List<FormaDeIngresso>>("formas-de-ingresso.json");

    public IReadOnlyList<string> ListarDocumentosParaMatricula() => _leitor.Ler<List<string>>("documentos-para-matricula.json");

    public IReadOnlyList<Edital> ListarEditais() => _leitor.Ler<List<Edital>>("editais.json");

    public IReadOnlyList<MarcoHistorico> ListarMarcosHistoricos() => _leitor.Ler<List<MarcoHistorico>>("marcos-historicos.json");

    public IReadOnlyList<FotoDeEspaco> ListarFotosDosEspacos() => _leitor.Ler<List<FotoDeEspaco>>("fotos-dos-espacos.json");

    public IReadOnlyList<CartaoDeInformacao> ListarCartoesDeInformacao() => _leitor.Ler<List<CartaoDeInformacao>>("cartoes-de-informacao.json");

    public IReadOnlyList<GrupoDeLinks> ListarGruposDoMenu() => _leitor.Ler<List<GrupoDeLinks>>("menu.json");

    public IReadOnlyList<Portal> ListarPortais() => _leitor.Ler<List<Portal>>("portais.json");

    public IReadOnlyList<GrupoDeLinks> ListarColunasDoRodape() => _leitor.Ler<List<GrupoDeLinks>>("rodape.json");

    public IReadOnlyList<ArteDoCurso> ListarArtesDosCursos() => _leitor.Ler<List<ArteDoCurso>>("artes-dos-cursos.json");
}
