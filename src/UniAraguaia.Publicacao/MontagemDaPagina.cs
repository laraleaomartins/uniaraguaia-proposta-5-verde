using UniAraguaia.Conteudo;
using UniAraguaia.Visao.Itens;
using UniAraguaia.Visao.ViewModels;

namespace UniAraguaia.Publicacao;

/// <summary>Liga os repositórios aos ViewModels: é aqui que se escolhe de onde o conteúdo vem.</summary>
public static class MontagemDaPagina
{
    public static PaginaInicialViewModel CriarPaginaInicial()
    {
        var leitor = LeitorDeJson.DaPastaDoPrograma();
        var conteudo = new RepositorioDeConteudo(leitor);
        var catalogo = new CatalogoDeCursosViewModel(new RepositorioDeCursos(leitor));

        return new PaginaInicialViewModel(conteudo, catalogo, new PartesComunsDoSite(conteudo));
    }

    public static IReadOnlyList<PaginaInternaViewModel> CriarPaginasInternas()
    {
        var leitor = LeitorDeJson.DaPastaDoPrograma();
        var conteudo = new RepositorioDeConteudo(leitor);
        var partes = new PartesComunsDoSite(conteudo);
        var artes = conteudo.ListarArtesDosCursos();
        var paginas = new RepositorioDePaginas(leitor).ListarPaginas();

        return paginas.Select(pagina => new PaginaInternaViewModel(pagina, paginas, partes, artes)).ToList();
    }
}
