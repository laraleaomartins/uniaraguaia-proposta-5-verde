using UniAraguaia.Dominio.Cursos;
using UniAraguaia.Dominio.Repositorios;

using UniAraguaia.Visao.Itens;

namespace UniAraguaia.Visao.ViewModels;

/// <summary>Prepara a lista de cursos com as abas de modalidade e a contagem de cada uma.</summary>
public sealed class CatalogoDeCursosViewModel
{
    public CatalogoDeCursosViewModel(ICursoRepositorio repositorio)
    {
        var modalidades = repositorio.ListarModalidades();
        var cursos = repositorio.ListarCursos();

        Cursos = cursos
            .Select(curso => new CursoNoCatalogo(curso, ModalidadeDo(curso, modalidades)))
            .ToList();

        Modalidades = modalidades
            .Select(modalidade => new ModalidadeNoCatalogo(modalidade, cursos.Count(curso => curso.Modalidade == modalidade.Chave)))
            .ToList();
    }

    public IReadOnlyList<CursoNoCatalogo> Cursos { get; }

    public IReadOnlyList<ModalidadeNoCatalogo> Modalidades { get; }

    public int TotalDeCursos => Cursos.Count;

    /// <summary>A aba que já começa aberta (a primeira).</summary>
    public string ModalidadeInicial => Modalidades[0].Modalidade.Chave;

    /// <summary>Nomes dos cursos da primeira aba, para a faixa que corre embaixo do topo.</summary>
    public IReadOnlyList<string> NomesDaModalidadeInicial => Cursos
        .Where(item => item.Curso.Modalidade == ModalidadeInicial)
        .Select(item => item.Curso.Nome)
        .ToList();

    public int QuantidadeDe(string modalidade)
    {
        var aba = Modalidades.FirstOrDefault(item => item.Modalidade.Chave == modalidade);

        if (aba is null)
        {
            throw new InvalidDataException($"A modalidade \"{modalidade}\" não existe em modalidades.json.");
        }

        return aba.Quantidade;
    }

    private static Modalidade ModalidadeDo(Curso curso, IReadOnlyList<Modalidade> modalidades)
    {
        var modalidade = modalidades.FirstOrDefault(item => item.Chave == curso.Modalidade);

        if (modalidade is null)
        {
            throw new InvalidDataException($"O curso {curso.Nome} usa a modalidade \"{curso.Modalidade}\", que não existe em modalidades.json.");
        }

        return modalidade;
    }
}
