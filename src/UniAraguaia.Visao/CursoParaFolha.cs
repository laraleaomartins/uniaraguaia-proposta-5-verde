namespace UniAraguaia.Visao;

/// <summary>
/// Dados de um curso enviados ao navegador para montar a folha de detalhes
/// que abre quando a pessoa toca no curso.
/// </summary>
public sealed record CursoParaFolha(
    string Nome,
    string Modalidade,
    string Titulacao,
    string Duracao,
    string Local,
    string Apresentacao,
    string EnderecoDaInscricao,
    string TextoDaInscricao,
    int? Professores,
    string? Emblema)
{
    public static CursoParaFolha De(CursoNoCatalogo item) => new(
        item.Curso.Nome,
        item.Modalidade.Nome,
        item.Curso.Titulacao,
        item.Curso.Duracao,
        item.Curso.Local,
        item.Curso.Apresentacao,
        item.Curso.Inscricao.Endereco,
        item.Curso.Inscricao.Texto,
        item.Curso.Professores,
        item.Curso.Emblema);
}
