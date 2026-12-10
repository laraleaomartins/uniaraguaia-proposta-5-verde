using UniAraguaia.Conteudo;
using UniAraguaia.Visao;

namespace UniAraguaia.Publicacao;

/// <summary>Liga os repositórios aos ViewModels: é aqui que se escolhe de onde o conteúdo vem.</summary>
public static class MontagemDaPagina
{
    public static PaginaInicialViewModel CriarPaginaInicial()
    {
        var leitor = LeitorDeJson.DaPastaDoPrograma();
        var catalogo = new CatalogoDeCursosViewModel(new RepositorioDeCursos(leitor));

        return new PaginaInicialViewModel(new RepositorioDeConteudo(leitor), catalogo);
    }

    public static IReadOnlyList<PaginaInternaViewModel> CriarPaginasInternas()
    {
        var leitor = LeitorDeJson.DaPastaDoPrograma();
        var conteudo = new RepositorioDeConteudo(leitor);
        var paginas = new RepositorioDePaginas(leitor).ListarPaginas();

        return paginas.Select(pagina => new PaginaInternaViewModel(pagina, paginas, conteudo)).ToList();
    }
}
