using UniAraguaia.Dominio.Cursos;

namespace UniAraguaia.Visao.Itens;

/// <summary>Um curso como aparece no catálogo: o curso, a linha de resumo e o link para a página dele.</summary>
public sealed record CursoNoCatalogo(Curso Curso, Modalidade Modalidade)
{
    public string Resumo => Curso.Resumo(Modalidade);

    /// <summary>Endereço da página do curso, com a barra do fim (a pasta tem o index.html).</summary>
    public string EnderecoDaPagina => $"{Curso.Pagina}/";
}
