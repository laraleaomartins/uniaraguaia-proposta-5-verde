using UniAraguaia.Dominio.Cursos;

namespace UniAraguaia.Dominio.Repositorios;

/// <summary>Onde os cursos e as modalidades são guardados.</summary>
public interface ICursoRepositorio
{
    IReadOnlyList<Modalidade> ListarModalidades();

    IReadOnlyList<Curso> ListarCursos();
}
