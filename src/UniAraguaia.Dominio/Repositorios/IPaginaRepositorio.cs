using UniAraguaia.Dominio.Paginas;

namespace UniAraguaia.Dominio.Repositorios;

/// <summary>Onde ficam as páginas internas do site (cursos, portal, egresso...).</summary>
public interface IPaginaRepositorio
{
    IReadOnlyList<PaginaDeConteudo> ListarPaginas();
}
