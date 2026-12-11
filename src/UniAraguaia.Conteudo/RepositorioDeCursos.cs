using UniAraguaia.Dominio.Cursos;
using UniAraguaia.Dominio.Repositorios;

namespace UniAraguaia.Conteudo;

/// <summary>Cursos e modalidades guardados em cursos.json e modalidades.json.</summary>
public sealed class RepositorioDeCursos : ICursoRepositorio
{
    private readonly LeitorDeJson _leitor;

    public RepositorioDeCursos(LeitorDeJson leitor)
    {
        _leitor = leitor;
    }

    public IReadOnlyList<Modalidade> ListarModalidades() => _leitor.Ler<List<Modalidade>>("cursos/modalidades.json");

    public IReadOnlyList<Curso> ListarCursos() => _leitor.Ler<List<Curso>>("cursos/cursos.json");
}
