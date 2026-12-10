namespace UniAraguaia.Dominio.Paginas;

public sealed record BlocoDeTabela(IReadOnlyList<IReadOnlyList<string>> Linhas) : BlocoDeConteudo;
