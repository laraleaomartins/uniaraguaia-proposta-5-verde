namespace UniAraguaia.Dominio.Paginas;

/// <summary>
/// A matriz curricular de um curso, no mesmo formato em todas as páginas: grupos (módulo, período ou semestre)
/// com as disciplinas e a carga de cada uma. O oficial escreve cada matriz de um jeito; a importação junta tudo aqui.
/// </summary>
public sealed record BlocoDeMatriz(IReadOnlyList<GrupoDaMatriz> Grupos) : BlocoDeConteudo;

/// <summary>Um módulo, período ou semestre da matriz. O título vem vazio quando o oficial lista as disciplinas sem divisão.</summary>
public sealed record GrupoDaMatriz(string Titulo, IReadOnlyList<DisciplinaDaMatriz> Disciplinas);

/// <summary>Uma disciplina e a carga dela ("72h", "36h, EaD"); a carga vem vazia quando o oficial não informa.</summary>
public sealed record DisciplinaDaMatriz(string Nome, string Carga);
