using UniAraguaia.Dominio.Cursos;

namespace UniAraguaia.Visao;

/// <summary>Um curso como aparece no catálogo: a posição na lista, o curso e a linha de resumo.</summary>
/// <param name="Posicao">Número usado pelo botão para abrir a folha de detalhes do curso.</param>
public sealed record CursoNoCatalogo(int Posicao, Curso Curso, Modalidade Modalidade)
{
    public string Resumo => Curso.Resumo(Modalidade);
}
