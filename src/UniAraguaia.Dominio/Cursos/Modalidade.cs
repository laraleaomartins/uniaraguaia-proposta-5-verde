namespace UniAraguaia.Dominio.Cursos;

/// <summary>Forma de estudar: presencial, semipresencial, EaD, pós-graduação ou segunda licenciatura.</summary>
/// <param name="Chave">Identificador usado no endereço e nos filtros (ex.: "presencial").</param>
/// <param name="Nome">Nome completo (ex.: "Graduação presencial").</param>
/// <param name="NomeCurto">Nome nas abas do catálogo (ex.: "Presencial").</param>
public sealed record Modalidade(string Chave, string Nome, string NomeCurto)
{
    /// <summary>Presencial, semipresencial e EaD são graduações; pós e segunda licenciatura não.</summary>
    public bool EhGraduacao => Nome.StartsWith("Graduação", StringComparison.Ordinal);
}
