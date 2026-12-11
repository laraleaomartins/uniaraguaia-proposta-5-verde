using UniAraguaia.Dominio.Paginas;
using UniAraguaia.Dominio.Repositorios;

namespace UniAraguaia.Conteudo;

/// <summary>Páginas internas guardadas uma por arquivo em conteudo/dados/paginas, cada uma na pasta do próprio endereço.</summary>
public sealed class RepositorioDePaginas : IPaginaRepositorio
{
    private const string Pasta = "paginas";

    private readonly LeitorDeJson _leitor;

    public RepositorioDePaginas(LeitorDeJson leitor)
    {
        _leitor = leitor;
    }

    public IReadOnlyList<PaginaDeConteudo> ListarPaginas() => _leitor.LerPasta<PaginaDeConteudo>(Pasta);
}
