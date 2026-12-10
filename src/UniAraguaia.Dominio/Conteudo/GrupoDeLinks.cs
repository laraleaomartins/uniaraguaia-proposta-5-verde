namespace UniAraguaia.Dominio.Conteudo;

/// <summary>Um grupo de links com título, usado no menu e nas colunas do rodapé.</summary>
public sealed record GrupoDeLinks(string Titulo, IReadOnlyList<Link> Links);
