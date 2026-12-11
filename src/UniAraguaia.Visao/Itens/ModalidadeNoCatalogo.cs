using UniAraguaia.Dominio.Cursos;

namespace UniAraguaia.Visao.Itens;

/// <summary>Uma aba do catálogo: a modalidade e quantos cursos ela tem.</summary>
public sealed record ModalidadeNoCatalogo(Modalidade Modalidade, int Quantidade);
