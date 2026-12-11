using UniAraguaia.Dominio.Conteudo;

namespace UniAraguaia.Dominio.Repositorios;

/// <summary>Onde fica o conteúdo da página inicial que muda com o tempo (notícias, editais, menus...).</summary>
public interface IConteudoRepositorio
{
    Instituicao ObterInstituicao();

    IReadOnlyList<Slide> ListarNoticias();

    IReadOnlyList<Slide> ListarDestaques();

    IReadOnlyList<ModalidadeEmDestaque> ListarModalidadesEmDestaque();

    IReadOnlyList<Atalho> ListarAtalhos();

    IReadOnlyList<FormaDeIngresso> ListarFormasDeIngresso();

    IReadOnlyList<string> ListarDocumentosParaMatricula();

    IReadOnlyList<Edital> ListarEditais();

    IReadOnlyList<MarcoHistorico> ListarMarcosHistoricos();

    IReadOnlyList<FotoDeEspaco> ListarFotosDosEspacos();

    IReadOnlyList<CartaoDeInformacao> ListarCartoesDeInformacao();

    IReadOnlyList<GrupoDeLinks> ListarGruposDoMenu();

    IReadOnlyList<Portal> ListarPortais();

    IReadOnlyList<GrupoDeLinks> ListarColunasDoRodape();

    IReadOnlyList<ArteDoCurso> ListarArtesDosCursos();
}
