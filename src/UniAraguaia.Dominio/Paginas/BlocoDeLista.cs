namespace UniAraguaia.Dominio.Paginas;

public sealed record BlocoDeLista(bool Ordenada, IReadOnlyList<string> Itens) : BlocoDeConteudo;
